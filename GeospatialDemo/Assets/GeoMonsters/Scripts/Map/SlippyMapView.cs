using System.Collections;
using System.Collections.Generic;
using GeoMonsters.Geo;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace GeoMonsters.Map
{
    /// <summary>
    /// A tiny north-up "slippy map" made of 256 px raster tiles (OpenStreetMap by default).
    /// No SDK needed: it is just Web Mercator math plus UnityWebRequestTexture.
    /// </summary>
    public class SlippyMapView : MonoBehaviour
    {
        [Tooltip("{z}/{x}/{y} are replaced. Respect the tile server's usage policy and show attribution.")]
        [SerializeField] private string tileUrlTemplate = "https://tile.openstreetmap.org/{z}/{x}/{y}.png";
        [SerializeField] private string userAgent = "GeoMonsters-UnityCourseDemo/1.0";
        [SerializeField, Range(15, 19)] private int zoom = 18;
        [SerializeField] private int tilesAcross = 5;
        [SerializeField] private int tilesDown = 9;
        private RectTransform tileContainer;
        private RectTransform markerContainer;

        private readonly Dictionary<string, Texture2D> cache = new Dictionary<string, Texture2D>();
        private readonly HashSet<string> loading = new HashSet<string>();
        private readonly List<RawImage> tileImages = new List<RawImage>();
        private Vector2d centerPixel;

        public int Zoom => zoom;

        /// <summary>Creates the tile images. Called by the UI builder.</summary>
        public void Initialize(RectTransform tiles, RectTransform markers)
        {
            tileContainer = tiles;
            markerContainer = markers;
            for (int i = 0; i < tilesAcross * tilesDown; i++)
            {
                var go = new GameObject("Tile", typeof(RectTransform), typeof(RawImage));
                go.transform.SetParent(tileContainer, false);
                var image = go.GetComponent<RawImage>();
                image.rectTransform.sizeDelta = new Vector2(256, 256);
                image.color = new Color(0.85f, 0.85f, 0.85f);
                image.raycastTarget = false;
                tileImages.Add(image);
            }
        }

        /// <summary>Changes the zoom level by +1 or -1.</summary>
        public void ChangeZoom(int delta)
        {
            zoom = Mathf.Clamp(zoom + delta, 15, 19);
        }

        /// <summary>Re-centers the map on a coordinate and lays out the tiles around it.</summary>
        public void SetCenter(GeoCoordinate center)
        {
            centerPixel = GeoMath.LatLngToWorldPixel(center, zoom);
            int centerTileX = (int)(centerPixel.x / 256.0);
            int centerTileY = (int)(centerPixel.y / 256.0);
            int index = 0;
            for (int dy = -tilesDown / 2; dy <= tilesDown / 2; dy++)
            {
                for (int dx = -tilesAcross / 2; dx <= tilesAcross / 2; dx++)
                {
                    int tileX = centerTileX + dx;
                    int tileY = centerTileY + dy;
                    RawImage image = tileImages[index++];
                    // Tile top-left corner relative to the center, in UI units (y flipped: UI y goes up).
                    double left = tileX * 256.0 - centerPixel.x;
                    double top = tileY * 256.0 - centerPixel.y;
                    image.rectTransform.anchoredPosition = new Vector2((float)(left + 128), (float)-(top + 128));
                    image.texture = GetTile(zoom, tileX, tileY);
                    image.color = image.texture != null ? Color.white : new Color(0.85f, 0.85f, 0.85f);
                }
            }
        }

        /// <summary>Converts a coordinate into a local UI position relative to the map center.</summary>
        public Vector2 ToMapPosition(GeoCoordinate coordinate)
        {
            Vector2d p = GeoMath.LatLngToWorldPixel(coordinate, zoom);
            return new Vector2((float)(p.x - centerPixel.x), (float)-(p.y - centerPixel.y));
        }

        /// <summary>The opposite of ToMapPosition: a local UI position (relative to the map center) back to lat/lng.</summary>
        public GeoCoordinate FromMapPosition(Vector2 local)
        {
            var pixel = new Vector2d(centerPixel.x + local.x, centerPixel.y - local.y);
            return GeoMath.WorldPixelToLatLng(pixel, zoom);
        }

        /// <summary>The URL of one tile, e.g. https://tile.openstreetmap.org/18/142837/90978.png</summary>
        public string TileUrl(int z, int x, int y)
        {
            return tileUrlTemplate.Replace("{z}", z.ToString()).Replace("{x}", x.ToString()).Replace("{y}", y.ToString());
        }

        public RectTransform MarkerContainer => markerContainer;

        private Texture2D GetTile(int z, int x, int y)
        {
            string key = $"{z}/{x}/{y}";
            if (cache.TryGetValue(key, out Texture2D texture))
            {
                return texture;
            }
            if (!loading.Contains(key) && loading.Count < 6)
            {
                StartCoroutine(Download(key, z, x, y));
            }
            return null;
        }

        private IEnumerator Download(string key, int z, int x, int y)
        {
            loading.Add(key);
            string url = TileUrl(z, x, y);
            using (UnityWebRequest request = UnityWebRequestTexture.GetTexture(url))
            {
                request.SetRequestHeader("User-Agent", userAgent);
                yield return request.SendWebRequest();
                if (request.result == UnityWebRequest.Result.Success)
                {
                    Texture2D texture = DownloadHandlerTexture.GetContent(request);
                    texture.wrapMode = TextureWrapMode.Clamp;
                    cache[key] = texture;
                }
                else
                {
                    Debug.LogWarning($"Map tile {key} failed: {request.error}");
                    yield return new WaitForSeconds(3f); // back off before the next try
                }
            }
            loading.Remove(key);
        }
    }
}
