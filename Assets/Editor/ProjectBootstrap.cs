using System;
using System.IO;
using System.Reflection;
using Unity.Netcode;
using UnityEditor;
using UnityEditor.SceneManagement;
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
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.colorSpace = ColorSpace.Linear;

            SetApplicationId(BuildTargetGroup.Android, BundleId);
            SetApplicationId(BuildTargetGroup.iOS, BundleId);

            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.iOS, ScriptingImplementation.IL2CPP);

            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.Android.forceInternetPermission = true;
            PlayerSettings.Android.bundleVersionCode = 1;

            PlayerSettings.iOS.targetOSVersionString = "13.0";
            PlayerSettings.iOS.cameraUsageDescription = "AR Duel uses the camera to see the room and place the game in it.";

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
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
            try
            {
                Type rendererDataType = FindType("UnityEngine.Rendering.Universal.UniversalRendererData");
                Type pipelineType = FindType("UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset");
                if (rendererDataType == null || pipelineType == null)
                {
                    Debug.LogWarning("[ARDuel] URP types not found, the project will render with the built-in pipeline.");
                    return;
                }

                string rendererPath = SettingsFolder + "/ARDuelRenderer.asset";
                string pipelinePath = SettingsFolder + "/ARDuelPipeline.asset";

                var rendererData = AssetDatabase.LoadAssetAtPath(rendererPath, rendererDataType) as ScriptableObject;
                if (rendererData == null)
                {
                    rendererData = ScriptableObject.CreateInstance(rendererDataType);
                    AssetDatabase.CreateAsset(rendererData, rendererPath);
                }

                var pipeline = AssetDatabase.LoadAssetAtPath(pipelinePath, pipelineType) as RenderPipelineAsset;
                if (pipeline == null)
                {
                    MethodInfo create = FindStaticCreate(pipelineType, rendererDataType);
                    if (create != null) pipeline = create.Invoke(null, new object[] { rendererData }) as RenderPipelineAsset;
                    if (pipeline == null) pipeline = ScriptableObject.CreateInstance(pipelineType) as RenderPipelineAsset;
                    if (pipeline != null) AssetDatabase.CreateAsset(pipeline, pipelinePath);
                }

                if (pipeline == null)
                {
                    Debug.LogWarning("[ARDuel] Could not create a URP asset, the project will render with the built-in pipeline.");
                    return;
                }

                GraphicsSettings.defaultRenderPipeline = pipeline;
                QualitySettings.renderPipeline = pipeline;
                Debug.Log("[ARDuel] URP asset assigned: " + pipelinePath);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[ARDuel] URP setup failed, continuing with the built-in pipeline: " + exception.Message);
            }
        }

        static MethodInfo FindStaticCreate(Type type, Type parameterType)
        {
            MethodInfo[] methods = type.GetMethods(BindingFlags.Public | BindingFlags.Static);
            for (int i = 0; i < methods.Length; i++)
            {
                MethodInfo method = methods[i];
                if (method.Name != "Create") continue;
                ParameterInfo[] parameters = method.GetParameters();
                if (parameters.Length != 1) continue;
                if (parameters[0].ParameterType.IsAssignableFrom(parameterType)) return method;
            }
            return null;
        }

        static void ConfigureXrLoaders()
        {
            AssignXrLoader("UnityEngine.XR.ARCore.ARCoreLoader", BuildTargetGroup.Android);
            AssignXrLoader("UnityEngine.XR.ARKit.ARKitLoader", BuildTargetGroup.iOS);
        }

        static void AssignXrLoader(string loaderTypeName, BuildTargetGroup group)
        {
            try
            {
                Type perTargetType = FindType("UnityEditor.XR.Management.XRGeneralSettingsPerBuildTarget");
                Type settingsType = FindType("UnityEngine.XR.Management.XRGeneralSettings");
                Type storeType = FindType("UnityEditor.XR.Management.Metadata.XRPackageMetadataStore");
                if (perTargetType == null || settingsType == null || storeType == null)
                {
                    Debug.LogWarning("[ARDuel] XR Management editor types were not found. Enable the ARCore/ARKit loaders by hand if the build has no AR.");
                    return;
                }

                MethodInfo getOrCreate = perTargetType.GetMethod("GetOrCreate", BindingFlags.Public | BindingFlags.Static);
                if (getOrCreate != null)
                {
                    try { getOrCreate.Invoke(null, null); }
                    catch (Exception) { }
                }

                MethodInfo forTarget = perTargetType.GetMethod("XRGeneralSettingsForBuildTarget", BindingFlags.Public | BindingFlags.Static);
                if (forTarget == null)
                {
                    Debug.LogWarning("[ARDuel] XRGeneralSettingsForBuildTarget was not found.");
                    return;
                }

                object generalSettings = forTarget.Invoke(null, new object[] { group });
                if (generalSettings == null)
                {
                    Debug.LogWarning("[ARDuel] No XR settings asset for " + group + ".");
                    return;
                }

                PropertyInfo assignedProperty = settingsType.GetProperty("AssignedSettings", BindingFlags.Public | BindingFlags.Instance);
                if (assignedProperty == null)
                {
                    Debug.LogWarning("[ARDuel] XRGeneralSettings.AssignedSettings was not found.");
                    return;
                }

                object manager = assignedProperty.GetValue(generalSettings);
                if (manager == null)
                {
                    Type managerType = FindType("UnityEngine.XR.Management.XRManagerSettings");
                    if (managerType == null) return;
                    manager = ScriptableObject.CreateInstance(managerType);
                    if (assignedProperty.CanWrite) assignedProperty.SetValue(generalSettings, manager);
                }

                MethodInfo assign = storeType.GetMethod("AssignLoader", BindingFlags.Public | BindingFlags.Static);
                if (assign == null)
                {
                    Debug.LogWarning("[ARDuel] XRPackageMetadataStore.AssignLoader was not found.");
                    return;
                }

                object result = assign.Invoke(null, new object[] { manager, loaderTypeName, group });
                bool assigned = result is bool && (bool)result;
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
