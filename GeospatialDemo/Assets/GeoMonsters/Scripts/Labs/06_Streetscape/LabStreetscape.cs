using System.Collections.Generic;
using GeoMonsters.Core;
using GeoMonsters.UI;
using Google.XR.ARCoreExtensions;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARSubsystems;

namespace GeoMonsters.Labs
{
    /// <summary>
    /// LAB 6: STREETSCAPE
    /// Once ARCore Geospatial is tracking (VPS), Google sends low-poly 3D meshes
    /// of the buildings and terrain within about 100 m. This lab shows them, lets you tap them to paint them,
    /// and turns on Geospatial Depth so virtual objects hide behind real buildings.
    ///
    /// Key APIs:
    /// - ARStreetscapeGeometryManager: the meshes (drawn by StreetscapeVisualizer: LOD1 blue, LOD2 purple, terrain green)
    /// - ARRaycastManager.RaycastStreetscapeGeometry: a ray from the tapped pixel into those meshes
    /// - AROcclusionManager: depth. With Streetscape on, ARCore merges the meshes into the depth image.
    ///
    /// Try this:
    /// 1) Paint only buildings: ignore hits whose streetscapeGeometryType is Terrain.
    /// 2) Put a label above each splat with CreateLabel(...) showing the building quality (LOD1 / LOD2).
    /// 3) Hide and seek: switch MESH off and DEPTH on, place a splat, then walk until a building is in between.
    ///
    /// Docs: https://developers.google.com/ar/develop/unity-arf/geospatial/streetscape-geometry
    /// </summary>
    public class LabStreetscape : Lab
    {
        private List<XRRaycastHit> hits = new List<XRRaycastHit>(); // not readonly: the raycast takes it by ref
        private readonly List<GameObject> splats = new List<GameObject>();
        private Text meshButton, depthButton;
        private bool meshVisible = true, depthOn;
        private string lastHit = "Tap a building to paint it.";

        public override string Title => "Streetscape";
        public override string Goal => "See Google's 3D buildings around you and hide things behind them";

        protected override void OnLabStart()
        {
            Hud.SetSteps("Get a VPS fix outside", "Buildings appear as blue blocks", "Tap a building to paint it", "Turn DEPTH on");
            Text[] labels = Hud.SetActions(
                new ActionSpec("MESH: ON", ToggleMesh),
                new ActionSpec("DEPTH: OFF", ToggleDepth),
                new ActionSpec("CLEAR", ClearPaint, Theme.Gray));
            meshButton = labels[0];
            depthButton = labels[1];
            Core.Streetscape.Visible = true; // StreetscapeVisualizer turns ARCore's meshes into visible GameObjects
        }

        protected override void OnLabEnd()
        {
            // The AR session outlives this lab, so switch everything back off
            Core.Streetscape.Visible = false;
            SetDepth(false); // depth costs performance
            ClearPaint();
        }

        protected override void OnLabUpdate()
        {
            // Streetscape meshes only arrive while Geospatial (VPS) is tracking, plain GPS is not enough
            if (Geo.IsGeospatial) Hud.CompleteStep(0);
            if (Core.Streetscape.BuildingCount > 0) Hud.CompleteStep(1);

            string hint = Geo.IsGeospatial || Core.Streetscape.BuildingCount > 0 ? lastHit
                : "<color=#F2B035>No VPS fix yet: point the camera at buildings across the street.</color>";
            // What depth the phone actually delivers: stays Disabled if the phone has no depth support
            string depth = Core.OcclusionManager != null ? Core.OcclusionManager.currentEnvironmentDepthMode.ToString() : "n/a";
            Hud.SetCard($"Buildings <b>{Core.Streetscape.BuildingCount}</b>   Terrain <b>{Core.Streetscape.TerrainCount}</b>   " +
                        $"Depth <b>{depth}</b>\n{hint}");
        }

        protected override void OnTap(Vector2 screenPosition)
        {
            // Shoot a ray from the tapped pixel into Google's building and terrain meshes
            if (!Core.RaycastManager.RaycastStreetscapeGeometry(screenPosition, ref hits) || hits.Count == 0)
            {
                lastHit = "Nothing hit: no mesh there yet, or no VPS fix.";
                return;
            }
            XRRaycastHit hit = hits[0];
            ARStreetscapeGeometry geometry = Core.StreetscapeManager.GetStreetscapeGeometry(hit.trackableId);
            string what = geometry != null ? $"{geometry.streetscapeGeometryType} ({geometry.quality})" : "a mesh";
            lastHit = $"Hit {what} at <b>{hit.distance:F1} m</b>. Now try DEPTH and walk around.";
            if (geometry != null && geometry.streetscapeGeometryType == StreetscapeGeometryType.Building) Hud.CompleteStep(2);

            // A flat paint splat lying on the surface. hit.pose.up points out of the surface (its normal).
            Color color = Color.HSVToRGB(Random.value, 0.8f, 1f);
            GameObject splat = CreatePrimitive(PrimitiveType.Sphere, color, new Vector3(1.2f, 1.2f, 0.15f));
            Vector3 normal = hit.pose.up;
            splat.transform.SetPositionAndRotation(hit.pose.position + normal * 0.05f, Quaternion.LookRotation(normal));
            splat.transform.localScale *= Mathf.Clamp(hit.distance / 10f, 0.5f, 4f); // bigger when far, so you can see it
            splats.Add(splat);
        }

        private void ToggleMesh()
        {
            meshVisible = !meshVisible;
            Core.Streetscape.Visible = meshVisible;
            meshButton.text = meshVisible ? "MESH: ON" : "MESH: OFF";
        }

        private void ToggleDepth()
        {
            SetDepth(!depthOn);
            Hud.ShowMessage(depthOn ? "Depth on: paint now hides behind real buildings\n(if this phone supports depth)." : "Depth off.");
        }

        /// <summary>
        /// AROcclusionManager asks ARCore for a depth image every frame. The camera background then
        /// hides virtual objects that are further away than the real thing in that pixel.
        /// </summary>
        private void SetDepth(bool on)
        {
            if (Core.OcclusionManager == null) return;
            depthOn = on;
            Core.OcclusionManager.enabled = on;
            Core.OcclusionManager.requestedEnvironmentDepthMode = on ? EnvironmentDepthMode.Best : EnvironmentDepthMode.Disabled;
            Core.OcclusionManager.requestedOcclusionPreferenceMode = OcclusionPreferenceMode.PreferEnvironmentOcclusion;
            if (depthButton != null) depthButton.text = on ? "DEPTH: ON" : "DEPTH: OFF";
            if (on) Hud.CompleteStep(3);
        }

        private void ClearPaint()
        {
            foreach (GameObject splat in splats) Destroy(splat);
            splats.Clear();
        }
    }
}
