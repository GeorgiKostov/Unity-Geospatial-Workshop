using System.Collections.Generic;
using System.Globalization;
using System.Text;
using GeoMonsters.Core;
using GeoMonsters.Game;
using GeoMonsters.Geo;
using GeoMonsters.UI;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using Google.XR.ARCoreExtensions;

namespace GeoMonsters.Labs
{
    /// <summary>
    /// LAB 4: PIN IT
    /// Every object in this scene with a GeoPin component appears at its real coordinates.
    /// The work happens in GeoPin.cs; this lab only lists the pins and their status.
    ///
    /// How to add your own (in the Unity editor):
    /// 1) GameObject > 3D Object > Cube (or drag in any model).
    /// 2) Add Component > GeoPin.
    /// 3) Google Maps: right-click a spot, click the numbers to copy them, paste into Coordinates.
    /// 4) Set Size (metres), Height above ground and Anchor Type (Terrain / Rooftop / WGS84).
    ///
    /// Outdoors with VPS each pin becomes a Geospatial anchor and stays exactly in place.
    /// Indoors (GPS only) it is placed roughly, using GPS distance + compass direction.
    ///
    /// The other way round: with VPS, tap a building or the street. ARCore turns the tapped spot into
    /// latitude/longitude (AREarthManager.Convert) and a new cube is pinned there. The coordinates are copied,
    /// so you can paste them into a GeoPin and the cube is there next time too.
    ///
    /// Try this:
    /// 1) Pin a cube on the roof of the building you are in (Rooftop, Height 2).
    /// 2) Make a 20 m tall pillar (Size 1, scale Y 20) at a landmark you can see from far away.
    /// 3) Swap Look to a monster and give it Size 5.
    /// </summary>
    public class LabPin : Lab
    {
        public override string Title => "Pin it";
        public override string Goal => "Put any object at real coordinates: size, height, anchor type";

        [Tooltip("How far in front of you MOVE HERE puts the first pin.")]
        [SerializeField] private float moveHereDistance = 8f;

        private readonly List<GeoPin> pins = new List<GeoPin>();
        private List<XRRaycastHit> streetscapeHits = new List<XRRaycastHit>();
        private readonly List<ARRaycastHit> planeHits = new List<ARRaycastHit>();

        protected override void OnLabStart()
        {
            pins.AddRange(FindObjectsByType<GeoPin>());
            Hud.SetSteps(
                "Get a location",
                "The pins appear (roughly, with GPS)",
                "Get VPS: the pins lock to their exact spot",
                "Tap a building or the street to pin a new cube");
            Hud.SetActions(new ActionSpec("PIN IN FRONT OF ME", MoveFirstPinHere, Theme.Gray));
            if (pins.Count == 0) Hud.ShowMessage("No GeoPins in this scene.\nAdd one: Add Component > GeoPin", 6f);
        }

        protected override void OnLabUpdate()
        {
            IGeoProvider location = Geo.Current;
            Hud.CompleteStep(0, location != null);

            bool anyPlaced = false, anyAnchored = false, allFar = pins.Count > 0;
            var sb = new StringBuilder();
            foreach (GeoPin pin in pins)
            {
                anyPlaced |= pin.IsPlaced;
                anyAnchored |= pin.IsAnchored;
                double meters = location != null && pin.Target != null
                    ? GeoMath.DistanceMeters(location.Position, pin.Target.Value)
                    : double.NaN;
                allFar &= meters > FarAway;
                sb.AppendLine($"<b>{pin.name}</b>  {FormatDistance(meters)}  <color=#B8BFD1>{pin.Status}</color>");
            }
            Hud.CompleteStep(1, anyPlaced);
            Hud.CompleteStep(2, anyAnchored);

            if (location != null && allFar)
                sb.AppendLine("<color=#F2B035>All pins are far away (they are near the lecture room). " +
                              "Press PIN IN FRONT OF ME, or paste coordinates near you into a GeoPin.</color>");
            if (location != null && !Geo.IsGeospatial)
                sb.Append("<size=28><color=#F2B035>GPS only: positions are rough. Go outside for VPS.</color></size>");
            Hud.SetCard(sb.ToString().TrimEnd());
        }

        /// <summary>Tap → a point in the Unity world → latitude/longitude → a new GeoPin there.</summary>
        protected override void OnTap(Vector2 screenPosition)
        {
            if (!Geo.IsGeospatial)
            {
                Hud.ShowMessage("Tapping to pin needs VPS.\nGo outside and point at buildings first.");
                return;
            }

            // 1) What did the tap hit? Google's building/terrain meshes first, then detected floors.
            Pose hit;
            if (Core.RaycastManager.RaycastStreetscapeGeometry(screenPosition, ref streetscapeHits) && streetscapeHits.Count > 0)
                hit = streetscapeHits[0].pose;
            else if (Core.RaycastManager.Raycast(screenPosition, planeHits, TrackableType.PlaneWithinPolygon))
                hit = planeHits[0].pose;
            else
            {
                Hud.ShowMessage("Nothing hit. Tap a building, the street or a detected floor.");
                return;
            }

            // 2) Unity position → real-world coordinates
            GeospatialPose geo = Core.EarthManager.Convert(hit);
            var target = new GeoCoordinate(geo.Latitude, geo.Longitude);

            // 3) A new cube with a GeoPin at those coordinates
            GameObject cube = CreatePrimitive(PrimitiveType.Cube, Theme.Accent, Vector3.one * 0.5f, keepCollider: true);
            cube.name = $"Tapped pin {pins.Count + 1}";
            GeoPin pin = cube.AddComponent<GeoPin>();
            pin.Setup(target, PinLook.ThisObject, 1f, AnchorMode.Terrain);
            pins.Add(pin);
            Hud.CompleteStep(3);

            var inv = CultureInfo.InvariantCulture;
            GUIUtility.systemCopyBuffer = geo.Latitude.ToString("F7", inv) + ", " + geo.Longitude.ToString("F7", inv);
            Hud.ShowMessage($"Pinned at {GUIUtility.systemCopyBuffer}\n(copied: paste it into a GeoPin to keep it)", 4f);
        }

        /// <summary>Handy indoors: puts the first pin a few metres in front of you.</summary>
        private void MoveFirstPinHere()
        {
            if (pins.Count == 0 || Geo.Current == null) return;
            GeoCoordinate ahead = GeoMath.Offset(Geo.Current.Position, Geo.Current.HeadingDegrees, moveHereDistance);
            pins[0].MoveTo(ahead);
            Hud.ShowMessage($"{pins[0].name} is now {moveHereDistance:F0} m straight ahead, on the ground.\n" +
                            "Look at the floor in front of you.", 4f);
        }

        private const double FarAway = 1000; // metres: further than this you won't see a pin

        private static string FormatDistance(double meters)
        {
            if (double.IsNaN(meters)) return "?";
            return meters < FarAway ? $"{meters:F0} m" : $"{meters / 1000:F1} km";
        }
    }
}
