using GeoMonsters.Game;
using GeoMonsters.Geo;
using GeoMonsters.UI;
using Google.XR.ARCoreExtensions;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

namespace GeoMonsters.Showcase
{
    /// <summary>
    /// Every AR Foundation and ARCore Extensions component the demo uses, in one place.
    /// The editor setup script (Geo Monsters > 2. Rebuild demo scene) fills these in.
    /// </summary>
    public class ShowcaseContext : MonoBehaviour
    {
        [Header("AR Foundation")]
        public ARSession Session;
        public Camera ArCamera;
        public ARCameraManager CameraManager;
        public ARAnchorManager AnchorManager;
        public ARRaycastManager RaycastManager;
        public ARPlaneManager PlaneManager;
        public AROcclusionManager OcclusionManager;

        [Header("ARCore Extensions")]
        public ARCoreExtensions Extensions;
        public AREarthManager EarthManager;
        public ARStreetscapeGeometryManager StreetscapeManager;
        public ARSemanticManager SemanticManager;
        public ARRecordingManager RecordingManager;
        public ARPlaybackManager PlaybackManager;

        [Header("Demo")]
        public GeoLocationService Geo;
        public ShowcaseUI UI;
        public StreetscapeVisualizer Streetscape;
        public Material BaseMaterial;
        public Material SemanticOverlayMaterial;

        /// <summary>The runtime copy of the extensions config. Modes change it to switch features on and off.</summary>
        public ARCoreExtensionsConfig Config => Extensions.ARCoreExtensionsConfig;

        /// <summary>True while ARCore Geospatial is tracking (Earth enabled + camera pose available).</summary>
        public bool GeospatialTracking => Geo.Geospatial.HasFix;
    }
}
