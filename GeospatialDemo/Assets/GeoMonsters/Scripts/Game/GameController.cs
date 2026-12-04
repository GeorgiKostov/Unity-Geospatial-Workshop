using System.Collections;
using System.Collections.Generic;
using System.Text;
using GeoMonsters.Geo;
using GeoMonsters.UI;
using Google.XR.ARCoreExtensions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace GeoMonsters.Game
{
    /// <summary>How a monster is pinned to the real world in AR.</summary>
    public enum AnchorMode
    {
        Terrain,  // ResolveAnchorOnTerrainAsync: height = ground at that lat/lng (Google's terrain model)
        Rooftop,  // ResolveAnchorOnRooftopAsync: on top of the building at that lat/lng, or ground
        Wgs84     // AddAnchor: absolute altitude above the WGS84 ellipsoid (we use the phone's altitude minus 1.5 m)
    }

    /// <summary>
    /// The "Pokémon-like" loop: walk on the map, monsters spawn around you,
    /// switch to AR, see them standing at their real-world coordinates, tap to catch.
    /// </summary>
    public class GameController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GeoLocationService geo;
        [SerializeField] private GameUI ui;
        [SerializeField] private ARAnchorManager anchorManager;
        [SerializeField] private ARSession arSession;
        [SerializeField] private Camera arCamera;
        [SerializeField] private StreetscapeVisualizer streetscape;
        [SerializeField] private Material monsterMaterial;

        [Header("Spawning")]
        [SerializeField] private int spawnCount = 6;
        [SerializeField] private float spawnMinDistance = 15f;
        [SerializeField] private float spawnMaxDistance = 60f;
        [Tooltip("Optional fixed spots, e.g. around your campus. Used in addition to random spawns.")]
        [SerializeField] private List<GeoCoordinate> fixedSpawns = new List<GeoCoordinate>();

        [Header("AR")]
        [Tooltip("Monsters closer than this are placed in AR.")]
        [SerializeField] private float arVisibleDistance = 80f;
        [SerializeField] private AnchorMode anchorMode = AnchorMode.Terrain;

        private readonly List<Monster> monsters = new List<Monster>();
        private bool isMapMode = true;
        private bool spawned;
        private int caughtCount;
        private Monster fallbackMonster;

        private void Start()
        {
            ui.Build();
            ui.ModeButtonPressed += ToggleMode;
            ui.AnchorButtonPressed += CycleAnchorMode;
            ui.StreetscapeButtonPressed += ToggleStreetscape;
            ui.RespawnButtonPressed += Respawn;
            ui.SetMapMode(true);
            ui.ShowMessage("Walk around to find monsters!\nThen switch to AR VIEW.", 5f);
        }

        private void Update()
        {
            IGeoProvider location = geo.Current;
            if (location != null && !spawned)
            {
                SpawnAround(location.Position);
            }

            if (isMapMode) UpdateMap(location);
            else UpdateAr(location);

            HandleTap();
            UpdateTexts(location);
        }

        // ---------------- Spawning ----------------

        /// <summary>Creates monsters at random spots around a position (plus the fixed spots).</summary>
        private void SpawnAround(GeoCoordinate center)
        {
            ClearMonsters();
            for (int i = 0; i < spawnCount; i++)
            {
                double bearing = Random.Range(0f, 360f);
                double distance = Random.Range(spawnMinDistance, spawnMaxDistance);
                AddMonster(GeoMath.Offset(center, bearing, distance));
            }
            foreach (GeoCoordinate spot in fixedSpawns) AddMonster(spot);
            spawned = true;
        }

        private void AddMonster(GeoCoordinate position)
        {
            var species = MonsterSpecies.All[Random.Range(0, MonsterSpecies.All.Length)];
            var monster = new Monster { Id = monsters.Count, Species = species, Position = position };
            monster.MapMarker = ui.CreateMapMarker(species.Name, species.Color);
            monsters.Add(monster);
        }

        private void Respawn()
        {
            spawned = false;
            ui.ShowMessage("New monsters appeared around you!");
        }

        private void ClearMonsters()
        {
            foreach (Monster monster in monsters) RemoveFromWorld(monster);
            monsters.Clear();
            fallbackMonster = null;
        }

        // ---------------- Map mode ----------------

        private void UpdateMap(IGeoProvider location)
        {
            if (location == null) return;
            ui.Map.SetCenter(location.Position);
            ui.PlayerMarker.localRotation = Quaternion.Euler(0, 0, -location.HeadingDegrees);
            foreach (Monster monster in monsters)
            {
                if (monster.MapMarker == null) continue;
                monster.MapMarker.anchoredPosition = ui.Map.ToMapPosition(monster.Position);
            }
        }

        // ---------------- AR mode ----------------

        /// <summary>
        /// With Geospatial: every nearby monster gets a real geospatial anchor.
        /// Without it (no VPS, no API key, indoors): the nearest monster appears in front of you.
        /// </summary>
        private void UpdateAr(IGeoProvider location)
        {
            if (location == null) return;
            if (geo.IsGeospatial)
            {
                foreach (Monster monster in monsters)
                {
                    if (monster.Caught || monster.Resolving || monster.ArObject != null) continue;
                    if (GeoMath.DistanceMeters(location.Position, monster.Position) > arVisibleDistance) continue;
                    StartCoroutine(PlaceWithGeospatialAnchor(monster));
                }
            }
            else if (fallbackMonster == null || fallbackMonster.Caught)
            {
                PlaceNearestInFront(location.Position);
            }
        }

        private IEnumerator PlaceWithGeospatialAnchor(Monster monster)
        {
            monster.Resolving = true;
            monster.AnchorInfo = $"resolving {anchorMode}...";
            Component anchor = null;
            double lat = monster.Position.Latitude;
            double lng = monster.Position.Longitude;
            Quaternion eunRotation = Quaternion.identity; // the visual turns to face the camera anyway

            switch (anchorMode)
            {
                case AnchorMode.Terrain:
                {
                    ResolveAnchorOnTerrainPromise promise = anchorManager.ResolveAnchorOnTerrainAsync(lat, lng, 0, eunRotation);
                    yield return promise;
                    ResolveAnchorOnTerrainResult result = promise.Result;
                    monster.AnchorInfo = $"terrain: {result.TerrainAnchorState}";
                    if (result.TerrainAnchorState == TerrainAnchorState.Success) anchor = result.Anchor;
                    break;
                }
                case AnchorMode.Rooftop:
                {
                    ResolveAnchorOnRooftopPromise promise = anchorManager.ResolveAnchorOnRooftopAsync(lat, lng, 0, eunRotation);
                    yield return promise;
                    ResolveAnchorOnRooftopResult result = promise.Result;
                    monster.AnchorInfo = $"rooftop: {result.RooftopAnchorState}";
                    if (result.RooftopAnchorState == RooftopAnchorState.Success) anchor = result.Anchor;
                    break;
                }
                default:
                {
                    double altitude = geo.Geospatial.Altitude - 1.5; // roughly the ground under the phone
                    anchor = anchorManager.AddAnchor(lat, lng, altitude, eunRotation);
                    monster.AnchorInfo = anchor != null ? "WGS84: ok" : "WGS84: failed";
                    break;
                }
            }

            monster.Resolving = false;
            if (anchor == null || monster.Caught) yield break;
            monster.Anchor = anchor;
            MonsterVisual visual = MonsterVisual.Create(monster.Species, monsterMaterial, monster.Species.Name);
            visual.transform.SetParent(anchor.transform, false);
            monster.ArObject = visual.gameObject;
        }

        /// <summary>Fallback "encounter": no geospatial tracking, so just put it 3 m ahead on the floor.</summary>
        private void PlaceNearestInFront(GeoCoordinate here)
        {
            Monster nearest = null;
            double best = double.MaxValue;
            foreach (Monster monster in monsters)
            {
                if (monster.Caught) continue;
                double d = GeoMath.DistanceMeters(here, monster.Position);
                if (d < best)
                {
                    best = d;
                    nearest = monster;
                }
            }
            if (nearest == null || arSession == null || ARSession.state < ARSessionState.SessionTracking) return;

            Vector3 forward = arCamera.transform.forward;
            forward.y = 0;
            if (forward.sqrMagnitude < 0.01f) return;
            Vector3 position = arCamera.transform.position + forward.normalized * 3f + Vector3.down * 1.3f;
            MonsterVisual visual = MonsterVisual.Create(nearest.Species, monsterMaterial, nearest.Species.Name);
            visual.transform.position = position;
            nearest.ArObject = visual.gameObject;
            nearest.AnchorInfo = "fallback: in front of you (no geospatial)";
            fallbackMonster = nearest;
            ui.ShowMessage($"A wild {nearest.Species.Name} appeared!\n(fallback placement, no Geospatial fix)");
        }

        // ---------------- Catching ----------------

        private void HandleTap()
        {
            if (isMapMode || !Input.GetMouseButtonDown(0)) return;
            if (IsPointerOverUi()) return;
            Ray ray = arCamera.ScreenPointToRay(Input.mousePosition);
            if (!Physics.Raycast(ray, out RaycastHit hit, 200f)) return;
            foreach (Monster monster in monsters)
            {
                if (monster.ArObject != null && hit.collider.gameObject == monster.ArObject && !monster.Caught)
                {
                    StartCoroutine(ThrowAndCatch(monster));
                    return;
                }
            }
        }

        private static bool IsPointerOverUi()
        {
            if (EventSystem.current == null) return false;
            if (Input.touchCount > 0) return EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId);
            return EventSystem.current.IsPointerOverGameObject();
        }

        /// <summary>Throws a ball in an arc, then the monster shrinks into it.</summary>
        private IEnumerator ThrowAndCatch(Monster monster)
        {
            monster.Caught = true;
            GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Destroy(ball.GetComponent<Collider>());
            ball.transform.localScale = Vector3.one * 0.15f;
            ball.GetComponent<Renderer>().sharedMaterial = new Material(monsterMaterial) { color = Color.red };

            Vector3 start = arCamera.transform.position + arCamera.transform.forward * 0.3f + Vector3.down * 0.2f;
            Vector3 target = monster.ArObject.transform.position + Vector3.up * monster.Species.Size * 0.6f;
            const float flightTime = 0.6f;
            for (float t = 0; t < flightTime; t += Time.deltaTime)
            {
                float k = t / flightTime;
                ball.transform.position = Vector3.Lerp(start, target, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * 0.6f;
                yield return null;
            }

            Transform monsterTransform = monster.ArObject.transform;
            Vector3 startScale = monsterTransform.localScale;
            for (float t = 0; t < 0.4f; t += Time.deltaTime)
            {
                monsterTransform.localScale = Vector3.Lerp(startScale, Vector3.zero, t / 0.4f);
                yield return null;
            }
            Destroy(ball);
            RemoveFromWorld(monster);
            caughtCount++;
            ui.ShowMessage($"Gotcha! {monster.Species.Name} was caught!");
        }

        private static void RemoveFromWorld(Monster monster)
        {
            if (monster.ArObject != null) Destroy(monster.ArObject);
            if (monster.Anchor != null) Destroy(monster.Anchor.gameObject);
            if (monster.MapMarker != null) Destroy(monster.MapMarker.gameObject);
            monster.ArObject = null;
            monster.Anchor = null;
            monster.MapMarker = null;
        }

        // ---------------- Buttons ----------------

        private void ToggleMode()
        {
            isMapMode = !isMapMode;
            ui.SetMapMode(isMapMode);
            if (!isMapMode)
            {
                ui.ShowMessage(geo.IsGeospatial
                    ? "Look around: monsters stand at their real coordinates."
                    : "No Geospatial fix yet.\nPoint the camera at buildings and streets.", 4f);
            }
        }

        private void CycleAnchorMode()
        {
            anchorMode = (AnchorMode)(((int)anchorMode + 1) % 3);
            ui.AnchorButtonText.text = $"ANCHOR: {anchorMode.ToString().ToUpper()}";
            // Re-place every monster with the new anchor type
            foreach (Monster monster in monsters)
            {
                if (monster.Caught) continue;
                if (monster.ArObject != null) Destroy(monster.ArObject);
                if (monster.Anchor != null) Destroy(monster.Anchor.gameObject);
                monster.ArObject = null;
                monster.Anchor = null;
            }
            fallbackMonster = null;
        }

        private void ToggleStreetscape()
        {
            streetscape.Visible = !streetscape.Visible;
            ui.StreetscapeButtonText.text = streetscape.Visible ? "BUILDINGS: ON" : "BUILDINGS: OFF";
        }

        // ---------------- HUD text ----------------

        private void UpdateTexts(IGeoProvider location)
        {
            int remaining = 0;
            foreach (Monster monster in monsters) if (!monster.Caught) remaining++;
            ui.TitleText.text = $"GEO MONSTERS   caught {caughtCount}   left {remaining}";
            ui.StatusText.text = location == null
                ? "Waiting for location..."
                : $"{location.Name}   ±{location.HorizontalAccuracy:F1} m   heading {location.HeadingDegrees:F0}°";

            var sb = new StringBuilder();
            GeospatialGeoProvider g = geo.Geospatial;
            sb.AppendLine($"Location permission: {geo.PermissionStatus}   AR session: {ARSession.state}");
            sb.AppendLine($"Earth: {g.EarthState} / {g.TrackingState}   VPS here: {geo.VpsStatus}");
            if (g.HasFix)
                sb.AppendLine($"Geospatial ±{g.HorizontalAccuracy:F1} m, yaw ±{g.YawAccuracy:F1}°, alt {g.Altitude:F1} m");
            if (location != null)
                sb.AppendLine($"You: {location.Position}");
            sb.AppendLine($"Streetscape: {streetscape.BuildingCount} buildings, {streetscape.TerrainCount} terrain   Anchor mode: {anchorMode}");
            Monster closest = Closest(location);
            if (closest != null)
                sb.Append($"Nearest: {closest.Species.Name} {GeoMath.DistanceMeters(location.Position, closest.Position):F0} m, {closest.AnchorInfo}");
            ui.DebugText.text = sb.ToString();
        }

        private Monster Closest(IGeoProvider location)
        {
            if (location == null) return null;
            Monster best = null;
            double bestDistance = double.MaxValue;
            foreach (Monster monster in monsters)
            {
                if (monster.Caught) continue;
                double d = GeoMath.DistanceMeters(location.Position, monster.Position);
                if (d < bestDistance)
                {
                    bestDistance = d;
                    best = monster;
                }
            }
            return best;
        }
    }
}
