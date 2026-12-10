using System.Linq;
using System.Text;
using GeoMonsters.Geo;
using Google.XR.ARCoreExtensions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.ARFoundation;

namespace GeoMonsters.Showcase
{
    /// <summary>
    /// Runs the showcase: builds the HUD, switches between the feature tabs (DemoMode components
    /// on the same GameObject, in component order) and routes taps to the active tab.
    /// </summary>
    public class ShowcaseApp : MonoBehaviour
    {
        [SerializeField] private ShowcaseContext context;

        private DemoMode[] modes;
        private int current = -1;

        private void Start()
        {
            // Work on a copy, so tabs can switch features on and off without changing the asset.
            context.Extensions.ARCoreExtensionsConfig = Instantiate(context.Extensions.ARCoreExtensionsConfig);

            modes = GetComponents<DemoMode>();
            foreach (DemoMode mode in modes) mode.Init(context);
            context.UI.Build(modes.Select(m => m.TabName).ToArray());
            context.UI.TabSelected += Select;
            context.PlaneManager.trackablesChanged.AddListener(OnPlanesChanged);
            Select(0);
        }

        /// <summary>Leaves the current tab and opens another one with a clean HUD.</summary>
        public void Select(int index)
        {
            if (index == current) return;
            if (current >= 0) modes[current].Exit();
            context.UI.ShowMap(false);
            context.UI.SetCard(null);
            context.UI.SetActions();
            context.UI.Overlay.gameObject.SetActive(false);
            current = index;
            context.UI.SelectTab(index, modes[index].Description);
            context.PlaneManager.SetTrackablesActive(modes[index].ShowPlanes);
            modes[index].Enter();
        }

        /// <summary>New planes follow the current tab's ShowPlanes setting.</summary>
        private void OnPlanesChanged(ARTrackablesChangedEventArgs<ARPlane> args)
        {
            bool show = current >= 0 && modes[current].ShowPlanes;
            foreach (ARPlane plane in args.added) plane.gameObject.SetActive(show);
        }

        private void Update()
        {
            if (current < 0) return;
            DemoMode mode = modes[current];
            mode.Tick();

            if (Input.GetMouseButtonDown(0) && !IsPointerOverUi())
            {
                mode.OnTap(Input.mousePosition);
            }

            UpdateStatus();
            if (context.UI.DebugVisible) UpdateDebug(mode);
        }

        private void UpdateStatus()
        {
            IGeoProvider location = context.Geo.Current;
            GeospatialGeoProvider g = context.Geo.Geospatial;
            string source = location == null
                ? "Waiting for location..."
                : $"{location.Name}  ±{location.HorizontalAccuracy:F1} m  {location.HeadingDegrees:F0}°";
            context.UI.StatusText.text = $"{source}   Earth: {Short(g.EarthState)}";
        }

        private static string Short(EarthState state)
        {
            return state == EarthState.Enabled ? "OK" : state.ToString().Replace("Error", "! ");
        }

        private void UpdateDebug(DemoMode mode)
        {
            GeospatialGeoProvider g = context.Geo.Geospatial;
            var sb = new StringBuilder();
            sb.AppendLine($"Location permission: {context.Geo.PermissionStatus}   AR session: {ARSession.state}");
            sb.AppendLine($"Earth: {g.EarthState} / {g.TrackingState}   VPS here: {context.Geo.VpsStatus}");
            if (g.HasFix)
                sb.AppendLine($"Geospatial ±{g.HorizontalAccuracy:F1} m, yaw ±{g.YawAccuracy:F1}°, alt {g.Altitude:F1} m");
            sb.AppendLine($"Streetscape: {context.Streetscape.BuildingCount} buildings, {context.Streetscape.TerrainCount} terrain");
            sb.AppendLine($"Planes: {(context.PlaneManager != null ? context.PlaneManager.trackables.count : 0)}   " +
                          $"Depth: {(context.OcclusionManager != null ? context.OcclusionManager.currentEnvironmentDepthMode.ToString() : "-")}");
            var config = context.Config;
            sb.AppendLine($"Config: Geo {config.GeospatialMode}, Streetscape {config.StreetscapeGeometryMode}, " +
                          $"Semantics {config.SemanticMode}, Cloud {config.CloudAnchorMode}");
            string extra = mode.DebugInfo;
            if (!string.IsNullOrEmpty(extra)) sb.Append(extra);
            context.UI.DebugText.text = sb.ToString().TrimEnd();
        }

        private static bool IsPointerOverUi()
        {
            if (EventSystem.current == null) return false;
            if (Input.touchCount > 0) return EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId);
            return EventSystem.current.IsPointerOverGameObject();
        }
    }
}
