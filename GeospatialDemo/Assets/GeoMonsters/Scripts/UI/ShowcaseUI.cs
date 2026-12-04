using System;
using System.Collections.Generic;
using GeoMonsters.Map;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GeoMonsters.UI
{
    /// <summary>One button in the bottom action bar of a mode.</summary>
    public struct ActionSpec
    {
        public string Label;
        public Action OnClick;
        public Color Color;

        public ActionSpec(string label, Action onClick, Color? color = null)
        {
            Label = label;
            OnClick = onClick;
            Color = color ?? ShowcaseUI.Blue;
        }
    }

    /// <summary>
    /// Builds the whole HUD from code so the scene stays simple to read:
    /// top bar, feature tabs, mode description, info card, bottom action buttons,
    /// a debug panel, a full-screen overlay (Scene Semantics) and the OSM map (Monsters).
    /// </summary>
    public class ShowcaseUI : MonoBehaviour
    {
        public static readonly Color Blue = new Color(0.2f, 0.45f, 0.9f);
        public static readonly Color Red = new Color(0.9f, 0.3f, 0.3f);
        public static readonly Color Green = new Color(0.2f, 0.65f, 0.35f);
        public static readonly Color Gray = new Color(0.25f, 0.25f, 0.3f);
        private static readonly Color TabIdle = new Color(0.15f, 0.15f, 0.2f, 0.85f);
        private static readonly Color TabActive = new Color(1f, 0.75f, 0.2f, 1f);

        public SlippyMapView Map { get; private set; }
        public RectTransform PlayerMarker { get; private set; }
        public RawImage Overlay { get; private set; }
        public Text TitleText { get; private set; }
        public Text StatusText { get; private set; }
        public Text DebugText { get; private set; }
        public Sprite CircleSprite { get; private set; }
        public bool DebugVisible => debugPanel.activeSelf;

        public event Action<int> TabSelected;

        private GameObject mapPanel;
        private GameObject cardPanel;
        private GameObject debugPanel;
        private Text cardText;
        private Text descriptionText;
        private Text messageText;
        private RectTransform actionsRoot;
        private readonly List<Image> tabImages = new List<Image>();
        private readonly List<Text> tabLabels = new List<Text>();
        private Font font;
        private float messageTimer;

        /// <summary>Creates canvas, event system and every widget.</summary>
        public void Build(IReadOnlyList<string> tabNames)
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

            // Full-screen overlay (Scene Semantics draws its label image here)
            Overlay = new GameObject("Overlay", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
            Overlay.transform.SetParent(root, false);
            Overlay.raycastTarget = false;
            Anchor(Overlay.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Overlay.gameObject.SetActive(false);

            BuildMapPanel(root);

            // Top bar
            var top = Panel(root, "Top Bar", new Color(0, 0, 0, 0.6f));
            Anchor(top, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -175), Vector2.zero);
            TitleText = Label(top, "Title", "ARCore Geospatial Showcase", 46, TextAnchor.UpperLeft, FontStyle.Bold);
            Anchor(TitleText.rectTransform, Vector2.zero, Vector2.one, new Vector2(36, 0), new Vector2(-150, -60));
            StatusText = Label(top, "Status", "", 30, TextAnchor.LowerLeft, FontStyle.Normal);
            Anchor(StatusText.rectTransform, Vector2.zero, Vector2.one, new Vector2(36, 14), new Vector2(-150, -100));
            Button(top, "Debug Toggle", "i", new Vector2(1, 0.5f), new Vector2(1, 0.5f), Gray, ToggleDebug, new Vector2(-130, -55), new Vector2(-20, 55));

            BuildTabs(root, tabNames);

            // Mode description under the tabs
            var description = AutoHeightPanel(root, "Description", new Color(0, 0, 0, 0.45f), new Vector2(0, 1), -300, 24);
            descriptionText = Label(description, "Text", "", 29, TextAnchor.UpperLeft, FontStyle.Normal);
            descriptionText.color = new Color(1f, 1f, 1f, 0.9f);

            // Debug panel (toggled with the "i" button)
            debugPanel = AutoHeightPanel(root, "Debug Panel", new Color(0, 0, 0, 0.7f), new Vector2(0, 0.71f), 0, 24).gameObject;
            DebugText = Label((RectTransform)debugPanel.transform, "Debug", "", 26, TextAnchor.UpperLeft, FontStyle.Normal);
            DebugText.color = new Color(0.7f, 1f, 0.7f);
            debugPanel.SetActive(false);

            // Message in the middle
            messageText = Label(root, "Message", "", 46, TextAnchor.MiddleCenter, FontStyle.Bold);
            var outline = messageText.gameObject.AddComponent<Outline>();
            outline.effectColor = Color.black;
            outline.effectDistance = new Vector2(3, -3);
            Anchor(messageText.rectTransform, new Vector2(0, 0.5f), new Vector2(1, 0.62f), new Vector2(40, 0), new Vector2(-40, 0));

            // Info card above the action buttons
            var card = Panel(root, "Card", new Color(0, 0, 0, 0.62f));
            card.anchorMin = new Vector2(0, 0.205f);
            card.anchorMax = new Vector2(1, 0.205f);
            card.pivot = new Vector2(0.5f, 0);
            card.offsetMin = new Vector2(20, 0);
            card.offsetMax = new Vector2(-20, 0);
            var layout = card.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(30, 30, 22, 22);
            layout.childControlHeight = true;
            layout.childControlWidth = true;
            card.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            cardText = Label(card, "Text", "", 34, TextAnchor.UpperLeft, FontStyle.Normal);
            cardText.supportRichText = true;
            cardPanel = card.gameObject;
            cardPanel.SetActive(false);

            actionsRoot = new GameObject("Actions", typeof(RectTransform)).GetComponent<RectTransform>();
            actionsRoot.SetParent(root, false);
            Anchor(actionsRoot, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        }

        // ---------------- per-mode API ----------------

        public void SelectTab(int index, string description)
        {
            for (int i = 0; i < tabImages.Count; i++)
            {
                bool active = i == index;
                tabImages[i].color = active ? TabActive : TabIdle;
                tabLabels[i].color = active ? Color.black : Color.white;
            }
            descriptionText.text = description;
        }

        /// <summary>Shows the OSM map behind the HUD (Monsters map view).</summary>
        public void ShowMap(bool visible) => mapPanel.SetActive(visible);

        /// <summary>Sets the info card text (rich text allowed). Null or empty hides the card.</summary>
        public void SetCard(string text)
        {
            bool show = !string.IsNullOrEmpty(text);
            if (cardPanel.activeSelf != show) cardPanel.SetActive(show);
            if (show && cardText.text != text) cardText.text = text;
        }

        /// <summary>Replaces the bottom buttons. Up to 3 per row, max 2 rows. Returns the labels so a mode can rename them.</summary>
        public Text[] SetActions(params ActionSpec[] actions)
        {
            for (int i = actionsRoot.childCount - 1; i >= 0; i--) Destroy(actionsRoot.GetChild(i).gameObject);
            var labels = new Text[actions.Length];
            int perRow = actions.Length <= 3 ? actions.Length : (actions.Length + 1) / 2;
            for (int i = 0; i < actions.Length; i++)
            {
                int row = i / Mathf.Max(1, perRow);           // 0 = upper row when there are two rows
                int rows = (actions.Length + perRow - 1) / Mathf.Max(1, perRow);
                int indexInRow = i % perRow;
                int countInRow = Mathf.Min(perRow, actions.Length - row * perRow);
                float yMin = rows == 1 ? 0.03f : (row == 0 ? 0.115f : 0.03f);
                float yMax = yMin + 0.07f;
                const float margin = 0.03f, gap = 0.02f;
                float width = (1f - 2 * margin - gap * (countInRow - 1)) / countInRow;
                float xMin = margin + indexInRow * (width + gap);
                ActionSpec spec = actions[i];
                labels[i] = Button(actionsRoot, spec.Label, spec.Label, new Vector2(xMin, yMin), new Vector2(xMin + width, yMax),
                    spec.Color, () => spec.OnClick?.Invoke());
                labels[i].fontSize = 34;
            }
            return labels;
        }

        /// <summary>Shows a big message for a few seconds.</summary>
        public void ShowMessage(string text, float seconds = 3f)
        {
            messageText.text = text;
            messageTimer = seconds;
        }

        public void ToggleDebug() => debugPanel.SetActive(!debugPanel.activeSelf);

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
                if (messageTimer <= 0f) messageText.text = "";
            }
        }

        // ---------------- building blocks ----------------

        private void BuildTabs(RectTransform root, IReadOnlyList<string> tabNames)
        {
            var scrollGo = new GameObject("Tabs", typeof(RectTransform), typeof(Image), typeof(ScrollRect), typeof(RectMask2D));
            scrollGo.transform.SetParent(root, false);
            scrollGo.GetComponent<Image>().color = new Color(0, 0, 0, 0.5f);
            var scrollRect = (RectTransform)scrollGo.transform;
            Anchor(scrollRect, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -295), new Vector2(0, -180));

            var content = new GameObject("Content", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter))
                .GetComponent<RectTransform>();
            content.SetParent(scrollRect, false);
            content.anchorMin = new Vector2(0, 0);
            content.anchorMax = new Vector2(0, 1);
            content.pivot = new Vector2(0, 0.5f);
            content.offsetMin = Vector2.zero;
            content.offsetMax = Vector2.zero;
            var row = content.GetComponent<HorizontalLayoutGroup>();
            row.spacing = 12;
            row.padding = new RectOffset(16, 16, 10, 10);
            row.childControlWidth = true;
            row.childControlHeight = true;
            row.childForceExpandWidth = false;
            content.GetComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;

            var scroll = scrollGo.GetComponent<ScrollRect>();
            scroll.content = content;
            scroll.horizontal = true;
            scroll.vertical = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;

            for (int i = 0; i < tabNames.Count; i++)
            {
                int index = i;
                var tab = new GameObject(tabNames[i], typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
                tab.transform.SetParent(content, false);
                tab.GetComponent<LayoutElement>().preferredWidth = 250;
                var image = tab.GetComponent<Image>();
                image.color = TabIdle;
                tab.GetComponent<Button>().onClick.AddListener(() => TabSelected?.Invoke(index));
                Text label = Label((RectTransform)tab.transform, "Label", tabNames[i], 32, TextAnchor.MiddleCenter, FontStyle.Bold);
                Anchor(label.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
                tabImages.Add(image);
                tabLabels.Add(label);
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
            Anchor(attribution.rectTransform, new Vector2(0, 0.19f), new Vector2(1, 0.21f), new Vector2(20, 0), new Vector2(-20, 0));
            mapPanel.SetActive(false);
        }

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

        /// <summary>A full-width panel whose top edge sits at an anchor and whose height follows its text.</summary>
        private static RectTransform AutoHeightPanel(RectTransform parent, string name, Color color, Vector2 topAnchor, float topOffset, int padding)
        {
            RectTransform panel = Panel(parent, name, color);
            panel.anchorMin = new Vector2(0, topAnchor.y);
            panel.anchorMax = new Vector2(1, topAnchor.y);
            panel.pivot = new Vector2(0.5f, 1);
            panel.offsetMin = new Vector2(0, topOffset);
            panel.offsetMax = new Vector2(0, topOffset);
            var layout = panel.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(36, 36, padding / 2, padding / 2);
            layout.childControlHeight = true;
            layout.childControlWidth = true;
            panel.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            return panel;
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

        private Text Button(RectTransform parent, string name, string text, Vector2 anchorMin, Vector2 anchorMax, Color color, Action onClick,
            Vector2? offsetMin = null, Vector2? offsetMax = null)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = color;
            go.GetComponent<Button>().onClick.AddListener(() => onClick());
            var rect = (RectTransform)go.transform;
            Anchor(rect, anchorMin, anchorMax, offsetMin ?? Vector2.zero, offsetMax ?? Vector2.zero);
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
                    texture.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(radius - d)));
                }
            }
            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }
    }
}
