using Google.XR.ARCoreExtensions;
using UnityEngine;
using UnityEngine.XR.ARSubsystems;

namespace GeoMonsters.Geo
{
    /// <summary>
    /// Anything that can tell us where the player is. The game only talks to this interface,
    /// so when an SDK dies you replace one class, not the whole game.
    /// </summary>
    public interface IGeoProvider
    {
        string Name { get; }
        bool HasFix { get; }
        GeoCoordinate Position { get; }
        /// <summary>Compass heading in degrees, 0 = north.</summary>
        float HeadingDegrees { get; }
        /// <summary>Estimated horizontal error in meters (68% confidence).</summary>
        float HorizontalAccuracy { get; }
    }

    /// <summary>Editor-only fake location. Move with WASD / arrow keys, Q/E to turn.</summary>
    public class EditorMockGeoProvider : IGeoProvider
    {
        private GeoCoordinate position;
        private float heading;

        public EditorMockGeoProvider(GeoCoordinate start)
        {
            position = start;
        }

        public string Name => "Editor mock";
        public bool HasFix => true;
        public GeoCoordinate Position => position;
        public float HeadingDegrees => heading;
        public float HorizontalAccuracy => 1f;

        /// <summary>Reads the keyboard and walks the fake player around.</summary>
        public void Tick(float deltaTime)
        {
            float forward = Input.GetAxisRaw("Vertical");
            float turn = (Input.GetKey(KeyCode.E) ? 1f : 0f) - (Input.GetKey(KeyCode.Q) ? 1f : 0f);
            float strafe = Input.GetAxisRaw("Horizontal");
            heading = (heading + turn * 90f * deltaTime + 360f) % 360f;
            const float speed = 4f; // meters per second, a brisk walk
            if (Mathf.Abs(forward) > 0.01f)
            {
                position = GeoMath.Offset(position, heading, forward * speed * deltaTime);
            }
            if (Mathf.Abs(strafe) > 0.01f)
            {
                position = GeoMath.Offset(position, heading + 90f, strafe * speed * deltaTime);
            }
        }
    }

    /// <summary>Plain phone GPS + compass via Unity's LocationService. Works everywhere, 5-20 m error.</summary>
    public class DeviceGpsGeoProvider : IGeoProvider
    {
        public string Name => "GPS + compass";

        public bool HasFix => Input.location.status == LocationServiceStatus.Running &&
                              Input.location.lastData.timestamp > 0;

        public GeoCoordinate Position => new GeoCoordinate(
            Input.location.lastData.latitude, Input.location.lastData.longitude);

        public float HeadingDegrees => Input.compass.trueHeading;
        public float HorizontalAccuracy => Input.location.lastData.horizontalAccuracy;

        /// <summary>Starts the location service. Call after the location permission was granted.</summary>
        public void Start()
        {
            if (Input.location.status == LocationServiceStatus.Stopped)
            {
                Input.compass.enabled = true;
                Input.location.Start(1f, 0.5f);
            }
        }
    }

    /// <summary>
    /// ARCore Geospatial: GPS + camera matched against Street View (VPS).
    /// Typically under 1-5 m and a few degrees of heading where VPS is available.
    /// </summary>
    public class GeospatialGeoProvider : IGeoProvider
    {
        private readonly AREarthManager earthManager;

        public GeospatialGeoProvider(AREarthManager earthManager)
        {
            this.earthManager = earthManager;
        }

        public string Name => "ARCore Geospatial";

        /// <summary>True only when Earth is enabled and currently tracking.</summary>
        public bool HasFix => !Application.isEditor && // ARCore's native library does not exist in the Unity editor
                              earthManager != null &&
                              earthManager.EarthState == EarthState.Enabled &&
                              earthManager.EarthTrackingState == TrackingState.Tracking;

        public GeoCoordinate Position
        {
            get
            {
                GeospatialPose pose = earthManager.CameraGeospatialPose;
                return new GeoCoordinate(pose.Latitude, pose.Longitude);
            }
        }

        /// <summary>Heading derived from the EUN rotation (the Heading field is deprecated).</summary>
        public float HeadingDegrees
        {
            get
            {
                // EunRotation: X+ east, Y+ up, Z+ north. The camera looks along its forward axis.
                Vector3 forward = earthManager.CameraGeospatialPose.EunRotation * Vector3.forward;
                float heading = Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg;
                return (heading + 360f) % 360f;
            }
        }

        public float HorizontalAccuracy => (float)earthManager.CameraGeospatialPose.HorizontalAccuracy;
        public float YawAccuracy => (float)earthManager.CameraGeospatialPose.OrientationYawAccuracy;
        public double Altitude => earthManager.CameraGeospatialPose.Altitude;
        public float VerticalAccuracy => (float)earthManager.CameraGeospatialPose.VerticalAccuracy;

        /// <summary>The raw camera pose: lat, lng, altitude, EUN rotation and all accuracies.</summary>
        public GeospatialPose Pose => earthManager.CameraGeospatialPose;
        public EarthState EarthState => Application.isEditor ? EarthState.ErrorSessionNotReady
            : earthManager != null ? earthManager.EarthState : EarthState.ErrorInternal;
        public TrackingState TrackingState => !Application.isEditor && earthManager != null ? earthManager.EarthTrackingState : TrackingState.None;
    }
}
