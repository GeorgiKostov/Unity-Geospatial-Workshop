using System.Collections;
using Google.XR.ARCoreExtensions;
using UnityEngine;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif

namespace GeoMonsters.Geo
{
    /// <summary>
    /// Picks the best available location source every frame:
    /// ARCore Geospatial (if localized and accurate) → phone GPS → editor mock.
    /// </summary>
    public class GeoLocationService : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private AREarthManager earthManager;

        [Header("Editor mock start position (FH Hagenberg campus)")]
        [SerializeField] private double mockLatitude = 48.368100;
        [SerializeField] private double mockLongitude = 14.512900;

        [Header("When is Geospatial good enough?")]
        [Tooltip("Use Geospatial only if its horizontal accuracy is better than this (meters).")]
        [SerializeField] private float geospatialMaxHorizontalError = 20f;

        private EditorMockGeoProvider mockProvider;
        private DeviceGpsGeoProvider gpsProvider;
        private GeospatialGeoProvider geospatialProvider;
        private VpsAvailabilityPromise vpsPromise;

        public IGeoProvider Current { get; private set; }
        public GeospatialGeoProvider Geospatial => geospatialProvider;
        public DeviceGpsGeoProvider Gps => gpsProvider;
        public string VpsStatus { get; private set; } = "not checked";
        public string PermissionStatus { get; private set; } = "requesting";

        /// <summary>True when the current fix comes from ARCore Geospatial.</summary>
        public bool IsGeospatial => Current == geospatialProvider && geospatialProvider.HasFix;

        private void Awake()
        {
            mockProvider = new EditorMockGeoProvider(new GeoCoordinate(mockLatitude, mockLongitude));
            gpsProvider = new DeviceGpsGeoProvider();
            geospatialProvider = new GeospatialGeoProvider(earthManager);
        }

        private IEnumerator Start()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            // ARCore Extensions also asks for this when Geospatial is on; asking first lets GPS start early.
            if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
            {
                Permission.RequestUserPermission(Permission.FineLocation);
            }
            float waited = 0f;
            while (!Permission.HasUserAuthorizedPermission(Permission.FineLocation) && waited < 30f)
            {
                waited += Time.deltaTime;
                yield return null;
            }
            PermissionStatus = Permission.HasUserAuthorizedPermission(Permission.FineLocation)
                ? "granted" : "DENIED (enable location in Android settings)";
#else
            PermissionStatus = "editor";
            yield return null;
#endif
            gpsProvider.Start();
        }

        private void Update()
        {
#if UNITY_EDITOR
            mockProvider.Tick(Time.deltaTime);
#endif
            Current = ChooseProvider();
            CheckVpsOnce();
        }

        /// <summary>The fallback chain: the core idea of this demo.</summary>
        private IGeoProvider ChooseProvider()
        {
            if (geospatialProvider.HasFix &&
                geospatialProvider.HorizontalAccuracy <= geospatialMaxHorizontalError)
            {
                return geospatialProvider;
            }
#if UNITY_EDITOR
            return mockProvider;
#else
            return gpsProvider.HasFix ? (IGeoProvider)gpsProvider : null;
#endif
        }

        /// <summary>Asks again at the current GPS position (e.g. after walking somewhere else).</summary>
        public void RecheckVps()
        {
            vpsPromise = null;
        }

        /// <summary>Asks Google once whether VPS (Street View localization) exists where we stand.</summary>
        private void CheckVpsOnce()
        {
#if !UNITY_EDITOR
            if (vpsPromise == null && gpsProvider.HasFix && ARCoreExtensionsAvailable())
            {
                GeoCoordinate here = gpsProvider.Position;
                vpsPromise = AREarthManager.CheckVpsAvailabilityAsync(here.Latitude, here.Longitude);
                VpsStatus = "checking...";
            }
            if (vpsPromise != null && vpsPromise.State == PromiseState.Done && VpsStatus == "checking...")
            {
                VpsStatus = vpsPromise.Result.ToString();
            }
#else
            VpsStatus = "n/a in editor";
#endif
        }

        private bool ARCoreExtensionsAvailable()
        {
            return earthManager != null && earthManager.EarthState != EarthState.ErrorSessionNotReady;
        }
    }
}
