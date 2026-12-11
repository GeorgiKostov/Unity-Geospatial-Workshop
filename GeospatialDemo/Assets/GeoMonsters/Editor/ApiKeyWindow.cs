using System;
using System.Text.RegularExpressions;
using Google.XR.ARCoreExtensions;
using Google.XR.ARCoreExtensions.Internal;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

// The ARCore API key, kept out of git. Three parts in this file:
//   GeoMonstersApiKey          where the key is stored, and putting it in / taking it out of the settings
//   GeoMonstersApiKeyBuildHook runs before every Android build
//   ApiKeyWindow               the "Geo Monsters > 0. Set API key" window

namespace GeoMonsters.EditorTools
{
    /// <summary>
    /// The key is saved in Unity's EditorPrefs: for your user account on this computer, outside the project
    /// folder, so it can't be committed. ARCore Extensions only reads it from
    /// ProjectSettings/ARCoreExtensionsProjectSettings.json, a file that IS in git. So every Android build
    /// copies the key into that file, and the file is blanked again after the build and whenever Unity opens
    /// (in case Unity crashed or was closed during a build).
    ///
    /// The environment variable GEOMONSTERS_ARCORE_API_KEY still works and wins if it is set (handy on a build server).
    /// </summary>
    public static class GeoMonstersApiKey
    {
        public const string EnvironmentVariable = "GEOMONSTERS_ARCORE_API_KEY";
        private const string PrefsKey = "GeoMonsters.ArcoreApiKey";

        public static string Saved
        {
            get => EditorPrefs.GetString(PrefsKey, "");
            set
            {
                string key = Clean(value);
                if (key == "") EditorPrefs.DeleteKey(PrefsKey);
                else EditorPrefs.SetString(PrefsKey, key);
            }
        }

        public static string FromEnvironment
        {
            get
            {
                string key = Environment.GetEnvironmentVariable(EnvironmentVariable);
                // Unity Hub may have started before the variable was set: on Windows read the stored user variables too.
                if (string.IsNullOrEmpty(key) && Application.platform == RuntimePlatform.WindowsEditor)
                    key = Environment.GetEnvironmentVariable(EnvironmentVariable, EnvironmentVariableTarget.User);
                return Clean(key);
            }
        }

        /// <summary>The key the next build will use, or "" if there is none.</summary>
        public static string Current => FromEnvironment != "" ? FromEnvironment : Saved;

        /// <summary>Google API keys look like "AIza" plus 35 letters, digits, - or _.</summary>
        public static bool LooksValid(string key) => Regex.IsMatch(key, @"^AIza[\w-]{35}$");

        /// <summary>Copy the key into the ARCore Extensions settings, just before a build.</summary>
        public static void PutIntoSettings()
        {
            ARCoreExtensionsProjectSettings settings = ARCoreExtensionsProjectSettings.Instance;
            settings.AndroidAuthenticationStrategySetting = AndroidAuthenticationStrategy.ApiKey;
            settings.AndroidCloudServicesApiKey = Current;
            settings.Save();
            if (Current == "")
                Debug.LogWarning("[GeoMonsters] No ARCore API key: the app will run on GPS only. " +
                                 "Set one with Geo Monsters > 0. Set API key.");
        }

        /// <summary>Blank the key in the settings file again, so git never sees it.</summary>
        public static void TakeOutOfSettings()
        {
            ARCoreExtensionsProjectSettings settings = ARCoreExtensionsProjectSettings.Instance;
            if (string.IsNullOrEmpty(settings.AndroidCloudServicesApiKey)) return;
            settings.AndroidCloudServicesApiKey = "";
            settings.Save();
        }

        /// <summary>
        /// Runs every time Unity opens or recompiles. Cleans up after a crashed build, and moves a key
        /// that someone typed into Project Settings > ARCore Extensions into the safe place.
        /// </summary>
        [InitializeOnLoadMethod]
        private static void CleanUpOnLoad()
        {
            if (BuildPipeline.isBuildingPlayer) return; // never during a build: the build needs the key
            string inFile = Clean(ARCoreExtensionsProjectSettings.Instance.AndroidCloudServicesApiKey);
            if (inFile == "") return;
            if (Current == "")
            {
                Saved = inFile;
                Debug.Log("[GeoMonsters] Moved your ARCore API key out of the project settings (which are in git) " +
                          "into Geo Monsters > 0. Set API key. Builds still use it.");
            }
            TakeOutOfSettings();
        }

