using GeoMonsters.Core;
using GeoMonsters.Game;
using GeoMonsters.Geo;
using GeoMonsters.UI;
using UnityEngine;

namespace GeoMonsters.Labs
{
    /// <summary>
    /// YOUR APP: start here.
    /// The scene already has one cube with a GeoPin. Paste your own coordinates into it and press Play.
    ///
    /// Ideas (each one is a small step from the labs):
    /// - Treasure hunt: hide 5 GeoPins, show "warmer / colder" from the distance (lab 1 + 4).
    /// - Audio tour: play a clip when you get within 20 m of a pin (AudioSource.Play).
    /// - AR signs: a big text label on a rooftop anchor (lab 4, Anchor Type = Rooftop).
    /// - Territory game: colour the map tiles you have walked through (lab 3).
    /// - Ghost walls: hide monsters behind real buildings with Streetscape (lab 6).
    ///
    /// Useful bits:
    ///   Geo.Current.Position                     where you are (latitude, longitude)
    ///   Geo.IsGeospatial                         true when VPS is tracking (exact)
    ///   GeoMath.DistanceMeters(a, b)             metres between two coordinates
    ///   GeoMath.BearingDegrees(a, b)             direction from a to b (0 = north)
    ///   GeoMath.Offset(here, bearing, metres)    a coordinate some metres away
    ///   Hud.SetCard / Hud.ShowMessage / Hud.SetActions   text and buttons on screen
    /// </summary>
    public class MyApp : Lab
    {
        public override string Title => "Your App";
        public override string Goal => "An empty starting point. Change MyApp.cs and the GeoPin cube.";

        [Tooltip("Shows a message when you get closer than this to the first GeoPin.")]
        [SerializeField] private float arriveDistance = 15f;

        private GeoPin target;
        private bool arrived;

        protected override void OnLabStart()
        {
            target = FindAnyObjectByType<GeoPin>();
            Hud.SetActions(
                new ActionSpec("HELLO", () => Hud.ShowMessage("Hello from MyApp.cs")),
                new ActionSpec("CUBE IN FRONT OF ME", MoveCubeHere, Theme.Gray));
        }

        protected override void OnLabUpdate()
        {
            if (Geo.Current == null || target == null || target.Target == null)
            {
                Hud.SetCard("Waiting for a location...");
                return;
            }

            // Example: distance and direction to the pin, plus an "arrived" moment
            double distance = GeoMath.DistanceMeters(Geo.Current.Position, target.Target.Value);
            double bearing = GeoMath.BearingDegrees(Geo.Current.Position, target.Target.Value);
            Hud.SetCard($"<b>{target.name}</b> is {distance:F0} m away, direction {bearing:F0}°");

            if (!arrived && distance < arriveDistance)
            {
                arrived = true;
                Hud.ShowMessage($"You reached {target.name}");
            }
        }

        /// <summary>For testing anywhere: moves the cube 8 m in front of you. Your real coordinates stay in the scene.</summary>
        private void MoveCubeHere()
        {
            if (Geo.Current == null || target == null) return;
            target.MoveTo(GeoMath.Offset(Geo.Current.Position, Geo.Current.HeadingDegrees, 8));
            arrived = false;
            Hud.ShowMessage($"{target.name} is now 8 m straight ahead, on the ground.");
        }
    }
}
