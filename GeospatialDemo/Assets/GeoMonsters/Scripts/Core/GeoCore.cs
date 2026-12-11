using GeoMonsters.Game;
using GeoMonsters.Geo;
using GeoMonsters.UI;
using Google.XR.ARCoreExtensions;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;

namespace GeoMonsters.Core
{
    /// <summary>
    /// Everything the labs share, created once and kept alive between scenes:
    /// the AR session and camera, ARCore Extensions, the location service and the HUD.
    ///
    /// You never put this in a scene yourself. The first Lab that starts loads the
    /// "GeoCore" prefab from Resources (see Lab.cs). Keeping it alive means ARCore stays
    /// localized (VPS) when you switch from one lab to the next.
    /// </summary>
    public class GeoCore : MonoBehaviour
    {
        public const string MenuScene = "Menu";

        /// <summary>The one running instance (null until the first lab starts).</summary>
        public static GeoCore Instance { get; private set; }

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

        [Header("Shared")]
        public GeoLocationService Geo;
        public LabHud Hud;
        public StreetscapeVisualizer Streetscape;
        public Material BaseMaterial;
        public Material SemanticOverlayMaterial;

        /// <summary>The runtime copy of the ARCore Extensions config. Labs switch features on and off here.</summary>
        public ARCoreExtensionsConfig Config => Extensions.ARCoreExtensionsConfig;

        /// <summary>Loads the core prefab if no lab has done it yet. Called by Lab.Awake.</summary>
        public static GeoCore Ensure()
        {
            if (Instance != null) return Instance;
            var prefab = Resources.Load<GeoCore>("GeoCore");
            if (prefab == null)
            {
                Debug.LogError("GeoCore prefab missing. Run 'Geo Monsters > 2. Rebuild Geo Core and lab scenes'.");
                return null;
            }
            Instantiate(prefab).name = "GeoCore";
            return Instance;
        }

        private void Awake()
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            // Work on a copy, so labs can switch features on and off without changing the asset on disk.
            Extensions.ARCoreExtensionsConfig = Instantiate(Extensions.ARCoreExtensionsConfig);
            Hud.Build();
            Hud.BackPressed += () => LoadScene(MenuScene);
        }

        private void Update()
        {
            Hud.SetStatus(LocationStatus.Read(this));
            if (Hud.WhyVisible) Hud.SetWhyText(LocationStatus.Explain(this));
        }

        /// <summary>True between "open another lab" and that lab starting. Labs stop updating meanwhile.</summary>
        public bool IsLeaving { get; private set; }

        /// <summary>Opens another lab (or the menu). Cleans up what the current lab left behind first.</summary>
        public void LoadScene(string sceneName)
        {
            IsLeaving = true; // the scene only changes at the end of this frame: don't let the old lab draw again
            // Anchors live under the XR Origin, which survives scene changes, so remove them here.
            foreach (ARAnchor anchor in AnchorManager.trackables) Destroy(anchor.gameObject);
            SetPlanesVisible(false);
            Hud.ResetForNextLab();
            SceneManager.LoadScene(sceneName);
        }

        /// <summary>Called by Lab when the new lab starts.</summary>
        public void OnLabStarted() => IsLeaving = false;

        /// <summary>Shows or hides the detected AR planes (the white grids).</summary>
        public void SetPlanesVisible(bool visible)
        {
            planesVisible = visible;
            PlaneManager.SetTrackablesActive(visible);
        }

        private bool planesVisible;

        private void OnEnable() => PlaneManager.trackablesChanged.AddListener(OnPlanesChanged);
        private void OnDisable() => PlaneManager.trackablesChanged.RemoveListener(OnPlanesChanged);

        private void OnPlanesChanged(ARTrackablesChangedEventArgs<ARPlane> args)
        {
            foreach (ARPlane plane in args.added) plane.gameObject.SetActive(planesVisible);
        }
    }
}
