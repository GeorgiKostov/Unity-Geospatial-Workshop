using System;
using System.Collections.Generic;
using GeoMonsters.Core;
using GeoMonsters.Map;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GeoMonsters.UI
{
    /// <summary>One button in the bottom action bar of a lab.</summary>
    public struct ActionSpec
    {
        public string Label;
        public Action OnClick;
        public Color Color;

        public ActionSpec(string label, Action onClick, Color? color = null)
        {
            Label = label;
            OnClick = onClick;
            Color = color ?? Theme.Accent;
        }
    }

    /// <summary>One card on the main menu.</summary>
    public struct MenuCard
    {
        public string Title;
        public string Subtitle;
        public string Badge;
        public Action OnClick;

        public MenuCard(string title, string subtitle, string badge, Action onClick)
        {
            Title = title;
            Subtitle = subtitle;
            Badge = badge;
            OnClick = onClick;
        }
    }

    /// <summary>Colours and sizes used by the whole HUD, in one place.</summary>
    public static class Theme
    {
        public static readonly Color Panel = new Color(0.07f, 0.08f, 0.11f, 0.86f);
        public static readonly Color PanelLight = new Color(1f, 1f, 1f, 0.08f);
        public static readonly Color Text = new Color(0.96f, 0.97f, 1f);
        public static readonly Color TextDim = new Color(0.72f, 0.75f, 0.82f);
        public static readonly Color Accent = new Color(0.27f, 0.52f, 1f);
        public static readonly Color Gray = new Color(0.28f, 0.3f, 0.36f);
        public static readonly Color Red = new Color(0.92f, 0.33f, 0.33f);
        public static readonly Color Amber = new Color(0.95f, 0.69f, 0.21f);
        public static readonly Color Green = new Color(0.36f, 0.82f, 0.48f);

        public static Color ForStatus(StatusLevel level) => level switch
        {
            StatusLevel.Vps => Green,
            StatusLevel.Gps => Amber,
            StatusLevel.Problem => Red,
            _ => Gray
        };
    }

    /// <summary>
    /// The on-screen interface every lab shares, built from code (nothing to set up in the scene):
    ///
    ///   [ ‹ ]  Lab title                 [ GPS ±12 m ]   ← top bar, status chip (tap it for "Why?")
    ///          what this lab teaches
    ///   ● step one  ○ step two ...                        ← step checklist
    ///
    ///              big message                            ← ShowMessage
    ///
    ///   info card with live values                        ← SetCard
    ///   [ BUTTON ] [ BUTTON ] [ BUTTON ]                  ← SetActions
    /// </summary>
    public class LabHud : MonoBehaviour
    {
        public SlippyMapView Map { get; private set; }
        public RectTransform PlayerMarker { get; private set; }
        public RawImage Overlay { get; private set; }
        public Sprite CircleSprite { get; private set; }
        public bool WhyVisible => whyPanel.activeSelf;

        /// <summary>The back button in the top bar was pressed.</summary>
        public event Action BackPressed;

        private Font font;
        private Sprite rounded;
        private RectTransform root;
        private Text titleText, goalText, chipText, cardText, messageText, whyText;
        private Image chipImage;
        private GameObject backButton, mapPanel, cardPanel, stepsPanel, whyPanel, menuPanel;
        private RectTransform actionsRoot, menuContent, topBar;
        private readonly List<Text> stepTexts = new List<Text>();
        private readonly List<string> steps = new List<string>();
        private float messageTimer;

        // ---------------- API for labs ----------------

        /// <summary>Sets the title bar. Called by Lab when a lab opens.</summary>
        public void ShowLab(string title, string goal, bool showBack)
        {
            titleText.text = title;
            goalText.text = goal;
            backButton.SetActive(showBack);
        }

        /// <summary>The coloured chip top-right: where the location comes from and how accurate it is.</summary>
        public void SetStatus(LocationStatus status)
        {
            if (chipText.text != status.Text) chipText.text = status.Text;
            chipImage.color = Theme.ForStatus(status.Level);
            chipText.color = status.Level == StatusLevel.Waiting || status.Level == StatusLevel.Problem ? Color.white : Color.black;
        }

        public void SetWhyText(string text) => whyText.text = text;

        /// <summary>Shows a checklist of steps under the title. Tick them off with CompleteStep.</summary>
        public void SetSteps(params string[] stepLines)
        {
            steps.Clear();
            steps.AddRange(stepLines);
            foreach (Text t in stepTexts) Destroy(t.gameObject);
            stepTexts.Clear();
            foreach (string line in stepLines) stepTexts.Add(Label((RectTransform)stepsPanel.transform, "Step", "", 32, TextAnchor.UpperLeft, FontStyle.Normal));
            for (int i = 0; i < steps.Count; i++) CompleteStep(i, false);
            stepsPanel.SetActive(steps.Count > 0 && !whyPanel.activeSelf);
        }

        /// <summary>Ticks a step (0 = first). Done steps turn green.</summary>
        public void CompleteStep(int index, bool done = true)
        {
            if (index < 0 || index >= stepTexts.Count) return;
            string text = done ? $"<color=#5BD17A>●  {steps[index]}</color>" : $"<color=#B8BFD1>○  {steps[index]}</color>";
            if (stepTexts[index].text != text) stepTexts[index].text = text;
        }

        /// <summary>Sets the info card text above the buttons (rich text allowed). Null or empty hides it.</summary>
        public void SetCard(string text)
        {
            bool show = !string.IsNullOrEmpty(text);
            if (cardPanel.activeSelf != show) cardPanel.SetActive(show);
            if (show && cardText.text != text) cardText.text = text;
        }

        /// <summary>Replaces the bottom buttons (up to 3 per row, 2 rows). Returns the labels so a lab can rename them.</summary>
        public Text[] SetActions(params ActionSpec[] actions)
        {
            for (int i = actionsRoot.childCount - 1; i >= 0; i--) Destroy(actionsRoot.GetChild(i).gameObject);
            var labels = new Text[actions.Length];
            int perRow = actions.Length <= 3 ? Mathf.Max(1, actions.Length) : (actions.Length + 1) / 2;
            int rows = (actions.Length + perRow - 1) / perRow;
            for (int i = 0; i < actions.Length; i++)
            {
                int row = i / perRow;
                int indexInRow = i % perRow;
                int countInRow = Mathf.Min(perRow, actions.Length - row * perRow);
                float yMin = rows == 1 ? 0.025f : (row == 0 ? 0.1f : 0.025f);
                const float margin = 0.03f, gap = 0.02f;
                float width = (1f - 2 * margin - gap * (countInRow - 1)) / countInRow;
                float xMin = margin + indexInRow * (width + gap);
                ActionSpec spec = actions[i];
                labels[i] = Button(actionsRoot, spec.Label, spec.Label, new Vector2(xMin, yMin), new Vector2(xMin + width, yMin + 0.062f),
                    spec.Color, () => spec.OnClick?.Invoke());
            }
            return labels;
        }

        /// <summary>Shows a big message in the middle of the screen for a few seconds.</summary>
        public void ShowMessage(string text, float seconds = 3f)
        {
            messageText.text = text;
            messageTimer = seconds;
        }

        /// <summary>Shows the OpenStreetMap map behind the HUD.</summary>
        public void ShowMap(bool visible) => mapPanel.SetActive(visible);

        /// <summary>Creates a round marker with a name on the map. Position it with Map.ToMapPosition.</summary>
        public RectTransform CreateMapMarker(string label, Color color)
        {
            var marker = new GameObject($"Marker {label}", typeof(RectTransform), typeof(Image));
            marker.transform.SetParent(Map.MarkerContainer, false);
            var image = marker.GetComponent<Image>();
            image.sprite = CircleSprite;
            image.color = color;
            image.raycastTarget = false;
            var rect = (RectTransform)marker.transform;
            rect.sizeDelta = new Vector2(64, 64);
            Text text = Label(rect, "Label", label, 30, TextAnchor.UpperCenter, FontStyle.Bold);
            text.color = new Color(0.1f, 0.1f, 0.12f);
            Anchor(text.rectTransform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(-200, -56), new Vector2(200, 0));
            return rect;
        }

        /// <summary>Fills the main menu with cards (used by the Menu scene).</summary>
        public void ShowMenu(IEnumerable<MenuCard> cards)
        {
            for (int i = menuContent.childCount - 1; i >= 0; i--) Destroy(menuContent.GetChild(i).gameObject);
            foreach (MenuCard card in cards) AddMenuCard(card);
            menuPanel.SetActive(true);
            // The menu covers everything a lab could show; only the top bar (status chip) and "Why?" sit above it
            menuPanel.transform.SetAsLastSibling();
            topBar.SetAsLastSibling();
            whyPanel.transform.SetAsLastSibling();
        }

        /// <summary>Clears everything a lab put on screen. Called by GeoCore before the next scene loads.</summary>
        public void ResetForNextLab()
        {
            ShowMap(false);
            SetCard(null);
            SetActions();
            SetSteps();
            Overlay.gameObject.SetActive(false);
            menuPanel.SetActive(false);
            whyPanel.SetActive(false);
            messageText.text = "";
            if (Map != null) foreach (Transform marker in Map.MarkerContainer) Destroy(marker.gameObject);
        }

        private void Update()
        {
            if (messageTimer <= 0f) return;
            messageTimer -= Time.deltaTime;
            if (messageTimer <= 0f) messageText.text = "";
        }

        // ---------------- building the HUD ----------------

        /// <summary>Creates the canvas and every widget. Called once by GeoCore.</summary>
        public void Build()
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            CircleSprite = CreateRoundedSprite(64, 32);
            rounded = CreateRoundedSprite(64, 22);
            EnsureEventSystem();

            var canvasGo = new GameObject("HUD Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);
            canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;
            root = (RectTransform)canvasGo.transform;

            // Full-screen image for Scene Semantics, then the map, both behind everything else
            Overlay = new GameObject("Overlay", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
            Overlay.transform.SetParent(root, false);
            Overlay.raycastTarget = false;
            Anchor(Overlay.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            Overlay.gameObject.SetActive(false);
            BuildMapPanel();
            BuildMenuPanel();
            BuildTopBar();

            // Step checklist and the "Why?" sheet share the space under the top bar
            stepsPanel = AutoHeightPanel("Steps", -232).gameObject;
            stepsPanel.SetActive(false);
            whyPanel = AutoHeightPanel("Why", -232).gameObject;
            whyText = Label((RectTransform)whyPanel.transform, "Text", "", 30, TextAnchor.UpperLeft, FontStyle.Normal);
            whyPanel.SetActive(false);

            messageText = Label(root, "Message", "", 48, TextAnchor.MiddleCenter, FontStyle.Bold);
            var shadow = messageText.gameObject.AddComponent<Outline>();
            shadow.effectColor = new Color(0, 0, 0, 0.8f);
            shadow.effectDistance = new Vector2(3, -3);
            Anchor(messageText.rectTransform, new Vector2(0, 0.48f), new Vector2(1, 0.6f), new Vector2(48, 0), new Vector2(-48, 0));

            // Info card, sitting on top of the buttons
            var card = RoundedPanel(root, "Card", Theme.Panel);
            card.anchorMin = new Vector2(0, 0.185f);
            card.anchorMax = new Vector2(1, 0.185f);
            card.pivot = new Vector2(0.5f, 0);
            card.offsetMin = new Vector2(32, 0);
            card.offsetMax = new Vector2(-32, 0);
            AddVerticalLayout(card.gameObject, 32, 24);
            cardText = Label(card, "Text", "", 34, TextAnchor.UpperLeft, FontStyle.Normal);
            cardPanel = card.gameObject;
            cardPanel.SetActive(false);

            actionsRoot = new GameObject("Actions", typeof(RectTransform)).GetComponent<RectTransform>();
            actionsRoot.SetParent(root, false);
            Anchor(actionsRoot, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        }

        private void BuildTopBar()
        {
            var bar = Panel(root, "Top Bar", Theme.Panel);
            topBar = bar;
            Anchor(bar, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -212), Vector2.zero);

            Text back = Button(bar, "Back", "‹", new Vector2(0, 1), new Vector2(0, 1), Theme.PanelLight, () => BackPressed?.Invoke(),
                new Vector2(24, -132), new Vector2(136, -28));
            back.fontSize = 64;
            backButton = back.transform.parent.gameObject;

            titleText = Label(bar, "Title", "", 50, TextAnchor.MiddleLeft, FontStyle.Bold);
            Anchor(titleText.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(160, -132), new Vector2(-400, -28));
            goalText = Label(bar, "Goal", "", 30, TextAnchor.UpperLeft, FontStyle.Normal);
            goalText.color = Theme.TextDim;
            Anchor(goalText.rectTransform, new Vector2(0, 0), new Vector2(1, 0), new Vector2(32, 10), new Vector2(-32, 76));

            // Status chip: tap it to see what is (not) working
            var chip = new GameObject("Status Chip", typeof(RectTransform), typeof(Image), typeof(Button));
            chip.transform.SetParent(bar, false);
            chipImage = chip.GetComponent<Image>();
            chipImage.sprite = CircleSprite;
            chipImage.type = Image.Type.Sliced;
            chip.GetComponent<Button>().onClick.AddListener(ToggleWhy);
            Anchor((RectTransform)chip.transform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-380, -116), new Vector2(-24, -44));
            chipText = Label((RectTransform)chip.transform, "Text", "", 30, TextAnchor.MiddleCenter, FontStyle.Bold);
            Anchor(chipText.rectTransform, Vector2.zero, Vector2.one, new Vector2(12, 0), new Vector2(-12, 0));
        }

        private void ToggleWhy()
        {
            whyPanel.SetActive(!whyPanel.activeSelf);
            stepsPanel.SetActive(!whyPanel.activeSelf && steps.Count > 0);
        }

        private void BuildMapPanel()
        {
            var panel = Panel(root, "Map Panel", new Color(0.86f, 0.88f, 0.84f, 1f));
            Anchor(panel, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            panel.gameObject.AddComponent<RectMask2D>();
            mapPanel = panel.gameObject;

            var tiles = new GameObject("Tiles", typeof(RectTransform)).GetComponent<RectTransform>();
            tiles.SetParent(panel, false);
            var markers = new GameObject("Markers", typeof(RectTransform)).GetComponent<RectTransform>();
            markers.SetParent(panel, false);
            Map = panel.gameObject.AddComponent<SlippyMapView>();
            Map.Initialize(tiles, markers);

            // You: a blue dot with a heading needle
            var player = new GameObject("Player Marker", typeof(RectTransform), typeof(Image));
            player.transform.SetParent(panel, false);
            var playerImage = player.GetComponent<Image>();
            playerImage.sprite = CircleSprite;
            playerImage.color = Theme.Accent;
            PlayerMarker = (RectTransform)player.transform;
            PlayerMarker.sizeDelta = new Vector2(52, 52);
            var needle = new GameObject("Heading", typeof(RectTransform), typeof(Image));
            needle.transform.SetParent(PlayerMarker, false);
            ((RectTransform)needle.transform).sizeDelta = new Vector2(14, 56);
            ((RectTransform)needle.transform).anchoredPosition = new Vector2(0, 46);
            needle.GetComponent<Image>().color = Theme.Accent;

            Text zoomIn = Button(panel, "Zoom In", "+", new Vector2(0.84f, 0.6f), new Vector2(0.96f, 0.665f), Color.white, () => Map.ChangeZoom(1));
            Text zoomOut = Button(panel, "Zoom Out", "–", new Vector2(0.84f, 0.525f), new Vector2(0.96f, 0.59f), Color.white, () => Map.ChangeZoom(-1));
            zoomIn.color = zoomOut.color = Color.black;
            Text attribution = Label(panel, "Attribution", "© OpenStreetMap contributors", 24, TextAnchor.LowerRight, FontStyle.Normal);
            attribution.color = new Color(0.15f, 0.15f, 0.15f);
            Anchor(attribution.rectTransform, new Vector2(0, 0.165f), new Vector2(1, 0.18f), new Vector2(24, 0), new Vector2(-24, 0));
            mapPanel.SetActive(false);
        }

        private void BuildMenuPanel()
        {
            var scrollGo = new GameObject("Menu", typeof(RectTransform), typeof(ScrollRect), typeof(RectMask2D), typeof(Image));
            scrollGo.transform.SetParent(root, false);
            scrollGo.GetComponent<Image>().color = new Color(0.04f, 0.05f, 0.07f, 1f);
            var scrollRect = (RectTransform)scrollGo.transform;
            Anchor(scrollRect, Vector2.zero, Vector2.one, Vector2.zero, new Vector2(0, -212));
            menuContent = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter)).GetComponent<RectTransform>();
            menuContent.SetParent(scrollRect, false);
            menuContent.anchorMin = new Vector2(0, 1);
            menuContent.anchorMax = new Vector2(1, 1);
            menuContent.pivot = new Vector2(0.5f, 1);
            var layout = menuContent.GetComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(32, 32, 32, 64);
            layout.spacing = 24;
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandHeight = false;
            menuContent.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var scroll = scrollGo.GetComponent<ScrollRect>();
            scroll.content = menuContent;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            menuPanel = scrollGo;
            menuPanel.SetActive(false);
        }

        private void AddMenuCard(MenuCard card)
        {
            var go = new GameObject(card.Title, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(menuContent, false);
            var image = go.GetComponent<Image>();
            image.sprite = rounded;
            image.type = Image.Type.Sliced;
            image.color = new Color(0.12f, 0.14f, 0.19f, 1f);
            go.GetComponent<Button>().onClick.AddListener(() => card.OnClick?.Invoke());
            AddVerticalLayout(go, 36, 28);
            Text title = Label((RectTransform)go.transform, "Title", card.Title, 44, TextAnchor.UpperLeft, FontStyle.Bold);
            if (!string.IsNullOrEmpty(card.Badge)) title.text += $"   <size=28><color=#F2B035>{card.Badge}</color></size>";
            Text subtitle = Label((RectTransform)go.transform, "Subtitle", card.Subtitle, 30, TextAnchor.UpperLeft, FontStyle.Normal);
            subtitle.color = Theme.TextDim;
        }

        // ---------------- small building blocks ----------------

        private RectTransform AutoHeightPanel(string name, float top)
        {
            RectTransform panel = RoundedPanel(root, name, Theme.Panel);
            panel.anchorMin = new Vector2(0, 1);
            panel.anchorMax = new Vector2(1, 1);
            panel.pivot = new Vector2(0.5f, 1);
            panel.offsetMin = new Vector2(32, top);
            panel.offsetMax = new Vector2(-32, top);
            AddVerticalLayout(panel.gameObject, 32, 22);
            return panel;
        }

        private static void AddVerticalLayout(GameObject go, int horizontal, int vertical)
        {
            var layout = go.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(horizontal, horizontal, vertical, vertical);
            layout.spacing = 10;
            layout.childControlHeight = layout.childControlWidth = true;
            layout.childForceExpandHeight = false;
            go.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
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

        private RectTransform RoundedPanel(RectTransform parent, string name, Color color)
        {
            RectTransform panel = Panel(parent, name, color);
            var image = panel.GetComponent<Image>();
            image.sprite = rounded;
            image.type = Image.Type.Sliced;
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
            label.color = Theme.Text;
            label.supportRichText = true;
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
            var image = go.GetComponent<Image>();
            image.sprite = rounded;
            image.type = Image.Type.Sliced;
            image.color = color;
            go.GetComponent<Button>().onClick.AddListener(() => onClick());
            var rect = (RectTransform)go.transform;
            Anchor(rect, anchorMin, anchorMax, offsetMin ?? Vector2.zero, offsetMax ?? Vector2.zero);
            Text label = Label(rect, "Label", text, 34, TextAnchor.MiddleCenter, FontStyle.Bold);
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

        private static void EnsureEventSystem()
        {
            if (EventSystem.current != null) return;
            var go = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            DontDestroyOnLoad(go);
        }

        /// <summary>A white rounded rectangle (a circle when radius = size / 2) for 9-sliced panels and buttons.</summary>
        private static Sprite CreateRoundedSprite(int size, int radius)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    // distance from the nearest corner circle centre (0 inside the straight parts)
                    float cx = Mathf.Clamp(x + 0.5f, radius, size - radius);
                    float cy = Mathf.Clamp(y + 0.5f, radius, size - radius);
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(cx, cy));
                    texture.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(radius - d)));
                }
            }
            texture.Apply();
            var border = new Vector4(radius, radius, radius, radius);
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect, border);
        }
    }
}
