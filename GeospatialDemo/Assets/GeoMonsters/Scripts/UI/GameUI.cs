using System;
using GeoMonsters.Map;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GeoMonsters.UI
{
    /// <summary>
    /// Builds the whole HUD from code so the scene stays simple to read.
    /// Map screen (tiles, markers, player arrow) and AR screen (status + buttons).
    /// </summary>
    public class GameUI : MonoBehaviour
    {
        public SlippyMapView Map { get; private set; }
        public RectTransform PlayerMarker { get; private set; }
        public Text TitleText { get; private set; }
        public Text StatusText { get; private set; }
        public Text MessageText { get; private set; }
        public Text DebugText { get; private set; }
        public Text ModeButtonText { get; private set; }
        public Text AnchorButtonText { get; private set; }
        public Text StreetscapeButtonText { get; private set; }
        public Sprite CircleSprite { get; private set; }

        public event Action ModeButtonPressed;
        public event Action AnchorButtonPressed;
        public event Action StreetscapeButtonPressed;
        public event Action RespawnButtonPressed;

        private GameObject mapPanel;
        private GameObject arButtons;
        private Font font;
        private float messageTimer;

        /// <summary>Creates canvas, event system and every widget.</summary>
        public void Build()
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            CircleSprite = CreateCircleSprite(64);
            EnsureEventSystem();

            var canvasGo = new GameObject("HUD Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;
            RectTransform root = canvasGo.GetComponent<RectTransform>();

            BuildMapPanel(root);

            // Top bar (both modes)
            var top = Panel(root, "Top Bar", new Color(0, 0, 0, 0.55f));
            Anchor(top, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -260), Vector2.zero);
            TitleText = Label(top, "Title", "GEO MONSTERS", 52, TextAnchor.UpperLeft, FontStyle.Bold);
            Anchor(TitleText.rectTransform, new Vector2(0, 0), new Vector2(1, 1), new Vector2(40, 0), new Vector2(-40, -70));
            StatusText = Label(top, "Status", "", 34, TextAnchor.LowerLeft, FontStyle.Normal);
            Anchor(StatusText.rectTransform, new Vector2(0, 0), new Vector2(1, 1), new Vector2(40, 20), new Vector2(-40, -110));

            // Message in the middle
            MessageText = Label(root, "Message", "", 48, TextAnchor.MiddleCenter, FontStyle.Bold);
            MessageText.color = Color.white;
            var outline = MessageText.gameObject.AddComponent<Outline>();
            outline.effectColor = Color.black;
            outline.effectDistance = new Vector2(3, -3);
            Anchor(MessageText.rectTransform, new Vector2(0, 0.55f), new Vector2(1, 0.7f), new Vector2(40, 0), new Vector2(-40, 0));

            // Debug panel above the bottom buttons
            var debugPanel = Panel(root, "Debug Panel", new Color(0, 0, 0, 0.45f));
            Anchor(debugPanel, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 230), new Vector2(0, 560));
            DebugText = Label(debugPanel, "Debug", "", 28, TextAnchor.UpperLeft, FontStyle.Normal);
            Anchor(DebugText.rectTransform, Vector2.zero, Vector2.one, new Vector2(30, 10), new Vector2(-30, -10));

            // Bottom buttons
            ModeButtonText = Button(root, "Mode Button", "AR VIEW", new Vector2(0.05f, 0.02f), new Vector2(0.48f, 0.105f),
                new Color(0.95f, 0.3f, 0.3f), () => ModeButtonPressed?.Invoke());
            Button(root, "Respawn Button", "RESPAWN HERE", new Vector2(0.52f, 0.02f), new Vector2(0.95f, 0.105f),
                new Color(0.25f, 0.25f, 0.3f), () => RespawnButtonPressed?.Invoke());

            arButtons = new GameObject("AR Buttons", typeof(RectTransform));
            arButtons.transform.SetParent(root, false);
            Anchor((RectTransform)arButtons.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            AnchorButtonText = Button((RectTransform)arButtons.transform, "Anchor Button", "ANCHOR: TERRAIN",
                new Vector2(0.05f, 0.83f), new Vector2(0.48f, 0.87f), new Color(0.2f, 0.45f, 0.9f), () => AnchorButtonPressed?.Invoke());
            StreetscapeButtonText = Button((RectTransform)arButtons.transform, "Streetscape Button", "BUILDINGS: OFF",
                new Vector2(0.52f, 0.83f), new Vector2(0.95f, 0.87f), new Color(0.2f, 0.45f, 0.9f), () => StreetscapeButtonPressed?.Invoke());
        }

        /// <summary>Shows the map screen or the AR screen.</summary>
        public void SetMapMode(bool isMap)
        {
            mapPanel.SetActive(isMap);
            arButtons.SetActive(!isMap);
            ModeButtonText.text = isMap ? "AR VIEW" : "MAP";
        }

        /// <summary>Shows a big message for a few seconds.</summary>
        public void ShowMessage(string text, float seconds = 3f)
        {
            MessageText.text = text;
            messageTimer = seconds;
        }

        /// <summary>Creates a round marker with a text label on the map.</summary>
        public RectTransform CreateMapMarker(string label, Color color)
        {
            var marker = new GameObject($"Marker {label}", typeof(RectTransform), typeof(Image));
            marker.transform.SetParent(Map.MarkerContainer, false);
            var image = marker.GetComponent<Image>();
            image.sprite = CircleSprite;
            image.color = color;
            image.raycastTarget = false;
            var rect = (RectTransform)marker.transform;
            rect.sizeDelta = new Vector2(70, 70);
            Text text = Label(rect, "Label", label, 30, TextAnchor.UpperCenter, FontStyle.Bold);
            text.color = Color.black;
            Anchor(text.rectTransform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(-200, -60), new Vector2(200, 0));
            return rect;
        }

        private void Update()
        {
            if (messageTimer > 0f)
            {
                messageTimer -= Time.deltaTime;
                if (messageTimer <= 0f) MessageText.text = "";
            }
        }

        private void BuildMapPanel(RectTransform root)
        {
            var panel = Panel(root, "Map Panel", new Color(0.82f, 0.85f, 0.8f, 1f));
            Anchor(panel, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            panel.gameObject.AddComponent<RectMask2D>();
            mapPanel = panel.gameObject;

            var tiles = new GameObject("Tiles", typeof(RectTransform)).GetComponent<RectTransform>();
            tiles.SetParent(panel, false);
            var markers = new GameObject("Markers", typeof(RectTransform)).GetComponent<RectTransform>();
            markers.SetParent(panel, false);

            Map = panel.gameObject.AddComponent<SlippyMapView>();
            Map.Initialize(tiles, markers);

            // Player: blue dot plus a direction wedge
            var player = new GameObject("Player Marker", typeof(RectTransform), typeof(Image));
            player.transform.SetParent(panel, false);
            var playerImage = player.GetComponent<Image>();
            playerImage.sprite = CircleSprite;
            playerImage.color = new Color(0.1f, 0.45f, 1f);
            PlayerMarker = (RectTransform)player.transform;
            PlayerMarker.sizeDelta = new Vector2(56, 56);
            var arrow = new GameObject("Heading", typeof(RectTransform), typeof(Image));
            arrow.transform.SetParent(PlayerMarker, false);
            var arrowRect = (RectTransform)arrow.transform;
            arrowRect.sizeDelta = new Vector2(16, 60);
            arrowRect.anchoredPosition = new Vector2(0, 50);
            arrow.GetComponent<Image>().color = new Color(0.1f, 0.45f, 1f);

            // Zoom buttons and attribution
            Button(panel, "Zoom In", "+", new Vector2(0.84f, 0.62f), new Vector2(0.96f, 0.68f), new Color(1, 1, 1, 0.9f), () => Map.ChangeZoom(1)).color = Color.black;
            Button(panel, "Zoom Out", "-", new Vector2(0.84f, 0.55f), new Vector2(0.96f, 0.61f), new Color(1, 1, 1, 0.9f), () => Map.ChangeZoom(-1)).color = Color.black;
            Text attribution = Label(panel, "Attribution", "© OpenStreetMap contributors", 24, TextAnchor.LowerRight, FontStyle.Normal);
            attribution.color = new Color(0.1f, 0.1f, 0.1f);
            Anchor(attribution.rectTransform, new Vector2(0, 0.29f), new Vector2(1, 0.32f), new Vector2(20, 0), new Vector2(-20, 0));
        }

        // ---------- small widget helpers ----------

        private static void EnsureEventSystem()
        {
            if (EventSystem.current != null) return;
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }

        private static RectTransform Panel(RectTransform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return (RectTransform)go.transform;
        }

        private Text Label(RectTransform parent, string name, string text, int size, TextAnchor alignment, FontStyle style)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var label = go.GetComponent<Text>();
            label.font = font;
            label.text = text;
            label.fontSize = size;
            label.fontStyle = style;
            label.alignment = alignment;
            label.color = Color.white;
            label.raycastTarget = false;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            return label;
        }

        private Text Button(RectTransform parent, string name, string text, Vector2 anchorMin, Vector2 anchorMax, Color color, Action onClick)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = color;
            go.GetComponent<Button>().onClick.AddListener(() => onClick());
            var rect = (RectTransform)go.transform;
            Anchor(rect, anchorMin, anchorMax, Vector2.zero, Vector2.zero);
            Text label = Label(rect, "Label", text, 40, TextAnchor.MiddleCenter, FontStyle.Bold);
            Anchor(label.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            return label;
        }

        private static void Anchor(RectTransform rect, Vector2 min, Vector2 max, Vector2 offsetMin, Vector2 offsetMax)
        {
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
        }

        private static Sprite CreateCircleSprite(int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float radius = size / 2f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(radius, radius));
                    float alpha = Mathf.Clamp01(radius - d); // 1 px soft edge
                    bool rim = d > radius - 5f;
                    texture.SetPixel(x, y, rim ? new Color(1, 1, 1, alpha) : new Color(1, 1, 1, alpha));
                }
            }
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }
    }
}
