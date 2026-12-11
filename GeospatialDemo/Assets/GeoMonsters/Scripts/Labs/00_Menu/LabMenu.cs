using GeoMonsters.Core;
using GeoMonsters.UI;

namespace GeoMonsters.Labs
{
    /// <summary>
    /// The main menu: one card per lab. Each card opens a scene.
    /// To add your own lab: make a scene with a script that inherits from Lab,
    /// add the scene to File > Build Profiles, and add a card here.
    /// </summary>
    public class LabMenu : Lab
    {
        public override string Title => "Geo Labs";
        public override string Goal => "Location-based AR, one idea at a time. Pick a lab.";

        protected override void OnLabStart()
        {
            Hud.ShowMenu(new[]
            {
                Card("1  GPS only", "Where am I? The phone's GPS and compass, and why they are 5–50 m off.", "anywhere", "Lab01_Gps"),
                Card("2  VPS", "ARCore Geospatial: Google matches your camera to Street View. Metre accuracy.", "outdoors", "Lab02_Vps"),
                Card("3  Map tiles", "A 2D map from OpenStreetMap tiles, and the maths behind zoom/x/y.", "anywhere", "Lab03_Map"),
                Card("4  Pin it", "Paste coordinates from Google Maps, an object appears there. Size, height, anchors.", "outdoors", "Lab04_Pin"),
                Card("5  Monsters", "The game: monsters spawn around you. Find them on the map, catch them in AR.", "outdoors", "Lab05_Monsters"),
                Card("6  Streetscape", "Google's 3D buildings around you. Hide things behind real walls.", "outdoors", "Lab06_Streetscape"),
                Card("7  Scene Semantics", "Every camera pixel labelled: sky, building, road, person...", "outdoors", "Lab07_Semantics"),
                Card("8  Record & Replay", "Record a walk outside, replay it indoors. All labs work on the replay.", "anywhere", "Lab08_Record"),
                Card("9  Places", "Real cafés, castles and churches from OpenStreetMap, pinned around you.", "outdoors", "Lab09_Places"),
                Card("Your App", "An empty starting point with one pinned cube. Build your own idea here.", "", "Lab99_YourApp"),
            });
        }

        private MenuCard Card(string title, string subtitle, string badge, string scene)
        {
            return new MenuCard(title, subtitle, badge, () => Core.LoadScene(scene));
        }
    }
}
