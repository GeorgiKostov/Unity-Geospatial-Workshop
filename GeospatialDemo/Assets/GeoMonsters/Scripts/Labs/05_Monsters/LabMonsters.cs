using System.Collections;
using System.Collections.Generic;
using GeoMonsters.Core;
using GeoMonsters.Game;
using GeoMonsters.Geo;
using GeoMonsters.UI;
using UnityEngine;
using UnityEngine.UI;

namespace GeoMonsters.Labs
{
    /// <summary>
    /// LAB 5: MONSTERS (the game)
    /// Monsters spawn at random coordinates around you. Find them on the map, switch to AR, tap to catch.
    ///
    /// The trick: every monster is just a GeoPin (lab 4) created from code. GeoPin does all the
    /// placing: a Geospatial anchor with VPS, or GPS + compass without it. This script is only the game.
    ///
    /// Try this:
    /// 1) Add your campus spots to Fixed Spawns (paste from Google Maps, one per line).
    /// 2) Fair catching: only allow a catch when you are within catchDistance metres.
    /// 3) Give each species its own points, and show a score.
    /// </summary>
    public class LabMonsters : Lab
    {
        public override string Title => "Monsters";
        public override string Goal => "A tiny location game: spawn, find on the map, catch in AR";

        [Header("Spawning")]
        [SerializeField] private int spawnCount = 6;
        [SerializeField] private float spawnMinDistance = 15f;
        [SerializeField] private float spawnMaxDistance = 60f;

        [Tooltip("Extra monsters at fixed places, one \"latitude, longitude\" per line (copy from Google Maps).")]
        [SerializeField, TextArea(2, 6)] private string fixedSpawns = "";

        [Header("Catching")]
        [Tooltip("You can only catch monsters closer than this (metres). 0 = no limit.")]
        [SerializeField] private float catchDistance = 0f;

        private readonly List<GeoPin> monsters = new List<GeoPin>();
        private readonly Dictionary<GeoPin, RectTransform> mapMarkers = new Dictionary<GeoPin, RectTransform>();
        private AnchorMode anchorMode = AnchorMode.Terrain;
        private bool mapView = true;
        private bool spawned;
        private int caught;
        private Text viewButton, anchorButton;

        protected override void OnLabStart()
        {
            Hud.SetSteps(
                "Monsters spawn around you",
                "Find them on the map",
                "Switch to AR VIEW and look around",
                "Tap a monster to catch it");
            Text[] buttons = Hud.SetActions(
                new ActionSpec("AR VIEW", ToggleView, Theme.Red),
                new ActionSpec("RESPAWN", Respawn, Theme.Gray),
                new ActionSpec("TERRAIN", CycleAnchorMode));
            viewButton = buttons[0];
            anchorButton = buttons[2];
            Hud.ShowMap(true);
        }

        protected override void OnLabUpdate()
        {
            IGeoProvider location = Geo.Current;
            if (location == null)
            {
                Hud.SetCard("Waiting for a location...");
                return;
            }
            if (!spawned) SpawnAround(location.Position);

            // Map: centre on you, move every marker to its monster
            Hud.Map.SetCenter(location.Position);
            Hud.PlayerMarker.localRotation = Quaternion.Euler(0, 0, -location.HeadingDegrees);
            foreach (KeyValuePair<GeoPin, RectTransform> pair in mapMarkers)
                pair.Value.anchoredPosition = Hud.Map.ToMapPosition(pair.Key.Target.Value);

            // Card: score and the nearest monster
            GeoPin nearest = Nearest(location.Position, out double distance);
            string next = nearest == null
                ? "All caught. Press RESPAWN."
                : $"Nearest: <b>{nearest.name}</b> {distance:F0} m  <color=#B8BFD1>{nearest.Status}</color>";
            Hud.SetCard($"Caught <b>{caught}</b>   Left <b>{monsters.Count}</b>   Anchor <b>{anchorMode}</b>\n{next}");
        }

        // ---------------- Spawning ----------------

        private void SpawnAround(GeoCoordinate center)
        {
            foreach (GeoPin monster in new List<GeoPin>(monsters)) Remove(monster);
            for (int i = 0; i < spawnCount; i++)
            {
                float bearing = Random.Range(0f, 360f);
                float distance = Random.Range(spawnMinDistance, spawnMaxDistance);
                Spawn(GeoMath.Offset(center, bearing, distance));
            }
            foreach (string line in fixedSpawns.Split('\n'))
            {
                if (GeoMath.TryParseCoordinates(line, out GeoCoordinate spot)) Spawn(spot);
            }
            spawned = true;
            Hud.CompleteStep(0);
        }

