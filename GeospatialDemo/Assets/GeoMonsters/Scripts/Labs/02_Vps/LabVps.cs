using System.Globalization;
using System.Text;
using GeoMonsters.Core;
using GeoMonsters.Geo;
using GeoMonsters.UI;
using Google.XR.ARCoreExtensions;
using UnityEngine;

namespace GeoMonsters.Labs
{
    /// <summary>
    /// LAB 2: VPS (ARCore GEOSPATIAL)
    /// The phone sends Google its rough GPS position plus what the camera sees. Google matches that
    /// against its Visual Positioning System (VPS), built from Street View, and returns an exact pose.
    ///
    /// Key API: AREarthManager.EarthState (is Geospatial allowed? needs the API key),
    /// AREarthManager.CameraGeospatialPose (lat, lng, altitude, rotation and their accuracies),
    /// AREarthManager.CheckVpsAvailabilityAsync (is there VPS data here?).
    ///
    /// Try this:
    /// 1) Compare the GPS line with the VPS line: how many metres apart are they?
    /// 2) Point at the sky, then at buildings: watch the accuracy change.
    /// 3) Change GoodAccuracy below to 1 m: how long does it take to get there?
    ///
    /// Docs: https://developers.google.com/ar/develop/unity-arf/geospatial/developer-guide-android
    /// </summary>
    public class LabVps : Lab
    {
        public override string Title => "VPS";
        public override string Goal => "Metre-accurate position by matching the camera to Street View";

        private const double GoodAccuracy = 3.0; // metres

        protected override void OnLabStart()
        {
            Hud.SetSteps(
                "API key works (Earth enabled)",
                "VPS covers this spot",
                "Point the camera at buildings",
                $"Accuracy better than {GoodAccuracy:F0} m");
            Hud.SetActions(
                new ActionSpec("CHECK VPS", () =>
                {
                    Geo.RecheckVps();
                    Hud.ShowMessage("Asking Google whether VPS covers this spot...");
                }),
                new ActionSpec("COPY", CopyCoordinates, Theme.Gray),
                new ActionSpec("MAPS", OpenInGoogleMaps, Theme.Green));
        }

        protected override void OnLabUpdate()
        {
            GeospatialGeoProvider vps = Geo.Geospatial;
            Hud.CompleteStep(0, vps.EarthState == EarthState.Enabled);
            Hud.CompleteStep(1, Geo.VpsStatus.Contains("Available"));
            Hud.CompleteStep(2, vps.HasFix);
            Hud.CompleteStep(3, vps.HasFix && vps.HorizontalAccuracy <= GoodAccuracy);

            var sb = new StringBuilder();
            if (Application.isEditor)
            {
                sb.AppendLine("<color=#F2B035>VPS needs the phone: ARCore does not run in the Unity editor.</color>");
            }
            else if (vps.EarthState != EarthState.Enabled)
            {
                sb.AppendLine($"<color=#F2B035>{ExplainEarthState(vps.EarthState)}</color>");
            }
            else if (!vps.HasFix)
            {
                sb.AppendLine("<color=#F2B035>Localizing... hold the phone up and look at building fronts, not the ground.</color>");
            }
            else
            {
                // The full geospatial pose of the camera
                GeospatialPose pose = vps.Pose;
                sb.AppendLine($"VPS  <b>{pose.Latitude:F7}, {pose.Longitude:F7}</b>");
                sb.AppendLine($"Accuracy <b>±{pose.HorizontalAccuracy:F1} m</b>   heading {vps.HeadingDegrees:F0}° ±{pose.OrientationYawAccuracy:F1}°");
                sb.AppendLine($"Altitude {pose.Altitude:F1} m <size=26>(above the WGS84 ellipsoid, not sea level)</size>");
                sb.AppendLine(Quality(pose.HorizontalAccuracy));
            }

            // The phone GPS, for comparison
            DeviceGpsGeoProvider gps = Geo.Gps;
            if (gps.HasFix)
            {
                string apart = vps.HasFix ? $", {GeoMath.DistanceMeters(gps.Position, vps.Position):F1} m from VPS" : "";
                sb.AppendLine($"GPS  {gps.Position.Latitude:F5}, {gps.Position.Longitude:F5} ±{gps.HorizontalAccuracy:F0} m{apart}");
            }
            sb.Append($"<size=28><color=#B8BFD1>VPS coverage here: {Geo.VpsStatus}</color></size>");
            Hud.SetCard(sb.ToString());
        }

        /// <summary>A traffic light, roughly like the thresholds in Google's Geospatial sample.</summary>
        private static string Quality(double horizontal)
        {
            if (horizontal <= 1.5) return "<color=#5BD17A>●●●  Excellent: VPS level</color>";
            if (horizontal <= 5) return "<color=#C8E35F>●●○  Good: fine for anchors</color>";
            if (horizontal <= 20) return "<color=#F2B035>●○○  GPS level: anchors will drift</color>";
            return "<color=#EB5454>○○○  Poor: look at buildings across the street</color>";
        }

        /// <summary>What each EarthState error means in practice.</summary>
        private static string ExplainEarthState(EarthState state)
        {
            switch (state)
            {
                case EarthState.ErrorNotAuthorized:
                    return "Not authorized: the API key is missing or wrong, or the ARCore API is off in Google Cloud. See the setup guide.";
                case EarthState.ErrorResourcesExhausted:
                    return "The Google Cloud project is out of quota. Wait a minute.";
                case EarthState.ErrorPackageTooOld:
                    return "ARCore Extensions is too old for Google's service.";
                case EarthState.ErrorGeospatialModeDisabled:
                    return "Geospatial is switched off in the ARCore Extensions config.";
                case EarthState.ErrorEarthNotReady:
                case EarthState.ErrorSessionNotReady:
                    return "Starting up the AR session...";
                default:
                    return "Internal error. Check the log: adb logcat -s Unity ARCore";
            }
        }

        private void CopyCoordinates()
        {
            if (Geo.Current == null) return;
            GUIUtility.systemCopyBuffer = Format(Geo.Current.Position);
            Hud.ShowMessage("Copied " + GUIUtility.systemCopyBuffer);
        }

        private void OpenInGoogleMaps()
        {
            if (Geo.Current == null) return;
            Application.OpenURL("https://www.google.com/maps/search/?api=1&query=" + Format(Geo.Current.Position));
        }

        private static string Format(GeoCoordinate c)
        {
            return c.Latitude.ToString("F7", CultureInfo.InvariantCulture) + ", " +
                   c.Longitude.ToString("F7", CultureInfo.InvariantCulture);
        }
    }
}
