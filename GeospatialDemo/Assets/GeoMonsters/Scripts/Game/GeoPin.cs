using System.Collections;
using System.Globalization;
using GeoMonsters.Geo;
using GeoMonsters.Core;
using Google.XR.ARCoreExtensions;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;

namespace GeoMonsters.Game
{
    /// <summary>What a GeoPin looks like: the object it sits on (a cube, your own model) or one of the monsters.</summary>
    public enum PinLook { ThisObject, Blobbit, Fluffon, Glimmet, Rumbler, Pebblo }

    /// <summary>
    /// Pins this object to a real place on Earth.
    /// 1) Add it to any object in the scene (a cube is fine).
    /// 2) In Google Maps, right-click a spot, click the numbers to copy them, paste them into Coordinates.
    /// 3) Press Play / build: once the app knows where you are, the object appears at that spot.
    ///
    /// With ARCore Geospatial (outdoors, VPS) it becomes a real geospatial anchor and stays exactly there.
    /// With only GPS + compass (indoors, no API key) it is placed roughly in the right direction and distance.
    /// Size, height and anchor type can be changed while playing.
    /// </summary>
    public class GeoPin : MonoBehaviour
    {
        [Header("Where")]
        [Tooltip("Paste from Google Maps: right-click a spot, click the numbers. Example: 48.368370, 14.512900")]
        [SerializeField] private string coordinates = "48.368370, 14.512900"; // 30 m north of the editor start position

        [Tooltip("Metres above the ground (Terrain), above the roof (Rooftop) or above the phone's ground level (WGS84).")]
        [SerializeField] private float heightAboveGround = 0f;

        [Tooltip("Terrain = on the ground, Rooftop = on top of the building there, WGS84 = fixed altitude. Needs Geospatial.")]
        [SerializeField] private AnchorMode anchorType = AnchorMode.Terrain;

        [Tooltip("Which way the object faces, in degrees from north (90 = east).")]
        [SerializeField, Range(0f, 360f)] private float facingDegrees = 0f;

        [Header("Look")]
        [Tooltip("Keep this object's own look, or swap it for a monster.")]
        [SerializeField] private PinLook look = PinLook.ThisObject;

        [Tooltip("Multiplies the object's scale. A Unity cube with size 1 is one metre wide.")]
        [SerializeField, Min(0.01f)] private float size = 1f;

        [Tooltip("Show the name and distance above the object.")]
        [SerializeField] private bool showLabel = true;

        private enum Placement { None, Compass, Resolving, Anchored }

        private GeoCore ctx;
        private Renderer[] renderers;
        private Vector3 originalScale;
        private Placement placement = Placement.None;
        private Component anchor;
        private Vector3 compassPoint;
        private TextMesh label;
        private float appliedSize = -1f;
        private string placedSettings;
        private float nextAnchorAttempt;
        private Scene homeScene; // the lab scene this pin belongs to
        private System.Action cancelResolve; // stops an anchor request that is still running

        /// <summary>What the pin is doing right now (shown on the label).</summary>
        public string Status { get; private set; } = "waiting for location";

        /// <summary>The parsed coordinates, or null if the text is not "latitude, longitude".</summary>
        public GeoCoordinate? Target => GeoMath.TryParseCoordinates(coordinates, out GeoCoordinate c) ? c : (GeoCoordinate?)null;

        /// <summary>True once the object is visible somewhere (roughly with GPS, or exactly with an anchor).</summary>
        public bool IsPlaced => placement == Placement.Compass || placement == Placement.Anchored;

        /// <summary>True once it sits on an exact Geospatial anchor.</summary>
        public bool IsAnchored => placement == Placement.Anchored;

        /// <summary>Moves the pin to new coordinates from code (it is placed again on the next frame).</summary>
        public void MoveTo(GeoCoordinate target)
        {
            var inv = CultureInfo.InvariantCulture;
            coordinates = target.Latitude.ToString("F7", inv) + ", " + target.Longitude.ToString("F7", inv);
        }

        /// <summary>Sets everything from code, e.g. for objects you spawn while the app runs. Call it right after AddComponent.</summary>
        public void Setup(GeoCoordinate target, PinLook newLook, float newSize, AnchorMode newAnchorType)
        {
            MoveTo(target);
            look = newLook;
            size = newSize;
            anchorType = newAnchorType;
        }

        /// <summary>Terrain, Rooftop or WGS84. Changing it while playing places the pin again.</summary>
        public AnchorMode AnchorType
        {
            get => anchorType;
            set => anchorType = value;
        }

        private void Awake()
        {
            originalScale = transform.localScale;
            homeScene = gameObject.scene;
        }

