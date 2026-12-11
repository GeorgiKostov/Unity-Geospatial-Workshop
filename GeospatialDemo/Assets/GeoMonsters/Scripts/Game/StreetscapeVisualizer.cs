using System.Collections.Generic;
using Google.XR.ARCoreExtensions;
using UnityEngine;
using UnityEngine.XR.ARSubsystems;

namespace GeoMonsters.Game
{
    /// <summary>
    /// Shows ARCore Streetscape Geometry: Google's low-poly building and terrain meshes
    /// around you (from Street View / Maps data). Useful for occlusion, physics or gameplay.
    /// </summary>
    public class StreetscapeVisualizer : MonoBehaviour
    {
        [SerializeField] private ARStreetscapeGeometryManager streetscapeManager;
        [SerializeField] private Material buildingMaterial;
        [SerializeField] private Material terrainMaterial;

        private readonly Dictionary<TrackableId, GameObject> meshes = new Dictionary<TrackableId, GameObject>();
        private readonly Dictionary<TrackableId, ARStreetscapeGeometry> geometries = new Dictionary<TrackableId, ARStreetscapeGeometry>();
        private bool visible;
        private Material lod2Material;

        public int BuildingCount { get; private set; }
        public int TerrainCount { get; private set; }

        public bool Visible
        {
            get => visible;
            set
            {
                visible = value;
                foreach (GameObject go in meshes.Values) go.SetActive(visible);
            }
        }

        /// <summary>LOD2 buildings (with roof shapes) get a purple tint, LOD1 (boxes) stay blue.</summary>
        private Material Lod2Material => lod2Material != null ? lod2Material
            : lod2Material = new Material(buildingMaterial) { color = new Color(0.7f, 0.4f, 1f, 0.4f) };

        private void OnEnable()
        {
            if (streetscapeManager != null)
                streetscapeManager.StreetscapeGeometriesChanged += OnGeometriesChanged;
        }

        private void OnDisable()
        {
            if (streetscapeManager != null)
                streetscapeManager.StreetscapeGeometriesChanged -= OnGeometriesChanged;
        }

        private void OnGeometriesChanged(ARStreetscapeGeometriesChangedEventArgs args)
        {
            foreach (ARStreetscapeGeometry geometry in args.Added) AddMesh(geometry);
            foreach (ARStreetscapeGeometry geometry in args.Updated) geometries[geometry.trackableId] = geometry;
            foreach (ARStreetscapeGeometry geometry in args.Removed) RemoveMesh(geometry.trackableId);
        }

        private void AddMesh(ARStreetscapeGeometry geometry)
        {
            if (meshes.ContainsKey(geometry.trackableId) || geometry.mesh == null) return;
            bool isBuilding = geometry.streetscapeGeometryType == StreetscapeGeometryType.Building;
            var go = new GameObject(isBuilding ? "Streetscape Building" : "Streetscape Terrain");
            go.transform.SetParent(transform, false); // keep meshes alive with GeoCore when labs change
            go.AddComponent<MeshFilter>().sharedMesh = geometry.mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = !isBuilding ? terrainMaterial
                : geometry.quality == StreetscapeGeometryQuality.BuildingLOD2 ? Lod2Material : buildingMaterial;
            go.SetActive(visible);
            meshes[geometry.trackableId] = go;
            geometries[geometry.trackableId] = geometry;
            if (isBuilding) BuildingCount++; else TerrainCount++;
        }

        private void RemoveMesh(TrackableId id)
        {
            if (meshes.TryGetValue(id, out GameObject go))
            {
                Destroy(go);
                meshes.Remove(id);
                geometries.Remove(id);
            }
        }

        /// <summary>Geometry poses can be refined while tracking, so copy them every frame.</summary>
        private void Update()
        {
            foreach (KeyValuePair<TrackableId, ARStreetscapeGeometry> pair in geometries)
            {
                if (!meshes.TryGetValue(pair.Key, out GameObject go)) continue;
                bool tracking = pair.Value.trackingState == TrackingState.Tracking;
                go.SetActive(visible && tracking);
                go.transform.SetPositionAndRotation(pair.Value.pose.position, pair.Value.pose.rotation);
            }
        }
    }
}
