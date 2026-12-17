using System;
using System.IO;
using System.Reflection;
using Unity.Netcode;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine.XR.Management;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using ARDuel.Bootstrap;
using ARDuel.Net;
using NetworkPlayer = ARDuel.Net.NetworkPlayer;
using ARDuel.Player;
using ARDuel.Weapons;

namespace ARDuel.EditorTools
{
    /// <summary>
    /// Generates everything that would normally be clicked together inside the Unity
    /// editor: the scene, the network prefabs, the weapon assets, the player settings,
    /// the render pipeline asset and the XR loaders.
    ///
    /// The cloud build calls EnsureProject() before it builds. You can also run it from
    /// the menu with "AR Duel > Rebuild project assets".
    /// </summary>
    public static class ProjectBootstrap
    {
        public const string ScenePath = "Assets/Scenes/Main.unity";
        public const string PlayerPrefabPath = "Assets/Resources/PlayerAvatar.prefab";
        public const string SessionPrefabPath = "Assets/Resources/SessionState.prefab";
        public const string WeaponsFolder = "Assets/Resources/Weapons";
        public const string SettingsFolder = "Assets/Settings";
        public const string BundleId = "com.harounsalem.arduel";

        [MenuItem("AR Duel/Rebuild project assets")]
        public static void EnsureProject()
        {
            EnsureFolder("Assets/Scenes");
            EnsureFolder("Assets/Resources");
            EnsureFolder(WeaponsFolder);
            EnsureFolder(SettingsFolder);

            ConfigurePlayerSettings();
            EnsureWeaponAssets();
            EnsurePrefabs();
            EnsureScene();
            ConfigureRenderPipeline();
            ConfigureXrLoaders();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[ARDuel] Project bootstrap finished.");
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path);
            string leaf = Path.GetFileName(path);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, leaf);
        }

        static void ConfigurePlayerSettings()
        {
            PlayerSettings.companyName = "Haroun Salem";
            PlayerSettings.productName = "AR Duel";
            PlayerSettings.bundleVersion = ARDuel.Core.BuildInfo.Version;
            PlayerSettings.colorSpace = ColorSpace.Linear;

            SetApplicationId(BuildTargetGroup.Android, BundleId);
            SetApplicationId(BuildTargetGroup.iOS, BundleId);

            ConfigureKeystore();

            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.iOS, ScriptingImplementation.IL2CPP);

            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.Android.forceInternetPermission = true;
            PlayerSettings.Android.bundleVersionCode = ARDuel.Core.BuildInfo.VersionCode;

            // ARCore refuses to build with Vulkan enabled, so Android renders on OpenGL ES 3 only.
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });

            PlayerSettings.iOS.targetOSVersionString = "13.0";
            PlayerSettings.iOS.cameraUsageDescription = "AR Duel uses the camera to see the room and place the game in it.";

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
        }

        static void ConfigureKeystore()
        {
            // Without a stable keystore every cloud build is signed with a fresh throwaway
            // debug key, and Android then refuses to install the new build over the old one
            // ("App not installed"). The key comes from the repository secrets.
            string path = Environment.GetEnvironmentVariable("KEYSTORE_PATH");
            string pass = Environment.GetEnvironmentVariable("KEYSTORE_PASS");
            string alias = Environment.GetEnvironmentVariable("KEY_ALIAS");
            string keyPass = Environment.GetEnvironmentVariable("KEY_PASS");

            if (string.IsNullOrEmpty(path) || string.IsNullOrEmpty(pass) || string.IsNullOrEmpty(alias) ||
                !File.Exists(path))
            {
                PlayerSettings.Android.useCustomKeystore = false;
                Debug.LogWarning("[ARDuel] No signing keystore found. The APK will not install over a previous build.");
                return;
            }

            PlayerSettings.Android.useCustomKeystore = true;
            PlayerSettings.Android.keystoreName = path;
            PlayerSettings.Android.keystorePass = pass;
            PlayerSettings.Android.keyaliasName = alias;
            PlayerSettings.Android.keyaliasPass = string.IsNullOrEmpty(keyPass) ? pass : keyPass;
            Debug.Log("[ARDuel] Signing with the project keystore, alias " + alias + ".");
        }

        static void SetApplicationId(BuildTargetGroup group, string identifier)
        {
            try
            {
                PlayerSettings.SetApplicationIdentifier(group, identifier);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[ARDuel] Could not set the application identifier: " + exception.Message);
            }
        }

        static void EnsureWeaponAssets()
        {
            WeaponDefinition[] defaults = WeaponLibrary.CreateDefaults();
            for (int i = 0; i < defaults.Length; i++)
            {
                WeaponDefinition weapon = defaults[i];
                string path = WeaponsFolder + "/" + weapon.displayName + ".asset";
                if (AssetDatabase.LoadAssetAtPath<WeaponDefinition>(path) != null) continue;
                AssetDatabase.CreateAsset(weapon, path);
                Debug.Log("[ARDuel] Created weapon asset " + path);
            }
            AssetDatabase.SaveAssets();
        }

        static void EnsurePrefabs()
        {
            BuildPlayerPrefab();
            BuildSessionPrefab();
            AssetDatabase.SaveAssets();
        }

        static void BuildPlayerPrefab()
        {
            var root = new GameObject("PlayerAvatar");
            try
            {
                root.AddComponent<NetworkObject>();
                root.AddComponent<NetworkPlayer>();
                root.AddComponent<AvatarView>();
                root.AddComponent<LocalShooter>();
                PrefabUtility.SaveAsPrefabAsset(root, PlayerPrefabPath);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
            }
            AssetDatabase.ImportAsset(PlayerPrefabPath);
        }

        static void BuildSessionPrefab()
        {
            var root = new GameObject("SessionState");
            try
            {
                root.AddComponent<NetworkObject>();
                root.AddComponent<GameSession>();
                PrefabUtility.SaveAsPrefabAsset(root, SessionPrefabPath);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
            }
            AssetDatabase.ImportAsset(SessionPrefabPath);
        }

        static void EnsureScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var app = new GameObject("App");
            app.AddComponent<GameApp>();
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            Debug.Log("[ARDuel] Scene written to " + ScenePath);
        }

        static void ConfigureRenderPipeline()
        {
            // The AR camera background is what draws the phone's camera feed behind the game.
            // In URP that only works when the renderer asset carries an ARBackgroundRendererFeature,
            // which cannot be created reliably from a script at build time. The built-in pipeline
            // draws the feed with a camera command buffer and needs no extra setup, so the project
            // stays on the built-in pipeline.
            GraphicsSettings.defaultRenderPipeline = null;
            QualitySettings.renderPipeline = null;
            Debug.Log("[ARDuel] Using the built-in render pipeline so the AR camera background renders.");

            EnsureShadersIncluded();
        }

        static void EnsureShadersIncluded()
        {
            // Materials are created at runtime with Shader.Find, so the shaders have to survive
            // the build's shader stripping. They are added to the Graphics settings asset, which
            // only exposes its list through serialized properties.
            string[] wanted = { "Standard", "Unlit/Color", "Sprites/Default", "UI/Default" };

            try
            {
                UnityEngine.Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset");
                if (assets == null || assets.Length == 0)
                {
                    Debug.LogWarning("[ARDuel] Could not open the Graphics settings asset.");
                    return;
                }

                var settings = new SerializedObject(assets[0]);
                SerializedProperty list = settings.FindProperty("m_AlwaysIncludedShaders");
                if (list == null)
                {
                    Debug.LogWarning("[ARDuel] m_AlwaysIncludedShaders was not found.");
                    return;
                }

                var have = new System.Collections.Generic.HashSet<UnityEngine.Object>();
                for (int i = 0; i < list.arraySize; i++)
                {
                    have.Add(list.GetArrayElementAtIndex(i).objectReferenceValue);
                }

                for (int i = 0; i < wanted.Length; i++)
                {
                    Shader shader = Shader.Find(wanted[i]);
                    if (shader == null || have.Contains(shader)) continue;
                    list.InsertArrayElementAtIndex(list.arraySize);
                    list.GetArrayElementAtIndex(list.arraySize - 1).objectReferenceValue = shader;
                    have.Add(shader);
                }

                settings.ApplyModifiedProperties();
                AssetDatabase.SaveAssets();
                Debug.Log("[ARDuel] Always-included shaders: " + list.arraySize);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[ARDuel] Could not add the shaders to the always-included list: " + exception.Message);
            }
        }

        static void ConfigureXrLoaders()
        {
            XRGeneralSettingsPerBuildTarget perTarget = null;
            if (!EditorBuildSettings.TryGetConfigObject(XRGeneralSettings.k_SettingsKey, out perTarget) || perTarget == null)
            {
                EnsureFolder("Assets/XR");
                perTarget = ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
                AssetDatabase.CreateAsset(perTarget, "Assets/XR/XRGeneralSettingsPerBuildTarget.asset");
                EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey, perTarget, true);
                Debug.Log("[ARDuel] Created the XR settings asset.");
            }

            AssignXrLoader(perTarget, BuildTargetGroup.Android, "UnityEngine.XR.ARCore.ARCoreLoader");
            AssignXrLoader(perTarget, BuildTargetGroup.iOS, "UnityEngine.XR.ARKit.ARKitLoader");
            AssetDatabase.SaveAssets();
        }

        static void AssignXrLoader(XRGeneralSettingsPerBuildTarget perTarget, BuildTargetGroup group, string loaderTypeName)
        {
            try
            {
                if (!perTarget.HasSettingsForBuildTarget(group)) perTarget.CreateDefaultSettingsForBuildTarget(group);
                if (!perTarget.HasManagerSettingsForBuildTarget(group)) perTarget.CreateDefaultManagerSettingsForBuildTarget(group);

                XRGeneralSettings settings = perTarget.SettingsForBuildTarget(group);
                if (settings == null || settings.AssignedSettings == null)
                {
                    Debug.LogWarning("[ARDuel] Could not create XR settings for " + group + ".");
                    return;
                }

                bool assigned = XRPackageMetadataStore.AssignLoader(settings.AssignedSettings, loaderTypeName, group);
                Debug.Log("[ARDuel] XR loader " + loaderTypeName + " for " + group + ": " + (assigned ? "enabled" : "NOT enabled"));
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[ARDuel] Could not enable the XR loader " + loaderTypeName + ": " + exception.Message);
            }
        }

        static Type FindType(string fullName)
        {
            Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
            for (int i = 0; i < assemblies.Length; i++)
            {
                Type type = assemblies[i].GetType(fullName, false);
                if (type != null) return type;
            }
            return null;
        }
    }
}
