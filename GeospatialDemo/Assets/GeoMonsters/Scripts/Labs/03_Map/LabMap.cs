using System.Text;
using GeoMonsters.Core;
using GeoMonsters.Geo;
using GeoMonsters.UI;
using UnityEngine;

namespace GeoMonsters.Labs
{
    /// <summary>
    /// LAB 3: MAP TILES
    /// A 2D map built from square 256 px images ("tiles") from OpenStreetMap. No map SDK:
    /// the world is a Web Mercator square, split into 2^zoom × 2^zoom tiles, each one at the URL
    /// tile.openstreetmap.org/{zoom}/{x}/{y}.png. See SlippyMapView.cs and GeoMath.LatLngToWorldPixel.
    ///
    /// Try this:
    /// 1) Tap the map to drop a marker, then copy its coordinates into a GeoPin (lab 4).
    /// 2) Open the tile URL from the card in a browser: that is the whole trick.
    /// 3) Swap the tile server in SlippyMapView (tileUrlTemplate) for a styled one. Keep the attribution.
    ///
    /// Rules: OpenStreetMap tiles are free for light use only. Show "© OpenStreetMap contributors"
    /// and read https://operations.osmfoundation.org/policies/tiles/ before you ship an app.
    /// </summary>
    public class LabMap : Lab
    {
        public override string Title => "Map tiles";
        public override string Goal => "A 2D map from 256 px tiles: zoom, x, y and a little maths";

        private RectTransform dropMarker;
        private GeoCoordinate? dropped;
        private int startZoom;

        protected override void OnLabStart()
        {
            Hud.ShowMap(true);
            startZoom = Hud.Map.Zoom;
            Hud.SetSteps(
                "The map shows where you are",
                "Zoom in or out (+ / –)",
                "Tap the map to drop a marker");
            Hud.SetActions(
                new ActionSpec("COPY MARKER", CopyMarker, Theme.Gray),
                new ActionSpec("OPEN TILE", OpenCurrentTile, Theme.Gray));
        }

        protected override void OnLabUpdate()
        {
            IGeoProvider location = Geo.Current;
            if (location == null)
            {
                Hud.SetCard("Waiting for a location... (indoors this can take long)");
                return;
            }
            Hud.CompleteStep(0);
            Hud.CompleteStep(1, Hud.Map.Zoom != startZoom);

            // Keep the map centred on you, and turn the blue needle to your compass heading
            Hud.Map.SetCenter(location.Position);
            Hud.PlayerMarker.localRotation = Quaternion.Euler(0, 0, -location.HeadingDegrees);
            if (dropped != null) dropMarker.anchoredPosition = Hud.Map.ToMapPosition(dropped.Value);

            // The maths, shown live: which tile are you on?
            int zoom = Hud.Map.Zoom;
            Vector2d pixel = GeoMath.LatLngToWorldPixel(location.Position, zoom);
            int tileX = (int)(pixel.x / 256), tileY = (int)(pixel.y / 256);
            var sb = new StringBuilder();
            sb.AppendLine($"Zoom <b>{zoom}</b>: the world is {1 << zoom:N0} × {1 << zoom:N0} tiles");
            sb.AppendLine($"You are on tile x <b>{tileX}</b>, y <b>{tileY}</b>");
            sb.AppendLine($"1 pixel = {GeoMath.MetersPerPixel(location.Position.Latitude, zoom):F2} m here");
            if (dropped != null)
            {
                sb.AppendLine($"Marker <b>{dropped.Value}</b>, {GeoMath.DistanceMeters(location.Position, dropped.Value):F0} m away");
            }
            Hud.SetCard(sb.ToString().TrimEnd());
        }

        /// <summary>Screen tap → position on the map → latitude/longitude.</summary>
        protected override void OnTap(Vector2 screenPosition)
        {
            var mapRect = (RectTransform)Hud.Map.transform;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(mapRect, screenPosition, null, out Vector2 local)) return;
            dropped = Hud.Map.FromMapPosition(local);
            if (dropMarker == null) dropMarker = Hud.CreateMapMarker("Marker", Theme.Red);
            Hud.CompleteStep(2);
        }

        private void CopyMarker()
        {
            if (dropped == null) { Hud.ShowMessage("Tap the map first"); return; }
            // Same format as Google Maps ("48.200830, 16.369920"), with dots even on a German phone
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            GUIUtility.systemCopyBuffer = dropped.Value.Latitude.ToString("F6", inv) + ", " + dropped.Value.Longitude.ToString("F6", inv);
            Hud.ShowMessage("Copied " + GUIUtility.systemCopyBuffer + "\nPaste it into a GeoPin");
        }

        private void OpenCurrentTile()
        {
            if (Geo.Current == null) return;
            int zoom = Hud.Map.Zoom;
            Vector2d pixel = GeoMath.LatLngToWorldPixel(Geo.Current.Position, zoom);
            Application.OpenURL(Hud.Map.TileUrl(zoom, (int)(pixel.x / 256), (int)(pixel.y / 256)));
        }

        protected override void OnLabEnd()
        {
            Hud.ShowMap(false);
        }
    }
}
