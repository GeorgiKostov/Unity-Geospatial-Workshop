using System.Text;
using GeoMonsters.Core;
using GeoMonsters.Geo;
using GeoMonsters.UI;
using UnityEngine;

namespace GeoMonsters.Labs
{
    /// <summary>
    /// LAB 1: GPS ONLY
    /// The plain phone location, without ARCore: Unity's Input.location (GPS, Wi-Fi, cell towers)
    /// and Input.compass, wrapped in DeviceGpsGeoProvider (Scripts/Geo/GeoProviders.cs).
    ///
    /// What you see: latitude/longitude, the accuracy estimate (often 5–50 m), the compass heading,
    /// and how far you have walked. Watch the accuracy number jump around, especially indoors.
    ///
    /// Try this:
    /// 1) Walk 20 m and compare "walked" with what you really walked.
    /// 2) Stand still for a minute: how far does the position drift without moving?
    /// 3) Change the 10 m goal below to 50 m and make a tiny "walk to unlock" game.
    ///
    /// Docs: https://docs.unity3d.com/ScriptReference/LocationService.html
    /// </summary>
    public class LabGps : Lab
    {
        public override string Title => "GPS only";
        public override string Goal => "Where the phone thinks it is, and how wrong that can be";

        private const float WalkGoalMeters = 10f;

        private GeoCoordinate? start;     // where we got the first fix
        private GeoCoordinate last;       // previous position, to add up the walked distance
        private float walkedMeters;
        private int updates;              // how many different positions we received
        private float bestAccuracy = float.MaxValue;

        protected override void OnLabStart()
        {
            Hud.SetSteps(
                "Allow location access",
                "Get a GPS fix",
                $"Walk {WalkGoalMeters:F0} m",
                "Get accuracy under 10 m (outdoors)");
            Hud.SetActions(new ActionSpec("RESET", ResetWalk, Theme.Gray));
        }

        protected override void OnLabUpdate()
        {
            // In the editor there is no real GPS, so use the fake one (WASD). On the phone: real GPS only.
            IGeoProvider gps = Application.isEditor ? Geo.Current : Geo.Gps;
            Hud.CompleteStep(0, !Geo.PermissionStatus.StartsWith("DENIED") && Geo.PermissionStatus != "requesting");

            if (gps == null || !gps.HasFix)
            {
                Hud.SetCard("Waiting for the first GPS fix...\nThis can take 10–30 s. Indoors it may never come: try a window.");
                return;
            }
            Hud.CompleteStep(1);

            // Add up the distance between consecutive positions
            GeoCoordinate here = gps.Position;
            if (start == null)
            {
                start = here;
                last = here;
            }
            double step = GeoMath.DistanceMeters(last, here);
            if (step > 0.01)
            {
                walkedMeters += (float)step;
                last = here;
                updates++;
            }
            bestAccuracy = Mathf.Min(bestAccuracy, gps.HorizontalAccuracy);
            Hud.CompleteStep(2, walkedMeters >= WalkGoalMeters);
            Hud.CompleteStep(3, gps.HorizontalAccuracy < 10f);

            var sb = new StringBuilder();
            sb.AppendLine($"<b>{here.Latitude:F6}, {here.Longitude:F6}</b>");
            sb.AppendLine($"Accuracy  <b>±{gps.HorizontalAccuracy:F0} m</b>   (best so far ±{bestAccuracy:F0} m)");
            sb.AppendLine($"Compass   <b>{gps.HeadingDegrees:F0}°</b>  {Direction(gps.HeadingDegrees)}");
            sb.AppendLine($"Walked    <b>{walkedMeters:F1} m</b>   straight line from start {GeoMath.DistanceMeters(start.Value, here):F1} m");
            sb.Append($"<size=28><color=#B8BFD1>{updates} position updates. ±X m means: 68% chance you are within X m.</color></size>");
            Hud.SetCard(sb.ToString());
        }

        private void ResetWalk()
        {
            start = null;
            walkedMeters = 0;
            updates = 0;
            bestAccuracy = float.MaxValue;
            Hud.ShowMessage("Walk counter reset");
        }

        /// <summary>0° = north, 90° = east... as a compass letter.</summary>
        private static string Direction(float degrees)
        {
            string[] names = { "N", "NE", "E", "SE", "S", "SW", "W", "NW" };
            return names[Mathf.RoundToInt(degrees / 45f) % 8];
        }
    }
}