        private void Start()
        {
            ctx = GeoCore.Instance;
            if (ctx == null)
            {
                Debug.LogWarning($"GeoPin '{name}': no GeoCore running. Put GeoPins in a lab scene (any scene with a Lab script).", this);
                enabled = false;
                return;
            }

            if (look != PinLook.ThisObject)
            {
                foreach (Renderer r in GetComponentsInChildren<Renderer>()) r.enabled = false; // hide the cube
                MonsterSpecies species = MonsterSpecies.All[(int)look - 1];
                MonsterVisual monster = MonsterVisual.Create(species, ctx.BaseMaterial, species.Name);
                monster.transform.SetParent(transform, false);
                renderers = monster.GetComponentsInChildren<Renderer>();
            }
            else
            {
                renderers = GetComponentsInChildren<Renderer>();
            }

            if (showLabel) label = CreateLabel();
            SetVisible(false);
            if (Target == null) Debug.LogWarning($"GeoPin '{name}': can't read the coordinates \"{coordinates}\".", this);
        }

        private void Update()
        {
            GeoCoordinate? target = Target;
            IGeoProvider location = ctx.Geo.Current;
            if (target == null) { Status = "bad coordinates"; return; }
            if (location == null) { Status = "waiting for location"; return; }

            // Changed where or how it is anchored while playing? Place it again.
            if (placement != Placement.None && placedSettings != Settings) Replace();

            bool geospatial = ctx.Geo.IsGeospatial;
            if (geospatial && (placement == Placement.None || placement == Placement.Compass) && Time.time >= nextAnchorAttempt)
            {
                StartCoroutine(PlaceWithAnchor(target.Value)); // upgrade to an exact anchor as soon as we can
            }
            else if (!geospatial && placement == Placement.None)
            {
                PlaceWithCompass(target.Value, location);
            }

            bool placed = placement == Placement.Compass || placement == Placement.Anchored;
            if (placed && !Mathf.Approximately(size, appliedSize)) ApplySize();
        }

        private void LateUpdate()
        {
            if (label == null || !label.gameObject.activeSelf) return;
            Bounds bounds = VisualBounds();
            label.transform.position = new Vector3(bounds.center.x, bounds.max.y + 0.2f, bounds.center.z);
            IGeoProvider location = ctx.Geo.Current;
            string distance = location != null && Target != null
                ? $"{GeoMath.DistanceMeters(location.Position, Target.Value):F0} m"
                : "";
            label.text = $"{name}  {distance}\n<size=32>{Status}</size>";
        }

        // ---------------- Placing ----------------

        /// <summary>Exact: ARCore turns lat/lng into a geospatial anchor (needs Geospatial tracking).</summary>
        private IEnumerator PlaceWithAnchor(GeoCoordinate target)
        {
            Placement before = placement;
            placement = Placement.Resolving;
            placedSettings = Settings;
            Status = $"resolving {anchorType} anchor...";
            ARAnchorManager anchors = ctx.AnchorManager;
            Quaternion facing = Quaternion.Euler(0f, facingDegrees, 0f); // EUN: Y up, Z north
            Component newAnchor = null;

            switch (anchorType)
            {
                case AnchorMode.Terrain:
                {
                    var promise = anchors.ResolveAnchorOnTerrainAsync(target.Latitude, target.Longitude, heightAboveGround, facing);
                    cancelResolve = promise.Cancel;
                    yield return promise;
                    cancelResolve = null;
                    Status = $"terrain anchor: {promise.Result.TerrainAnchorState}";
                    if (promise.Result.TerrainAnchorState == TerrainAnchorState.Success) newAnchor = promise.Result.Anchor;
                    break;
                }
                case AnchorMode.Rooftop:
                {
                    var promise = anchors.ResolveAnchorOnRooftopAsync(target.Latitude, target.Longitude, heightAboveGround, facing);
                    cancelResolve = promise.Cancel;
                    yield return promise;
                    cancelResolve = null;
                    Status = $"rooftop anchor: {promise.Result.RooftopAnchorState}";
                    if (promise.Result.RooftopAnchorState == RooftopAnchorState.Success) newAnchor = promise.Result.Anchor;
                    break;
                }
                default:
                {
                    double altitude = ctx.Geo.Geospatial.Altitude - 1.5 + heightAboveGround; // ground under the phone
                    newAnchor = anchors.AddAnchor(target.Latitude, target.Longitude, altitude, facing);
                    Status = newAnchor != null ? "WGS84 anchor" : "WGS84 anchor failed";
                    break;
                }
            }

            if (newAnchor == null)
            {
                placement = before;               // keep the rough placement if there was one
                nextAnchorAttempt = Time.time + 3f; // and try again in a few seconds
                yield break;
            }

            if (anchor != null) Destroy(anchor.gameObject);
            anchor = newAnchor;
            transform.SetParent(anchor.transform, false);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            placement = Placement.Anchored;
            SetVisible(true);
            ApplySize();
        }