        /// <summary>"…a1B2": enough to recognise a key without showing it.</summary>
        public static string Hint(string key) => key.Length > 4 ? "…" + key.Substring(key.Length - 4) : "set";

        /// <summary>Removes spaces, line breaks and quotes that come along when you paste.</summary>
        private static string Clean(string key) => (key ?? "").Trim().Trim('"', '\'').Trim();
    }

    /// <summary>
    /// Runs before every Android build, also File > Build Profiles > Build And Run. The key goes in here and
    /// is taken out once the build has finished. ARCore writes it into the AndroidManifest in a later step
    /// (after the Gradle files are generated), so it must stay in the settings for the whole build.
    /// </summary>
    public class GeoMonstersApiKeyBuildHook : IPreprocessBuildWithReport
    {
        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.Android) return;
            GeoMonstersApiKey.PutIntoSettings();
            // delayCall runs on the first editor update after the build (CleanUpOnLoad covers a crash)
            EditorApplication.delayCall += GeoMonstersApiKey.TakeOutOfSettings;
        }
    }

    /// <summary>Geo Monsters > 0. Set API key: paste the key once per computer.</summary>
    public class ApiKeyWindow : EditorWindow
    {
        private string input = "";

        [MenuItem("Geo Monsters/0. Set API key…", priority = 0)]
        public static void Open()
        {
            var window = GetWindow<ApiKeyWindow>(true, "ARCore API key");
            window.minSize = window.maxSize = new Vector2(480, 250);
        }

        private void OnGUI()
        {
            GUILayout.Space(8);
            EditorGUILayout.LabelField("Paste the ARCore API key your lecturer gave you.", EditorStyles.wordWrappedLabel);
            EditorGUILayout.LabelField("It is saved for your user account on this computer, never in the project, so it can't " +
                                       "end up on GitHub. On a shared computer, press Remove when you are done.",
                EditorStyles.wordWrappedMiniLabel);
            GUILayout.Space(8);

            input = EditorGUILayout.PasswordField("API key", input);
            using (new EditorGUILayout.HorizontalScope())
            {
                GUI.enabled = !string.IsNullOrWhiteSpace(input);
                if (GUILayout.Button("Save"))
                {
                    GeoMonstersApiKey.Saved = input;
                    input = "";
                    GUI.FocusControl(null);
                    Debug.Log("[GeoMonsters] API key saved. Every Android build now uses it.");
                }
                GUI.enabled = GeoMonstersApiKey.Saved != "";
                if (GUILayout.Button("Remove")) GeoMonstersApiKey.Saved = "";
                GUI.enabled = true;
            }

            GUILayout.Space(10);
            string env = GeoMonstersApiKey.FromEnvironment, saved = GeoMonstersApiKey.Saved;
            if (env != "")
                EditorGUILayout.HelpBox($"Using the key from the environment variable {GeoMonstersApiKey.EnvironmentVariable} " +
                                        $"({GeoMonstersApiKey.Hint(env)}). A key saved here is ignored while it is set.", MessageType.Info);
            else if (saved == "")
                EditorGUILayout.HelpBox("No key yet. Without one the app still runs, but only with GPS (no VPS).", MessageType.Warning);
            else if (!GeoMonstersApiKey.LooksValid(saved))
                EditorGUILayout.HelpBox($"Saved, but this doesn't look like a Google API key ({GeoMonstersApiKey.Hint(saved)}). " +
                                        "They start with AIza and are 39 characters long. Check you copied all of it.", MessageType.Warning);
            else
                EditorGUILayout.HelpBox($"Key saved ({GeoMonstersApiKey.Hint(saved)}). Now build with Geo Monsters > 3. Build APK.", MessageType.Info);
        }
    }
}
