using System;
using System.IO;
using GeoMonsters.Game;
using GeoMonsters.Geo;
using GeoMonsters.UI;
using Google.XR.ARCoreExtensions;
using Google.XR.ARCoreExtensions.Internal;
using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.Rendering;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.Management;

namespace GeoMonsters.EditorTools
{
    /// <summary>
    /// One-click project setup and build. Every step here is also described by hand in
    /// Course/2026-geospatial-setup-guide.md, so students can see what each setting does.
    /// Batch mode: Unity -batchmode -projectPath . -buildTarget Android -executeMethod GeoMonsters.EditorTools.GeoMonstersSetup.SetupAndBuild -quit
    /// </summary>
    public static class GeoMonstersSetup
    {
        private const string Root = "Assets/GeoMonsters";
        private const string ScenePath = Root + "/Scenes/GeoMonsters.unity";
        private const string ApkPath = "Builds/GeoMonsters.apk";
        private const string ApiKeyEnvironmentVariable = "GEOMONSTERS_ARCORE_API_KEY";

        [MenuItem("Geo Monsters/1. Configure project settings")]
        public static void ConfigureProject()
        {
            ConfigurePlayerSettings();
            ConfigureXrManagement();
            ConfigureArCoreExtensions();
            AssetDatabase.SaveAssets();
            Debug.Log("[GeoMonsters] Project settings configured for Android + ARCore Geospatial.");
        }

        [MenuItem("Geo Monsters/2. Rebuild demo scene")]
        public static void BuildScene()
        {
            EnsureFolder(Root + "/Scenes");
            EnsureFolder(Root + "/Materials");
            EnsureFolder(Root + "/Settings");

            Material monsterMaterial = CreateMaterial("Monster", "Standard", Color.white);
            Material buildingMaterial = CreateMaterial("StreetscapeBuilding", "Legacy Shaders/Transparent/Diffuse", new Color(0.2f, 0.8f, 1f, 0.35f));
            Material terrainMaterial = CreateMaterial("StreetscapeTerrain", "Legacy Shaders/Transparent/Diffuse", new Color(0.3f, 1f, 0.3f, 0.25f));
            ARCoreExtensionsConfig config = CreateExtensionsConfig();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var light = new GameObject("Directional Light").AddComponent<Light>();
            light.type = LightType.Directional;
            light.transform.rotation = Quaternion.Euler(50, -30, 0);

            // 1) AR Session: starts and runs ARCore
            var sessionGo = new GameObject("AR Session", typeof(ARSession), typeof(ARInputManager));
            var session = sessionGo.GetComponent<ARSession>();

            // 2) XR Origin + AR camera (same as GameObject > XR > XR Origin (Mobile AR))
            var originGo = new GameObject("XR Origin", typeof(XROrigin), typeof(ARAnchorManager),
                typeof(AREarthManager), typeof(ARStreetscapeGeometryManager));
            var offsetGo = new GameObject("Camera Offset");
            offsetGo.transform.SetParent(originGo.transform, false);
            Camera camera = CreateArCamera(offsetGo.transform);
            var origin = originGo.GetComponent<XROrigin>();
            origin.CameraFloorOffsetObject = offsetGo;
            origin.Camera = camera;

            // 3) ARCore Extensions: adds Geospatial, Streetscape, Cloud Anchors ... on top of AR Foundation
            var extensions = new GameObject("ARCore Extensions").AddComponent<ARCoreExtensions>();
            extensions.Session = session;
            extensions.Origin = origin;
            extensions.CameraManager = camera.GetComponent<ARCameraManager>();
            extensions.ARCoreExtensionsConfig = config;

            // 4) Game objects
            var gameGo = new GameObject("Game");
            var geo = gameGo.AddComponent<GeoLocationService>();
            var ui = gameGo.AddComponent<GameUI>();
            var streetscape = gameGo.AddComponent<StreetscapeVisualizer>();
            var controller = gameGo.AddComponent<GameController>();

            SetField(geo, "earthManager", originGo.GetComponent<AREarthManager>());
            SetField(streetscape, "streetscapeManager", originGo.GetComponent<ARStreetscapeGeometryManager>());
            SetField(streetscape, "buildingMaterial", buildingMaterial);
            SetField(streetscape, "terrainMaterial", terrainMaterial);
            SetField(controller, "geo", geo);
            SetField(controller, "ui", ui);
            SetField(controller, "anchorManager", originGo.GetComponent<ARAnchorManager>());
            SetField(controller, "arSession", session);
            SetField(controller, "arCamera", camera);
            SetField(controller, "streetscape", streetscape);
            SetField(controller, "monsterMaterial", monsterMaterial);

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            Debug.Log("[GeoMonsters] Scene saved to " + ScenePath);
        }

        [MenuItem("Geo Monsters/3. Build APK")]
        public static void BuildApk()
        {
            Directory.CreateDirectory("Builds");
            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = ApkPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };
            EditorUserBuildSettings.buildAppBundle = false;
            var report = BuildPipeline.BuildPlayer(options);
            ForgetApiKeyFromEnvironment();
            Debug.Log($"[GeoMonsters] Build {report.summary.result}: {ApkPath} ({report.summary.totalSize / (1024 * 1024)} MB)");
            if (Application.isBatchMode && report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                EditorApplication.Exit(1);
            }
        }

        /// <summary>Batch-mode entry point: configure, build scene, build APK.</summary>
        public static void SetupAndBuild()
        {
            ConfigureProject();
            BuildScene();
            BuildApk();
        }