        /// <summary>
        /// Rough: no Geospatial, so use GPS distance + bearing and the compass to work out
        /// where north is in the AR world. Accurate to roughly the GPS error (5-50 m).
        /// </summary>
        private void PlaceWithCompass(GeoCoordinate target, IGeoProvider location)
        {
#if !UNITY_EDITOR
            if (ARSession.state < ARSessionState.SessionTracking) { Status = "waiting for AR tracking"; return; }
#endif
            Transform cam = ctx.ArCamera != null ? ctx.ArCamera.transform : Camera.main.transform;
            float northYaw = cam.eulerAngles.y - location.HeadingDegrees; // world yaw that points north
            float bearing = (float)GeoMath.BearingDegrees(location.Position, target);
            float distance = (float)GeoMath.DistanceMeters(location.Position, target);
            Vector3 direction = Quaternion.Euler(0f, northYaw + bearing, 0f) * Vector3.forward;

            compassPoint = cam.position + direction * distance;
            compassPoint.y = cam.position.y - 1.5f + heightAboveGround; // phone is held about 1.5 m above the ground
            Unparent();
            transform.rotation = Quaternion.Euler(0f, northYaw + facingDegrees, 0f);
            placement = Placement.Compass;
            placedSettings = Settings;
            Status = $"GPS + compass (±{location.HorizontalAccuracy:F0} m)";
            SetVisible(true);
            ApplySize();
        }

        /// <summary>Scales the object and lifts it so its bottom (not its centre) sits on the pin point.</summary>
        private void ApplySize()
        {
            transform.localScale = originalScale * size;
            appliedSize = size;
            Vector3 pinPoint = placement == Placement.Anchored ? transform.parent.position : compassPoint;
            transform.position = pinPoint;
            float bottom = VisualBounds().min.y;
            transform.position += Vector3.up * (pinPoint.y - bottom);
        }

        /// <summary>Starts over, e.g. after changing the coordinates or anchor type while playing.</summary>
        public void Replace()
        {
            StopAllCoroutines();
            cancelResolve?.Invoke();
            cancelResolve = null;
            if (anchor != null) Destroy(anchor.gameObject); // destroyed at the end of the frame, after we unparent
            Unparent();
            anchor = null;
            placement = Placement.None;
            nextAnchorAttempt = 0f;
            SetVisible(false);
        }

        /// <summary>Everything that decides where the pin goes. Size is not in here: it changes live.</summary>
        private string Settings => $"{coordinates}|{heightAboveGround}|{anchorType}|{facingDegrees}";

        // ---------------- Helpers ----------------

        /// <summary>
        /// Takes the pin off its anchor and back into its lab scene. Anchors live under the XR Origin, which
        /// survives scene changes; without this the pin would stay alive after you leave the lab.
        /// </summary>
        private void Unparent()
        {
            transform.SetParent(null);
            if (homeScene.IsValid() && homeScene.isLoaded && gameObject.scene != homeScene)
                SceneManager.MoveGameObjectToScene(gameObject, homeScene);
        }

        private void SetVisible(bool visible)
        {
            foreach (Renderer r in renderers) r.enabled = visible;
            if (label != null) label.gameObject.SetActive(visible);
        }

        private Bounds VisualBounds()
        {
            Bounds bounds = new Bounds(transform.position, Vector3.zero);
            foreach (Renderer r in renderers) bounds.Encapsulate(r.bounds);
            return bounds;
        }

        private TextMesh CreateLabel()
        {
            var go = new GameObject($"{name} label"); // not a child, so the label keeps its size when the object is scaled
            var mesh = go.AddComponent<TextMesh>();
            mesh.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            go.GetComponent<MeshRenderer>().sharedMaterial = mesh.font.material;
            mesh.characterSize = 0.05f;
            mesh.fontSize = 48;
            mesh.richText = true;
            mesh.anchor = TextAnchor.LowerCenter;
            mesh.alignment = TextAlignment.Center;
            mesh.color = Color.white;
            go.AddComponent<FaceCamera>();
            return mesh;
        }

        /// <summary>
        /// Cleans up what lives outside this object: the label, the AR anchor (under the XR Origin,
        /// which survives scene changes) and an anchor request that is still running.
        /// </summary>
        private void OnDestroy()
        {
            if (label != null) Destroy(label.gameObject);
            cancelResolve?.Invoke();
            if (anchor != null) Destroy(anchor.gameObject);
        }
    }
}
