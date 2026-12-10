using System.Collections.Generic;
using System.Linq;
using System.Text;
using GeoMonsters.UI;
using Google.XR.ARCoreExtensions;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

namespace GeoMonsters.Showcase
{
    /// <summary>
    /// Scene Semantics (ARSemanticManager): an ML model labels every camera pixel
    /// (sky, building, tree, road, person ...). Works outdoors, needs a supported phone.
    /// Turned on only while this tab is open, because it costs battery.
    /// </summary>
    public class SemanticsMode : DemoMode
    {
        private static readonly Dictionary<SemanticLabel, string> Colors = new Dictionary<SemanticLabel, string>
        {
            { SemanticLabel.Sky, "#7ec8ff" }, { SemanticLabel.Building, "#ff8a3d" }, { SemanticLabel.Tree, "#3dbe4b" },
            { SemanticLabel.Road, "#a0a0a0" }, { SemanticLabel.Sidewalk, "#e8d27a" }, { SemanticLabel.Terrain, "#8b5a2b" },
            { SemanticLabel.Structure, "#c77dff" }, { SemanticLabel.Object, "#ffeb3b" }, { SemanticLabel.Vehicle, "#ff3d3d" },
            { SemanticLabel.Person, "#ff6fd8" }, { SemanticLabel.Water, "#1e5bff" },
        };

        private Texture2D labels;
        private Material overlayMaterial;
        private FeatureSupported support = FeatureSupported.Unknown;
        private bool overlayOn = true;
        private bool flipY;
        private bool active;
        private Text overlayButton;

        public override string TabName => "SEMANTICS";

        public override string Description =>
            "Scene Semantics: an on-device ML model labels every camera pixel as sky, building, tree, road, sidewalk, person, car, water... " +
            "Outdoor scenes only, and only on supported phones. Use it to spawn birds in the sky or monsters only on sidewalks.";

        public override void Init(ShowcaseContext context)
        {
            base.Init(context);
            overlayMaterial = new Material(context.SemanticOverlayMaterial);
        }

        public override void Enter()
        {
            Text[] buttons = UI.SetActions(
                new ActionSpec(overlayOn ? "OVERLAY: ON" : "OVERLAY: OFF", ToggleOverlay),
                new ActionSpec("FLIP", () =>
                {
                    flipY = !flipY;
                    overlayMaterial.SetFloat("_FlipY", flipY ? 1 : 0);
                }, ShowcaseUI.Gray));
            overlayButton = buttons[0];
            active = true;
            if (Ctx.CameraManager != null) Ctx.CameraManager.frameReceived += OnFrame;
        }

        public override void Exit()
        {
            active = false;
            Ctx.Config.SemanticMode = SemanticMode.Disabled;
            UI.Overlay.gameObject.SetActive(false);
            if (Ctx.CameraManager != null) Ctx.CameraManager.frameReceived -= OnFrame;
        }

        /// <summary>The display matrix rotates/flips camera UVs to the screen; we reuse it for the label image.</summary>
        private void OnFrame(ARCameraFrameEventArgs args)
        {
            if (args.displayMatrix.HasValue) overlayMaterial.SetMatrix("_DisplayTransform", args.displayMatrix.Value);
        }

        public override void Tick()
        {
            if (!active) return;
            if (support != FeatureSupported.Supported)
            {
                // Support is "Unknown" until the AR session runs, so keep asking.
                support = Ctx.SemanticManager.IsSemanticModeSupported(SemanticMode.Enabled);
                if (support == FeatureSupported.Supported) Ctx.Config.SemanticMode = SemanticMode.Enabled;
                UI.SetCard(support == FeatureSupported.Unsupported
                    ? "<color=#ff6b6b>This phone does not support Scene Semantics.</color>\nSee developers.google.com/ar/devices (\"Scene Semantics\" column)."
                    : "Checking whether this phone supports Scene Semantics...");
                return;
            }

            if (Ctx.SemanticManager.TryGetSemanticTexture(ref labels))
            {
                labels.filterMode = FilterMode.Point; // labels are ids, never blend them
                overlayMaterial.mainTexture = labels;
                UI.Overlay.texture = labels;
                UI.Overlay.material = overlayMaterial;
                UI.Overlay.gameObject.SetActive(overlayOn);
            }
            UI.SetCard(FractionsText());
        }

        private string FractionsText()
        {
            var fractions = Colors.Keys
                .Select(label => (label, value: Ctx.SemanticManager.GetSemanticLabelFraction(label)))
                .Where(f => f.value > 0.005f)
                .OrderByDescending(f => f.value)
                .Take(6)
                .ToList();
            if (fractions.Count == 0) return "Point the camera at a street scene outdoors.";

            var sb = new StringBuilder("What the camera sees:\n");
            foreach (var (label, value) in fractions)
            {
                int bars = Mathf.RoundToInt(value * 20);
                sb.AppendLine($"<color={Colors[label]}>{new string('█', Mathf.Max(1, bars))}</color> {label} {value * 100:F0}%");
            }
            return sb.ToString().TrimEnd();
        }

        private void ToggleOverlay()
        {
            overlayOn = !overlayOn;
            overlayButton.text = overlayOn ? "OVERLAY: ON" : "OVERLAY: OFF";
            UI.Overlay.gameObject.SetActive(overlayOn && labels != null);
        }

        public override string DebugInfo =>
            $"Semantics support: {support}, texture: {(labels != null ? $"{labels.width}x{labels.height}" : "none")}";
    }
}