        // ---------------- settings ----------------

        private static void ConfigurePlayerSettings()
        {
            PlayerSettings.companyName = "SpatialComputingCourse";
            PlayerSettings.productName = "Geo Monsters";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.spatialcomputing.geomonsters");
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64; // ARCore needs 64-bit
            PlayerSettings.Android.minSdkVersion = (AndroidSdkVersions)29;         // Android 10
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });
            PlayerSettings.Android.forceInternetPermission = true;                  // map tiles + Geospatial
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            // Google's ARCore Extensions guide for AR Foundation 6: use Activity, not GameActivity.
            PlayerSettings.Android.applicationEntry = AndroidApplicationEntry.Activity;
        }

        private static void ConfigureXrManagement()
        {
            if (!EditorBuildSettings.TryGetConfigObject(XRGeneralSettings.k_SettingsKey, out XRGeneralSettingsPerBuildTarget perTarget) || perTarget == null)
            {
                EnsureFolder("Assets/XR");
                perTarget = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
                AssetDatabase.CreateAsset(perTarget, "Assets/XR/XRGeneralSettingsPerBuildTarget.asset");
                EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, perTarget, true);
            }
            if (!perTarget.HasSettingsForBuildTarget(BuildTargetGroup.Android))
                perTarget.CreateDefaultSettingsForBuildTarget(BuildTargetGroup.Android);
            if (!perTarget.HasManagerSettingsForBuildTarget(BuildTargetGroup.Android))
                perTarget.CreateDefaultManagerSettingsForBuildTarget(BuildTargetGroup.Android);

            XRGeneralSettings android = perTarget.SettingsForBuildTarget(BuildTargetGroup.Android);
            android.InitManagerOnStart = true;
            XRPackageMetadataStore.AssignLoader(android.Manager, "UnityEngine.XR.ARCore.ARCoreLoader", BuildTargetGroup.Android);
            EditorUtility.SetDirty(perTarget);
        }

        private static void ConfigureArCoreExtensions()
        {
            ARCoreExtensionsProjectSettings settings = ARCoreExtensionsProjectSettings.Instance;
            settings.GeospatialEnabled = true;
            settings.IsIOSSupportEnabled = false;
            settings.AndroidAuthenticationStrategySetting = AndroidAuthenticationStrategy.ApiKey;
            string key = Environment.GetEnvironmentVariable(ApiKeyEnvironmentVariable);
            if (!string.IsNullOrEmpty(key))
            {
                settings.AndroidCloudServicesApiKey = key;
            }
            if (string.IsNullOrEmpty(settings.AndroidCloudServicesApiKey))
            {
                Debug.LogWarning("[GeoMonsters] No ARCore API key set. The app runs, but Geospatial reports " +
                                 "ErrorNotAuthorized and the game falls back to GPS. See Course/2026-geospatial-setup-guide.md, Part D.");
            }
            settings.Save();
        }

        /// <summary>
        /// The repo is public: if the key came from the environment variable, blank it in
        /// ProjectSettings/ARCoreExtensionsProjectSettings.json again after the build.
        /// </summary>
        private static void ForgetApiKeyFromEnvironment()
        {
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable(ApiKeyEnvironmentVariable))) return;
            ARCoreExtensionsProjectSettings settings = ARCoreExtensionsProjectSettings.Instance;
            settings.AndroidCloudServicesApiKey = "";
            settings.Save();
        }

        // ---------------- helpers ----------------

        private static Camera CreateArCamera(Transform parent)
        {
            var cameraGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener),
                typeof(ARCameraManager), typeof(ARCameraBackground), typeof(TrackedPoseDriver));
            cameraGo.transform.SetParent(parent, false);
            cameraGo.tag = "MainCamera";
            var camera = cameraGo.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 1000f; // monsters and buildings can be ~100 m away

            var driver = cameraGo.GetComponent<TrackedPoseDriver>();
            var position = new InputAction("Position", binding: "<XRHMD>/centerEyePosition", expectedControlType: "Vector3");
            position.AddBinding("<HandheldARInputDevice>/devicePosition");
            var rotation = new InputAction("Rotation", binding: "<XRHMD>/centerEyeRotation", expectedControlType: "Quaternion");
            rotation.AddBinding("<HandheldARInputDevice>/deviceRotation");
            driver.positionInput = new InputActionProperty(position);
            driver.rotationInput = new InputActionProperty(rotation);
            return camera;
        }

        private static ARCoreExtensionsConfig CreateExtensionsConfig()
        {
            string path = Root + "/Settings/ARCoreExtensionsConfig.asset";
            var config = AssetDatabase.LoadAssetAtPath<ARCoreExtensionsConfig>(path);
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<ARCoreExtensionsConfig>();
                AssetDatabase.CreateAsset(config, path);
            }
            config.GeospatialMode = GeospatialMode.Enabled;
            config.StreetscapeGeometryMode = StreetscapeGeometryMode.Enabled;
            EditorUtility.SetDirty(config);
            return config;
        }

        private static Material CreateMaterial(string name, string shaderName, Color color)
        {
            string path = $"{Root}/Materials/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find(shaderName));
                AssetDatabase.CreateAsset(material, path);
            }
            material.color = color;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static void SetField(UnityEngine.Object target, string field, UnityEngine.Object value)
        {
            var serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(field);
            if (property == null)
            {
                Debug.LogError($"[GeoMonsters] Field {field} not found on {target.GetType().Name}");
                return;
            }
            property.objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }
    }
}
