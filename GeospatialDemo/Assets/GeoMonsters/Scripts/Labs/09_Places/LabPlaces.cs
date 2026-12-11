using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using GeoMonsters.Core;
using GeoMonsters.Game;
using GeoMonsters.Geo;
using GeoMonsters.UI;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace GeoMonsters.Labs
{
    /// <summary>
    /// LAB 9: PLACES
    /// Geospatial knows where you are, but not what is around you. Cafés, castles and churches
    /// come from map data. Here they come from OpenStreetMap, as a plain text file shipped with the app:
    /// one place per line, "latitude  longitude  name  type". Each place gets a GeoPin (lab 4), so with VPS
    /// it sits exactly on its spot, and a marker on the map (lab 3).
    ///
    /// Where the file comes from (no account, no API key):
    /// 1) Open https://overpass-turbo.eu and paste the query from Query() below, with your own
    ///    latitude/longitude instead of {lat},{lng} and a radius in metres instead of {radius}.
    /// 2) Run, then Export > "raw data directly from Overpass API". Save it as a .txt file.
    /// 3) Drag the file onto Places File of the LabPlaces object in this scene.
    ///
    /// LOAD NEAR ME sends the same query to the Overpass API live, for wherever you are right now.
    /// It is a free, shared server: we allow one request every 30 seconds, and it can still be busy.
    ///
    /// Try this:
    /// 1) Add your own line to the file: copy coordinates from Google Maps, write "48.3683, 14.5140, Lecture room".
    /// 2) Only show places to eat: add .Where(p => p.Type == "restaurant") in ShowNearest.
    /// 3) Turn every café into a monster: PinLook.Blobbit in MakePin, and catch it like in lab 5.
    ///
    /// Rules: OpenStreetMap data is free (ODbL). Show "© OpenStreetMap contributors" in your app.
    /// </summary>
    public class LabPlaces : Lab
    {
        public override string Title => "Places";
        public override string Goal => "Real cafés, castles and churches from OpenStreetMap, pinned in AR";

        [Tooltip("OpenStreetMap export: one place per line, tab- or comma-separated: latitude, longitude, name, type.")]
        [SerializeField] private TextAsset placesFile;

        [Tooltip("How many of the nearest places get a pin. Keep it small: every pin is an AR anchor.")]
        [SerializeField, Range(1, 30)] private int maxPins = 10;

        [Tooltip("Places further away than this (metres) are skipped. Further than ~500 m you won't see a pin anyway.")]
        [SerializeField] private float radius = 500f;

        [Tooltip("How big a place's ball is, in metres.")]
        [SerializeField] private float ballSize = 1.5f;

        private const string OverpassUrl = "https://overpass-api.de/api/interpreter";
        private const float ArriveMeters = 20f;    // "You are at ..." closer than this
        private const int CardLines = 5;           // how many places the card lists
        private const float SecondsBetweenLoads = 30f;

        /// <summary>One line of the file.</summary>
        private class Place
        {
            public GeoCoordinate Position;
            public string Name, Type;
        }

        /// <summary>A place we show: its pin in AR and its marker on the map.</summary>
        private class Shown
        {
            public Place Place;
            public GeoPin Pin;
            public RectTransform Marker;
            public double Meters; // distance to you, updated every frame
        }

        private List<Place> places = new List<Place>();
        private readonly List<Shown> shown = new List<Shown>();
        private GeoCoordinate? pickedAt; // where we last picked the nearest places
        private string source = "the file";
        private Text viewButton;
        private bool mapView, loading;
        private float nextLoadAllowed;

        // ---------------- the lab ----------------

        protected override void OnLabStart()
        {
            if (placesFile != null) places = Parse(placesFile.text);
            Hud.SetSteps(
                "Load the places (from the file, or LOAD NEAR ME)",
                "Pin the nearest ones around you",
                "Get VPS: the pins lock onto the real places",
                $"Walk up to a place (closer than {ArriveMeters:F0} m)");
            Text[] buttons = Hud.SetActions(
                new ActionSpec("MAP", ToggleView, Theme.Gray),
                new ActionSpec("LOAD NEAR ME", () => StartCoroutine(LoadNearMe()), Theme.Accent));
            viewButton = buttons[0];
        }

        protected override void OnLabUpdate()
        {
            IGeoProvider location = Geo.Current;
            if (location == null)
            {
                Hud.SetCard("Waiting for a location... Tap the status chip at the top to see why.");
                return;
            }

            // Pick the nearest places once, and again after you have walked half the radius
            if (pickedAt == null || GeoMath.DistanceMeters(pickedAt.Value, location.Position) > radius / 2)
                ShowNearest(location.Position);

            UpdateDistancesAndMarkers(location);
            Shown nearest = shown.Count > 0 ? shown[0] : null;
            bool atPlace = nearest != null && nearest.Meters < ArriveMeters;

            Hud.CompleteStep(0, places.Count > 0);
            Hud.CompleteStep(1, shown.Count > 0);
            Hud.CompleteStep(2, shown.Any(s => s.Pin.IsAnchored));
            Hud.CompleteStep(3, atPlace);
            Hud.SetCard(BuildCard(location, atPlace));
        }

        protected override void OnLabEnd()
        {
            Clear();
            Hud.ShowMap(false);
        }

        // ---------------- places → pins ----------------

        /// <summary>Pins the nearest places within the radius. Keeps the pins that are still among them.</summary>
        private void ShowNearest(GeoCoordinate here)
        {
            pickedAt = here;
            List<Place> nearest = places
                .Where(p => GeoMath.DistanceMeters(here, p.Position) <= radius)
                .OrderBy(p => GeoMath.DistanceMeters(here, p.Position))
                .Take(maxPins)
                .ToList();

            // Remove pins that are no longer near, add pins for new places. A pin that stays keeps its anchor.
            foreach (Shown s in shown.Where(s => !nearest.Contains(s.Place)).ToList()) Remove(s);
            foreach (Place place in nearest.Where(p => shown.All(s => s.Place != p))) shown.Add(MakePin(place));
        }

        /// <summary>One place → a coloured ball with a GeoPin (lab 4), plus a dot on the map (lab 3).</summary>
        private Shown MakePin(Place place)
        {
            Color color = ColorFor(place.Type);
            GameObject ball = CreatePrimitive(PrimitiveType.Sphere, color, Vector3.one);
            ball.name = place.Name; // the GeoPin label shows this name
            GeoPin pin = ball.AddComponent<GeoPin>();
            pin.Setup(place.Position, PinLook.ThisObject, ballSize, AnchorMode.Terrain);
            RectTransform marker = Hud.CreateMapMarker(place.Name, color);
            marker.sizeDelta = new Vector2(36, 36);
            return new Shown { Place = place, Pin = pin, Marker = marker };
        }

        /// <summary>Food and drink amber, history and culture violet, public places blue, everything else (hotels...) green.</summary>
        private static Color ColorFor(string type) => type switch
        {
            "cafe" or "restaurant" or "bar" or "pub" or "fast_food" or "ice_cream" => Theme.Amber,
            "castle" or "ruins" or "memorial" or "place_of_worship" or "artwork" or "museum" or "attraction" or "theatre"
                => new Color(0.64f, 0.58f, 1f),
            "fountain" or "library" or "townhall" => Theme.Accent,
            _ => Theme.Green,
        };

        private void UpdateDistancesAndMarkers(IGeoProvider location)
        {
            foreach (Shown s in shown)
            {
                s.Meters = GeoMath.DistanceMeters(location.Position, s.Place.Position);
                s.Marker.anchoredPosition = Hud.Map.ToMapPosition(s.Place.Position);
            }
            shown.Sort((a, b) => a.Meters.CompareTo(b.Meters));
            if (mapView)
            {
                Hud.Map.SetCenter(location.Position);
                Hud.PlayerMarker.localRotation = Quaternion.Euler(0, 0, -location.HeadingDegrees);
            }
        }

        // ---------------- the card ----------------

        private string BuildCard(IGeoProvider location, bool atPlace)
        {
            var sb = new StringBuilder();
            if (places.Count == 0)
                sb.AppendLine("<color=#F2B035>No places loaded yet. Press LOAD NEAR ME.</color>");
            else if (shown.Count == 0)
                sb.AppendLine($"<color=#F2B035>None of the {places.Count} places from {source} is within {radius:F0} m. " +
                              $"The nearest is {NearestKm(location.Position):F1} km away. Press LOAD NEAR ME.</color>");
            else
            {
                if (atPlace) sb.AppendLine($"<color=#5CD17A><b>You are at {shown[0].Place.Name}!</b></color>");
                // "exact" once VPS has anchored the pin, "rough" while it is placed by GPS + compass.
                // On the map only the nearest one, so the card doesn't cover the map.
                int lines = mapView ? 1 : CardLines;
                foreach (Shown s in shown.Take(lines))
                    sb.AppendLine($"<b>{s.Place.Name}</b>  {s.Meters:F0} m  <color=#B8BFD1>{(s.Pin.IsAnchored ? "exact" : "rough")}</color>");
                if (!mapView && shown.Count > lines)
                    sb.AppendLine($"<color=#B8BFD1>+ {shown.Count - lines} more: press MAP</color>");
            }
            if (!Geo.IsGeospatial)
                sb.AppendLine("<size=28><color=#F2B035>GPS only: pins are roughly placed. Go outside for VPS.</color></size>");
            if (!mapView) sb.Append("<size=24>© OpenStreetMap contributors</size>"); // the map shows its own credit
            return sb.ToString().TrimEnd();
        }

        private double NearestKm(GeoCoordinate here) =>
            places.Count == 0 ? 0 : places.Min(p => GeoMath.DistanceMeters(here, p.Position)) / 1000;

        // ---------------- loading ----------------

        /// <summary>
        /// The Overpass query: named places to eat and drink, public buildings, sights and historic things.
        /// "out:csv" answers with the same tab-separated lines as the file; "out center" turns buildings into one point.
        /// </summary>
        private static string Query(GeoCoordinate here, float radiusMeters)
        {
            var inv = CultureInfo.InvariantCulture;
            string around = $"around:{radiusMeters.ToString("F0", inv)},{here.Latitude.ToString("F5", inv)},{here.Longitude.ToString("F5", inv)}";
            return "[out:csv(::lat,::lon,name,amenity,tourism,historic;true;\"\\t\")][timeout:20];(" +
                   $"nwr({around})[name][amenity~\"^(cafe|restaurant|bar|pub|fast_food|ice_cream|fountain|library|theatre|place_of_worship|townhall)$\"];" +
                   $"nwr({around})[name][tourism~\"^(museum|artwork|attraction|viewpoint)$\"];" +
                   $"nwr({around})[name][historic];" +
                   ");out center;";
        }

        /// <summary>Asks the Overpass API for the places around you.</summary>
        private IEnumerator LoadNearMe()
        {
            if (Geo.Current == null) { Hud.ShowMessage("Waiting for a location first."); yield break; }
            if (loading) { Hud.ShowMessage("Still loading..."); yield break; }
            if (Time.time < nextLoadAllowed)
            {
                Hud.ShowMessage($"Please wait {nextLoadAllowed - Time.time:F0} s: OpenStreetMap's server is shared by everyone.");
                yield break;
            }
            loading = true;
            nextLoadAllowed = Time.time + SecondsBetweenLoads;
            GeoCoordinate here = Geo.Current.Position;
            Hud.ShowMessage("Asking OpenStreetMap for places near you...", 10f);

            using UnityWebRequest request = UnityWebRequest.Post(OverpassUrl, new Dictionary<string, string> { { "data", Query(here, radius) } });
            request.SetRequestHeader("User-Agent", "GeoLabs-UnityCourseDemo/1.0"); // Overpass asks apps to name themselves
            request.timeout = 30;
            yield return request.SendWebRequest(); // if you leave the lab meanwhile, Unity stops this coroutine
            loading = false;

            string text = request.result == UnityWebRequest.Result.Success ? request.downloadHandler.text : "";
            if (!text.StartsWith("@lat")) // a busy server answers with an error page instead of places
            {
                Hud.ShowMessage("OpenStreetMap didn't answer. Check your internet, or try again in a minute:\n" +
                                "its free server is often busy. The places from the file still work.", 5f);
                yield break;
            }
            List<Place> loaded = Parse(text);
            if (loaded.Count == 0)
            {
                Hud.ShowMessage($"No named places within {radius:F0} m of you.", 4f);
                yield break;
            }
            places = loaded;
            source = "OpenStreetMap (live)";
            ShowNearest(here);
            Hud.ShowMessage($"{places.Count} places loaded, the nearest {shown.Count} are pinned.", 4f);
        }

        /// <summary>
        /// Reads lines like "48.3681  14.5127  Pub Loungerie  pub". Tabs (OpenStreetMap export) or commas
        /// (written by hand; then the name can't contain a comma). Skips the header, # comments and broken lines.
        /// </summary>
        private static List<Place> Parse(string text)
        {
            var result = new List<Place>();
            var inv = CultureInfo.InvariantCulture;
            int skipped = 0;
            foreach (string raw in text.Split('\n'))
            {
                string line = raw.Trim('\r', ' ');
                if (line.Length == 0 || line.StartsWith("#") || line.StartsWith("@")) continue;
                string[] parts = line.Contains('\t') ? line.Split('\t') : line.Split(',');
                if (parts.Length < 3 ||
                    !double.TryParse(parts[0].Trim(), NumberStyles.Float, inv, out double lat) ||
                    !double.TryParse(parts[1].Trim(), NumberStyles.Float, inv, out double lng))
                {
                    skipped++;
                    continue;
                }
                // The type is the first column after the name that isn't empty (amenity, tourism or historic)
                string type = parts.Skip(3).Select(s => s.Trim()).FirstOrDefault(s => s.Length > 0) ?? "";
                result.Add(new Place { Position = new GeoCoordinate(lat, lng), Name = parts[2].Trim(), Type = type });
            }
            if (skipped > 0) Debug.LogWarning($"[Places] Skipped {skipped} line(s) that aren't \"latitude, longitude, name\".");
            return result;
        }

        // ---------------- helpers ----------------

        private void ToggleView()
        {
            mapView = !mapView;
            Hud.ShowMap(mapView);
            viewButton.text = mapView ? "AR VIEW" : "MAP";
        }

        private void Remove(Shown s)
        {
            if (s.Pin != null) Destroy(s.Pin.gameObject); // GeoPin also removes its AR anchor
            if (s.Marker != null) Destroy(s.Marker.gameObject);
            shown.Remove(s);
        }

        private void Clear()
        {
            foreach (Shown s in shown.ToList()) Remove(s);
        }
    }
}
