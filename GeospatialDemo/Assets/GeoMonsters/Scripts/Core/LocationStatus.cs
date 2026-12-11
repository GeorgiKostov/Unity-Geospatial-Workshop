using System.Text;
using GeoMonsters.Geo;
using Google.XR.ARCoreExtensions;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

namespace GeoMonsters.Core
{
    /// <summary>The four states the status chip at the top can show.</summary>
    public enum StatusLevel { Problem, Waiting, Gps, Vps }

    /// <summary>
    /// Turns everything we know about the location into one short, coloured status
    /// ("GPS ±12 m", "VPS ±1.2 m") and, on request, a plain-English list of what is wrong.
    /// </summary>
    public readonly struct LocationStatus
    {
        public readonly StatusLevel Level;
        public readonly string Text;

        public LocationStatus(StatusLevel level, string text)
        {
            Level = level;
            Text = text;
        }

        public static LocationStatus Read(GeoCore core)
        {
            GeoLocationService geo = core.Geo;
            if (geo.PermissionStatus.StartsWith("DENIED")) return new LocationStatus(StatusLevel.Problem, "No location permission");
            if (geo.IsGeospatial) return new LocationStatus(StatusLevel.Vps, $"VPS ±{geo.Current.HorizontalAccuracy:F1} m");
            if (geo.Current == null) return new LocationStatus(StatusLevel.Waiting, "Waiting for GPS...");
            string source = Application.isEditor ? "Fake GPS" : "GPS";
            return new LocationStatus(StatusLevel.Gps, $"{source} ±{geo.Current.HorizontalAccuracy:F0} m");
        }

        /// <summary>The "Why?" sheet: every check in order, with a hint for the first one that fails.</summary>
        public static string Explain(GeoCore core)
        {
            GeoLocationService geo = core.Geo;
            GeospatialGeoProvider vps = geo.Geospatial;
            var sb = new StringBuilder();
            Line(sb, "Location permission", geo.PermissionStatus, !geo.PermissionStatus.StartsWith("DENIED"));
            Line(sb, "GPS", geo.Gps.HasFix ? $"±{geo.Gps.HorizontalAccuracy:F0} m" : "no fix yet", geo.Gps.HasFix || Application.isEditor);
            Line(sb, "AR camera tracking", ARSession.state.ToString(), ARSession.state >= ARSessionState.SessionTracking);
            Line(sb, "ARCore Earth (API key)", vps.EarthState.ToString(), vps.EarthState == EarthState.Enabled);
            Line(sb, "VPS coverage here", geo.VpsStatus, geo.VpsStatus.Contains("Available"));
            Line(sb, "Geospatial tracking", vps.HasFix ? $"±{vps.HorizontalAccuracy:F1} m, heading ±{vps.YawAccuracy:F0}°" : "not yet", vps.HasFix);
            sb.AppendLine();
            sb.Append("<b>What to do:</b> ").Append(Hint(core));
            return sb.ToString();
        }

        private static string Hint(GeoCore core)
        {
            GeoLocationService geo = core.Geo;
            if (Application.isEditor)
                return "You are in the Unity editor: AR runs only on the phone. Move the fake location with WASD, turn with Q/E.";
            if (geo.PermissionStatus.StartsWith("DENIED"))
                return "Allow location for this app in the Android settings, then restart it.";
            EarthState earth = geo.Geospatial.EarthState;
            if (earth == EarthState.ErrorNotAuthorized)
                return "The build has no valid ARCore API key. Set GEOMONSTERS_ARCORE_API_KEY and build again (see the setup guide).";
            if (!geo.Gps.HasFix)
                return "Go outside or near a window. GPS does not work well indoors or underground.";
            if (geo.VpsStatus.Contains("Unavailable"))
                return "Google has no VPS data here. Try a street with Street View coverage.";
            if (!geo.Geospatial.HasFix)
                return "Point the camera at building fronts across the street and move it slowly for a few seconds.";
            return "All good.";
        }

        private static void Line(StringBuilder sb, string name, string value, bool ok)
        {
            sb.Append(ok ? "<color=#5BD17A>●</color> " : "<color=#F2B035>●</color> ")
              .Append(name).Append(": ").AppendLine(value);
        }
    }
}
