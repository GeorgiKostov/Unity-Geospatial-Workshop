using System.Globalization;
using System.Text;
using GeoMonsters.Geo;
using GeoMonsters.UI;
using Google.XR.ARCoreExtensions;
using UnityEngine;

namespace GeoMonsters.Showcase
{
    /// <summary>
    /// The heart of the Geospatial API: AREarthManager.CameraGeospatialPose.
    /// Shows lat/lng/altitude/heading with their accuracies, compares them with plain GPS,
    /// explains every EarthState error and checks VPS coverage at the current spot.
    /// </summary>
    public class EarthMode : DemoMode
    {
        public override string TabName => "EARTH";

        public override string Description =>
            "Where am I, really? AREarthManager.CameraGeospatialPose: position, altitude and heading with accuracies. " +
            "Point the camera at buildings across the street and watch the accuracy drop from GPS level (~10 m) to VPS level (~1 m).";

        public override void Enter()
        {
            UI.SetActions(
                new ActionSpec("CHECK VPS", () =>
                {
                    Ctx.Geo.RecheckVps();
                    UI.ShowMessage("Asking Google whether VPS covers this spot...");
                }),
                new ActionSpec("COPY", CopyCoordinates, ShowcaseUI.Gray),
                new ActionSpec("GOOGLE MAPS", OpenInMaps, ShowcaseUI.Green));
        }

        public override void Tick()
        {
            GeospatialGeoProvider g = Ctx.Geo.Geospatial;
            var sb = new StringBuilder();
            sb.AppendLine($"Earth state: <b>{g.EarthState}</b>   tracking: <b>{g.TrackingState}</b>");

            if (g.EarthState != EarthState.Enabled)
            {
                sb.AppendLine($"<color=#ffb347>{Explain(g.EarthState)}</color>");
            }
            else if (!g.HasFix)
            {
                sb.AppendLine("<color=#ffb347>Localizing... hold the phone up and look at buildings, not the ground.</color>");
            }
            else
            {
                GeospatialPose pose = g.Pose;
                sb.AppendLine($"Lat <b>{pose.Latitude:F7}</b>   Lng <b>{pose.Longitude:F7}</b>");
                sb.AppendLine($"Altitude <b>{pose.Altitude:F1} m</b> (WGS84 ellipsoid, not sea level)");
                sb.AppendLine($"Heading <b>{g.HeadingDegrees:F0}°</b> ±{pose.OrientationYawAccuracy:F1}°");
                sb.AppendLine($"Accuracy ±{pose.HorizontalAccuracy:F1} m horizontal, ±{pose.VerticalAccuracy:F1} m vertical");
                sb.AppendLine(Quality(pose.HorizontalAccuracy, pose.OrientationYawAccuracy));
            }

            DeviceGpsGeoProvider gps = Ctx.Geo.Gps;
            if (gps.HasFix)
            {
                string compare = g.HasFix
                    ? $" → <b>{GeoMath.DistanceMeters(gps.Position, g.Position):F1} m</b> away from Geospatial"
                    : "";
                sb.AppendLine($"Phone GPS: {gps.Position.Latitude:F5}, {gps.Position.Longitude:F5} ±{gps.HorizontalAccuracy:F0} m{compare}");
            }
            else
            {
                sb.AppendLine("Phone GPS: no fix yet");
            }
            sb.Append($"VPS coverage here: <b>{Ctx.Geo.VpsStatus}</b>");
            UI.SetCard(sb.ToString());
        }

        /// <summary>Rough traffic light, similar to the thresholds in Google's Geospatial sample.</summary>
        private static string Quality(double horizontal, double yaw)
        {
            if (horizontal <= 1.5 && yaw <= 5) return "<color=#5fe35f>●●● Excellent: low estimated error (VPS level)</color>";
            if (horizontal <= 5 && yaw <= 15) return "<color=#c8e35f>●●○ Good: fine for anchors</color>";
            if (horizontal <= 20) return "<color=#ffb347>●○○ GPS level: anchors will drift</color>";
            return "<color=#ff6b6b>○○○ Poor: look at buildings across the street</color>";
        }

        /// <summary>What each EarthState error means in practice.</summary>
        public static string Explain(EarthState state)
        {
            switch (state)
            {
                case EarthState.ErrorNotAuthorized:
                    return "Not authorized: API key missing or wrong, or the ARCore API is not enabled in Google Cloud. " +
                           "Set GEOMONSTERS_ARCORE_API_KEY and rebuild (guide Part D).";
                case EarthState.ErrorResourcesExhausted:
                    return "Quota exhausted for the Google Cloud project. Wait a minute or check the quota page.";
                case EarthState.ErrorPackageTooOld:
                    return "ARCore Extensions is too old for the Google service. Update the package.";
                case EarthState.ErrorGeospatialModeDisabled:
                    return "GeospatialMode is disabled in the ARCore Extensions config.";
                case EarthState.ErrorEarthNotReady:
                case EarthState.ErrorSessionNotReady:
                    return "Starting up... (AR session not ready yet). In the editor this stays here: Geospatial needs a phone.";
                default:
                    return "Internal error. Check logcat (adb logcat -s Unity ARCore).";
            }
        }

        private void CopyCoordinates()
        {
            IGeoProvider location = Ctx.Geo.Current;
            if (location == null) return;
            GUIUtility.systemCopyBuffer = Format(location.Position);
            UI.ShowMessage("Copied: " + GUIUtility.systemCopyBuffer);
        }

        private void OpenInMaps()
        {
            IGeoProvider location = Ctx.Geo.Current;
            if (location == null) return;
            Application.OpenURL("https://www.google.com/maps/search/?api=1&query=" + Format(location.Position));
        }

        private static string Format(GeoCoordinate c)
        {
            return c.Latitude.ToString("F7", CultureInfo.InvariantCulture) + "," +
                   c.Longitude.ToString("F7", CultureInfo.InvariantCulture);
        }
    }
}
