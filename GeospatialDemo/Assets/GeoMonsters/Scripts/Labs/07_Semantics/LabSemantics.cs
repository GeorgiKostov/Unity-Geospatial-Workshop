using System.Collections.Generic;
using System.Linq;
using System.Text;
using GeoMonsters.Core;
using GeoMonsters.UI;
using Google.XR.ARCoreExtensions;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

namespace GeoMonsters.Labs
{
    /// <summary>
    /// LAB 7: SCENE SEMANTICS
    /// An on-device ML model labels every camera pixel as sky, building, tree, road,
    /// sidewalk, person, car, water and so on. The lab colours the camera image by label and lists what the
    /// camera sees. Outdoors only, on supported phones. It is switched on only while this lab is open,
    /// because it costs battery.
    ///
    /// Key APIs:
    /// - ARSemanticManager.IsSemanticModeSupported: can this phone do it?
    /// - ARCoreExtensionsConfig.SemanticMode: switches the model on and off
    /// - ARSemanticManager.TryGetSemanticTexture: an image with one label id per pixel
    /// - ARSemanticManager.GetSemanticLabelFraction: how much of the image (0..1) has a given label
    ///
    /// Try this:
    /// 1) Show "Look up!" with Hud.ShowMessage when the sky covers more than half the image.
    /// 2) Only allow monsters to spawn while at least 10 % of the image is Sidewalk.
    /// 3) Change a label colour: the bars use the Colors table below, the overlay uses Shaders/SemanticOverlay.shader.
    ///
    /// Docs: https://developers.google.com/ar/develop/unity-arf/scene-semantics
    /// </summary>
    public class LabSemantics : Lab
    {
        // Colour per label for the bars on the card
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
        private bool overlayOn = true, flipY;
        private Text overlayButton;

        public override string Title => "Scene Semantics";
        public override string Goal => "Let an ML model label every pixel: sky, building, road, tree...";

        protected override void OnLabStart()
        {
            Hud.SetSteps("Wait for the support check", "Point the camera at a street outside",
                "Get sky, building and road in one view", "Turn the overlay off and on");
            overlayMaterial = new Material(Core.SemanticOverlayMaterial); // our own copy, so we can change it freely
            overlayButton = Hud.SetActions(
                new ActionSpec("OVERLAY: ON", ToggleOverlay),
                new ActionSpec("FLIP", ToggleFlip, Theme.Gray))[0];
            if (Core.CameraManager != null) Core.CameraManager.frameReceived += OnFrame;
        }

        protected override void OnLabEnd()
        {
            Core.Config.SemanticMode = SemanticMode.Disabled; // stop the ML model: it costs battery
            if (Core.CameraManager != null) Core.CameraManager.frameReceived -= OnFrame;
            Hud.Overlay.gameObject.SetActive(false);
            Hud.Overlay.texture = null;
            Hud.Overlay.material = null;
            Destroy(overlayMaterial);
        }

        /// <summary>
        /// Every camera frame comes with a display matrix that rotates and flips the camera image to fit the screen.
        /// The label image has the same layout as the camera image, so the overlay shader reuses that matrix.
        /// </summary>
        private void OnFrame(ARCameraFrameEventArgs args)
        {
            if (args.displayMatrix.HasValue) overlayMaterial.SetMatrix("_DisplayTransform", args.displayMatrix.Value);
        }

        protected override void OnLabUpdate()
        {
            if (support != FeatureSupported.Supported)
            {
                // The answer is "Unknown" until the AR session runs, so keep asking every frame
                support = Core.SemanticManager.IsSemanticModeSupported(SemanticMode.Enabled);
                if (support == FeatureSupported.Supported)
                {
                    Core.Config.SemanticMode = SemanticMode.Enabled; // ARCore Extensions applies config changes on the next frame
                    Hud.CompleteStep(0);
                }
                Hud.SetCard(support == FeatureSupported.Unsupported
                    ? "<color=#EB5454>This phone does not support Scene Semantics.</color>\nSee developers.google.com/ar/devices (\"Scene Semantics\" column)."
                    : Application.isEditor ? "Scene Semantics runs only on a phone, not in the Unity editor."
                    : "Checking whether this phone supports Scene Semantics...");
                return;
            }

            // The label image: each pixel holds a label id (sky, building...). The overlay shader turns ids into colours.
            // Until the first one arrives, ARCore has no fractions either, so wait (asking anyway only logs errors).
            if (!Core.SemanticManager.TryGetSemanticTexture(ref labels))
            {
                Hud.SetCard("Waiting for the first labelled image... keep the camera on an outdoor scene.");
                return;
            }
            {
                labels.filterMode = FilterMode.Point; // label ids must never be blended between pixels
                overlayMaterial.mainTexture = labels;
                Hud.Overlay.texture = labels;
                Hud.Overlay.material = overlayMaterial;
                Hud.Overlay.gameObject.SetActive(overlayOn);
            }

            if (Sees(SemanticLabel.Sky) && Sees(SemanticLabel.Building) && Sees(SemanticLabel.Road)) Hud.CompleteStep(2);
            Hud.SetCard(FractionsText());
        }

        private bool Sees(SemanticLabel label) => Core.SemanticManager.GetSemanticLabelFraction(label) > 0.02f;

        /// <summary>A small bar chart of the six most common labels in the current image.</summary>
        private string FractionsText()
        {
            var fractions = Colors.Keys
                .Select(label => (label, value: Core.SemanticManager.GetSemanticLabelFraction(label)))
                .Where(f => f.value > 0.005f)
                .OrderByDescending(f => f.value)
                .Take(6)
                .ToList();
            if (fractions.Count == 0) return "Nothing labelled yet: point the camera at a street scene outdoors.";
            Hud.CompleteStep(1);

            var sb = new StringBuilder("What the camera sees:\n");
            foreach (var (label, value) in fractions)
            {
                int bars = Mathf.Max(1, Mathf.RoundToInt(value * 20));
                sb.AppendLine($"<color={Colors[label]}>{new string('█', bars)}</color> {label} {value * 100:F0}%");
            }
            return sb.ToString().TrimEnd();
        }

        private void ToggleOverlay()
        {
            overlayOn = !overlayOn;
            overlayButton.text = overlayOn ? "OVERLAY: ON" : "OVERLAY: OFF";
            Hud.Overlay.gameObject.SetActive(overlayOn && labels != null);
            if (overlayOn) Hud.CompleteStep(3); // it starts on, so this is "off and on again"
        }

        /// <summary>If the colours appear upside down on your phone, flip the label image.</summary>
        private void ToggleFlip()
        {
            flipY = !flipY;
            overlayMaterial.SetFloat("_FlipY", flipY ? 1 : 0);
        }
    }
}
