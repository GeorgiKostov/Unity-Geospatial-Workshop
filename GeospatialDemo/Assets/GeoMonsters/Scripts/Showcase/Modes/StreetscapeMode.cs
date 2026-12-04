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
    /// Streetscape Geometry: Google's building and terrain meshes around you (ARStreetscapeGeometryManager),
    /// raycasts against them (RaycastStreetscapeGeometry), and Geospatial Depth:
    /// with depth on, ARCore merges these meshes into the depth image, so virtual objects hide behind real buildings.
    /// </summary>
    public class StreetscapeMode : DemoMode
    {
        private List<XRRaycastHit> hits = new List<XRRaycastHit>();
        private readonly List<GameObject> paint = new List<GameObject>();
        private Text meshButton;
        private Text depthButton;
        private bool meshVisible = true;
        private bool depthOn;
        private string lastHit = "Tap a building to paint it.";

        public override string TabName => "STREETSCAPE";

        public override string Description =>
            "Streetscape Geometry: 3D building (blue, LOD1/LOD2 purple) and terrain (green) meshes from Google, within ~100 m. " +
            "Tap to raycast against them. DEPTH turns on Geospatial Depth: the meshes are merged into the depth map, so objects hide behind real buildings.";

        public override void Enter()
        {
            Text[] labels = UI.SetActions(
                new ActionSpec(meshVisible ? "MESH: ON" : "MESH: OFF", ToggleMesh),
                new ActionSpec(depthOn ? "DEPTH: ON" : "DEPTH: OFF", ToggleDepth),
                new ActionSpec("CLEAR", ClearPaint, ShowcaseUI.Gray));
            meshButton = labels[0];
            depthButton = labels[1];
            Ctx.Streetscape.Visible = meshVisible;
            foreach (GameObject blob in paint) blob.SetActive(true);
        }

        public override void Exit()
        {
            Ctx.Streetscape.Visible = false;
            foreach (GameObject blob in paint) blob.SetActive(false);
        }

        public override void Tick()
        {
            string tracking = Ctx.GeospatialTracking ? "" : "\n<color=#ffb347>Meshes appear once Geospatial is tracking.</color>";
            string depth = Ctx.OcclusionManager != null ? Ctx.OcclusionManager.currentEnvironmentDepthMode.ToString() : "n/a";
            UI.SetCard($"Buildings <b>{Ctx.Streetscape.BuildingCount}</b>   Terrain <b>{Ctx.Streetscape.TerrainCount}</b>   " +
                       $"Depth: <b>{depth}</b>\n{lastHit}{tracking}");
        }

        public override void OnTap(Vector2 screenPosition)
        {
            if (!Ctx.RaycastManager.RaycastStreetscapeGeometry(screenPosition, ref hits) || hits.Count == 0)
            {
                lastHit = "No streetscape hit (no mesh there, or not tracking yet).";
                return;
            }
            XRRaycastHit hit = hits[0];
            ARStreetscapeGeometry geometry = Ctx.StreetscapeManager.GetStreetscapeGeometry(hit.trackableId);
            string what = geometry != null ? $"{geometry.streetscapeGeometryType} ({geometry.quality})" : "geometry";
            lastHit = $"Hit {what} at <b>{hit.distance:F1} m</b>";

            // A flat paint splat lying on the surface
            Color color = Color.HSVToRGB(Random.value, 0.8f, 1f);
            GameObject blob = CreatePrimitive(PrimitiveType.Sphere, color, new Vector3(1.2f, 1.2f, 0.15f));
            Vector3 normal = hit.pose.up;
            blob.transform.SetPositionAndRotation(hit.pose.position + normal * 0.05f, Quaternion.LookRotation(normal));
            float scale = Mathf.Clamp(hit.distance / 10f, 0.5f, 4f);
            blob.transform.localScale *= scale;
            paint.Add(blob);
        }

        private void ToggleMesh()
        {
            meshVisible = !meshVisible;
            Ctx.Streetscape.Visible = meshVisible;
            meshButton.text = meshVisible ? "MESH: ON" : "MESH: OFF";
        }

        private void ToggleDepth()
        {
            if (Ctx.OcclusionManager == null) return;
            depthOn = !depthOn;
            // AROcclusionManager drives ARCore depth; ARCameraBackground then occludes virtual content.
            Ctx.OcclusionManager.enabled = depthOn;
            Ctx.OcclusionManager.requestedEnvironmentDepthMode = depthOn ? EnvironmentDepthMode.Best : EnvironmentDepthMode.Disabled;
            Ctx.OcclusionManager.requestedOcclusionPreferenceMode = OcclusionPreferenceMode.PreferEnvironmentOcclusion;
            depthButton.text = depthOn ? "DEPTH: ON" : "DEPTH: OFF";
            UI.ShowMessage(depthOn
                ? "Depth on: paint and monsters now hide\nbehind real buildings (if the phone supports depth)."
                : "Depth off.", 3f);
        }

        private void ClearPaint()
        {
            foreach (GameObject blob in paint) Destroy(blob);
            paint.Clear();
        }
    }
}