        /// <summary>One monster = an empty GameObject + a GeoPin that looks like a random monster.</summary>
        private void Spawn(GeoCoordinate position)
        {
            var look = (PinLook)Random.Range(1, 6); // 1..5 are the monsters, 0 is "this object"
            var go = new GameObject(look.ToString());
            var pin = go.AddComponent<GeoPin>();
            pin.Setup(position, look, 1f, anchorMode);
            monsters.Add(pin);
            mapMarkers[pin] = Hud.CreateMapMarker(look.ToString(), MonsterSpecies.All[(int)look - 1].Color);
        }

        private void Remove(GeoPin monster)
        {
            monsters.Remove(monster);
            if (mapMarkers.TryGetValue(monster, out RectTransform marker)) Destroy(marker.gameObject);
            mapMarkers.Remove(monster);
            Destroy(monster.gameObject);
        }

        private void Respawn()
        {
            spawned = false;
            Hud.ShowMessage("New monsters appeared around you");
        }

        // ---------------- Catching ----------------

        protected override void OnTap(Vector2 screenPosition)
        {
            if (mapView) return;
            // Shoot a ray from the camera through the tapped pixel and see what it hits
            Ray ray = Core.ArCamera.ScreenPointToRay(screenPosition);
            if (!Physics.Raycast(ray, out RaycastHit hit, 300f)) return;
            GeoPin monster = hit.collider.GetComponentInParent<GeoPin>();
            if (monster == null || !monsters.Contains(monster)) return;

            double distance = GeoMath.DistanceMeters(Geo.Current.Position, monster.Target.Value);
            if (catchDistance > 0 && distance > catchDistance)
            {
                Hud.ShowMessage($"Too far away ({distance:F0} m). Get within {catchDistance:F0} m.");
                return;
            }
            StartCoroutine(Catch(monster));
        }

        /// <summary>Throws a ball in an arc, then the monster shrinks away.</summary>
        private IEnumerator Catch(GeoPin monster)
        {
            monsters.Remove(monster); // so it can't be caught twice
            GameObject ball = CreatePrimitive(PrimitiveType.Sphere, Color.red, Vector3.one * 0.15f);
            Transform cam = Core.ArCamera.transform;
            Vector3 from = cam.position + cam.forward * 0.3f + Vector3.down * 0.2f;
            Vector3 to = monster.transform.position + Vector3.up * 0.5f;
            for (float t = 0; t < 1f; t += Time.deltaTime / 0.6f)
            {
                ball.transform.position = Vector3.Lerp(from, to, t) + Vector3.up * Mathf.Sin(t * Mathf.PI) * 0.6f;
                yield return null;
            }
            Destroy(ball);
            Vector3 startScale = monster.transform.localScale;
            for (float t = 0; t < 1f; t += Time.deltaTime / 0.4f)
            {
                monster.transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
                yield return null;
            }
            Remove(monster);
            caught++;
            Hud.CompleteStep(3);
            Hud.ShowMessage($"Gotcha! {monster.name} caught.");
        }

        // ---------------- Buttons ----------------

        private void ToggleView()
        {
            mapView = !mapView;
            Hud.ShowMap(mapView);
            viewButton.text = mapView ? "AR VIEW" : "MAP";
            if (mapView) return;
            Hud.CompleteStep(1);
            Hud.CompleteStep(2);
            Hud.ShowMessage(Geo.IsGeospatial
                ? "Look around: the monsters stand at their real coordinates."
                : "No VPS yet: positions are rough (GPS + compass).\nGo outside and point at buildings.", 4f);
        }

        /// <summary>Terrain → Rooftop → WGS84. Every monster is placed again with the new type.</summary>
        private void CycleAnchorMode()
        {
            anchorMode = (AnchorMode)(((int)anchorMode + 1) % 3);
            anchorButton.text = anchorMode.ToString().ToUpper();
            foreach (GeoPin monster in monsters) monster.AnchorType = anchorMode;
        }

        private GeoPin Nearest(GeoCoordinate here, out double bestDistance)
        {
            GeoPin best = null;
            bestDistance = double.MaxValue;
            foreach (GeoPin monster in monsters)
            {
                double d = GeoMath.DistanceMeters(here, monster.Target.Value);
                if (d < bestDistance) { bestDistance = d; best = monster; }
            }
            return best;
        }

        protected override void OnLabEnd()
        {
            Hud.ShowMap(false);
        }
    }
}
