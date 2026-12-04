using System;
using System.Collections;
using System.Collections.Generic;
using GeoMonsters.UI;
using Google.XR.ARCoreExtensions;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace GeoMonsters.Showcase
{
    /// <summary>
    /// Tap anywhere to drop a pin that is stored as latitude/longitude/altitude.
    /// 1) Raycast: Streetscape Geometry first (ARRaycastManager.RaycastStreetscapeGeometry), then AR planes.
    /// 2) AREarthManager.Convert(pose) turns the local hit into a GeospatialPose.
    /// 3) The pin becomes a WGS84, Terrain or Rooftop anchor.
    /// Pins are saved (PlayerPrefs). After an app restart RESTORE puts them back at the same real-world spot.
    /// </summary>
    public class PlaceMode : DemoMode
    {
        [Serializable]
        private class SavedPin
        {
            public double Latitude;
            public double Longitude;
            public double Altitude;
            public Quaternion EunRotation;
            public AnchorMode Type;
        }

        [Serializable]
        private class SavedPinList
        {
            public List<SavedPin> Pins = new List<SavedPin>();
        }

        private const string PrefsKey = "GeoMonsters.PlacedPins";
        private const int MaxPins = 12;

        private static readonly Color[] TypeColors =
        {
            new Color(0.3f, 0.9f, 0.3f), // Terrain
            new Color(1f, 0.6f, 0.2f),   // Rooftop
            new Color(0.3f, 0.6f, 1f)    // WGS84
        };

        private readonly List<GameObject> pins = new List<GameObject>();
        private List<XRRaycastHit> streetscapeHits = new List<XRRaycastHit>();
        private readonly List<ARRaycastHit> planeHits = new List<ARRaycastHit>();
        private AnchorMode type = AnchorMode.Wgs84;
        private Text typeButton;
        private Text restoreButton;
        private int restored;
        private int restoreRequested;
        private string lastResult = "Tap a building, the street or the floor.";

        public override string TabName => "PLACE";
        public override bool ShowPlanes => true;

        public override string Description =>
            "Geospatial anchors: tap to drop a pin at a real lat/lng. WGS84 = exact altitude, TERRAIN = on the ground, " +
            "ROOFTOP = on top of the building. Pins are saved: restart the app and press RESTORE to find them at the same spot.";

        public override void Enter()
        {
            Text[] labels = UI.SetActions(
                new ActionSpec(type.ToString().ToUpper(), CycleType),
                new ActionSpec($"RESTORE ({Load().Pins.Count})", Restore, ShowcaseUI.Green),
                new ActionSpec("CLEAR", Clear, ShowcaseUI.Gray));
            typeButton = labels[0];
            restoreButton = labels[1];
            Ctx.Streetscape.Visible = true;
            SetPinsVisible(true);
        }

        public override void Exit()
        {
            Ctx.Streetscape.Visible = false;
            SetPinsVisible(false);
        }

        public override void Tick()
        {
            string tracking = Ctx.GeospatialTracking
                ? $"Geospatial ±{Ctx.Geo.Geospatial.HorizontalAccuracy:F1} m"
                : "<color=#ffb347>No Geospatial fix: pins need it (see EARTH tab)</color>";
            UI.SetCard($"Anchor type: <b>{type}</b>   Pins: <b>{pins.Count}</b>   {tracking}\n{lastResult}");
        }

        public override void OnTap(Vector2 screenPosition)
        {
            if (!Ctx.GeospatialTracking)
            {
                UI.ShowMessage("Needs Geospatial tracking first.\nLook at buildings until EARTH shows a fix.");
                return;
            }

            Pose hitPose;
            string surface;
            if (Ctx.RaycastManager.RaycastStreetscapeGeometry(screenPosition, ref streetscapeHits) && streetscapeHits.Count > 0)
            {
                hitPose = streetscapeHits[0].pose;
                surface = $"streetscape {streetscapeHits[0].distance:F0} m";
            }
            else if (Ctx.RaycastManager.Raycast(screenPosition, planeHits, TrackableType.PlaneWithinPolygon))
            {
                hitPose = planeHits[0].pose;
                surface = $"plane {planeHits[0].distance:F1} m";
            }
            else
            {
                UI.ShowMessage("Nothing hit. Tap a building, the street or a detected floor.");
                return;
            }

            // Local Unity pose -> latitude, longitude, altitude, EUN rotation
            GeospatialPose geo = Ctx.EarthManager.Convert(hitPose);
            var pin = new SavedPin
            {
                Latitude = geo.Latitude,
                Longitude = geo.Longitude,
                Altitude = geo.Altitude,
                EunRotation = geo.EunRotation,
                Type = type
            };
            lastResult = $"Hit {surface} → {geo.Latitude:F6}, {geo.Longitude:F6}, alt {geo.Altitude:F1} m";
            StartCoroutine(CreateAnchor(pin, true));
        }

        public override string DebugInfo => $"Pins placed: {pins.Count}, saved: {Load().Pins.Count}";

        // ---------------- anchors ----------------

        private IEnumerator CreateAnchor(SavedPin pin, bool save)
        {
            Component anchor = null;
            string state;
            ARAnchorManager anchors = Ctx.AnchorManager;
            switch (pin.Type)
            {
                case AnchorMode.Terrain:
                {
                    var promise = anchors.ResolveAnchorOnTerrainAsync(pin.Latitude, pin.Longitude, 0, pin.EunRotation);
                    yield return promise;
                    state = promise.Result.TerrainAnchorState.ToString();
                    if (promise.Result.TerrainAnchorState == TerrainAnchorState.Success) anchor = promise.Result.Anchor;
                    break;
                }
                case AnchorMode.Rooftop:
                {
                    var promise = anchors.ResolveAnchorOnRooftopAsync(pin.Latitude, pin.Longitude, 0, pin.EunRotation);
                    yield return promise;
                    state = promise.Result.RooftopAnchorState.ToString();
                    if (promise.Result.RooftopAnchorState == RooftopAnchorState.Success) anchor = promise.Result.Anchor;
                    break;
                }
                default:
                    anchor = anchors.AddAnchor(pin.Latitude, pin.Longitude, pin.Altitude, pin.EunRotation);
                    state = anchor != null ? "Success" : "failed";
                    break;
            }

            if (anchor == null)
            {
                UI.ShowMessage($"{pin.Type} anchor: {state}");
                yield break;
            }

            GameObject visual = CreatePinVisual(TypeColors[(int)pin.Type], $"#{pins.Count + 1} {pin.Type}");
            visual.transform.SetParent(anchor.transform, false);
            pins.Add(anchor.gameObject);
            if (save)
            {
                Save(pin);
                UI.ShowMessage($"{pin.Type} anchor placed", 1.5f);
            }
            else
            {
                restored++;
                lastResult = $"Restored {restored} of {restoreRequested} saved anchors. Compare them with the real landmarks.";
            }
        }

        private GameObject CreatePinVisual(Color color, string label)
        {
            var root = new GameObject("Pin");
            GameObject pole = CreatePrimitive(PrimitiveType.Cylinder, Color.white, new Vector3(0.04f, 0.4f, 0.04f));
            pole.transform.SetParent(root.transform, false);
            pole.transform.localPosition = new Vector3(0, 0.4f, 0);
            GameObject head = CreatePrimitive(PrimitiveType.Sphere, color, Vector3.one * 0.25f);
            head.transform.SetParent(root.transform, false);
            head.transform.localPosition = new Vector3(0, 0.9f, 0);
            CreateLabel(root.transform, label, 1.1f, color);
            return root;
        }

        private void SetPinsVisible(bool visible)
        {
            foreach (GameObject pin in pins) if (pin != null) pin.SetActive(visible);
        }

        // ---------------- buttons ----------------

        private void CycleType()
        {
            type = (AnchorMode)(((int)type + 1) % 3);
            typeButton.text = type.ToString().ToUpper();
        }

        private void Restore()
        {
            if (!Ctx.GeospatialTracking)
            {
                UI.ShowMessage("Needs Geospatial tracking first.");
                return;
            }
            ClearVisuals();
            SavedPinList list = Load();
            restored = 0;
            restoreRequested = list.Pins.Count;
            foreach (SavedPin pin in list.Pins) StartCoroutine(CreateAnchor(pin, false));
            lastResult = $"Resolving {restoreRequested} saved anchors...";
        }

        private void Clear()
        {
            ClearVisuals();
            PlayerPrefs.DeleteKey(PrefsKey);
            restoreButton.text = "RESTORE (0)";
            lastResult = "Cleared. Tap to place new pins.";
        }

        private void ClearVisuals()
        {
            foreach (GameObject pin in pins) if (pin != null) Destroy(pin);
            pins.Clear();
        }

        // ---------------- persistence ----------------

        private static SavedPinList Load()
        {
            string json = PlayerPrefs.GetString(PrefsKey, "");
            return string.IsNullOrEmpty(json) ? new SavedPinList() : JsonUtility.FromJson<SavedPinList>(json);
        }

        private void Save(SavedPin pin)
        {
            SavedPinList list = Load();
            list.Pins.Add(pin);
            if (list.Pins.Count > MaxPins) list.Pins.RemoveAt(0);
            PlayerPrefs.SetString(PrefsKey, JsonUtility.ToJson(list));
            PlayerPrefs.Save();
            restoreButton.text = $"RESTORE ({list.Pins.Count})";
        }
    }
}
