using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.XR.ARFoundation;
using ARDuel.AR;
using ARDuel.Core;

namespace ARDuel.Bootstrap
{
    /// <summary>
    /// Builds the AR rig and the shared materials at runtime. Keeping this in code
    /// means the repository needs no binary scene or prefab authored inside the
    /// Unity editor.
    /// </summary>
    public static class SceneFactory
    {
        public static Camera BuildArRig()
        {
            var sessionGo = new GameObject("AR Session");
            sessionGo.AddComponent<ARSession>();

            var originGo = new GameObject("AR Session Origin");
            var origin = originGo.AddComponent<ARSessionOrigin>();

            var cameraGo = new GameObject("AR Camera");
            cameraGo.tag = "MainCamera";
            var camera = cameraGo.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 80f;
            camera.fieldOfView = 60f;
            cameraGo.AddComponent<AudioListener>();
            cameraGo.AddComponent<ARCameraManager>();
            cameraGo.AddComponent<ARCameraBackground>();

            cameraGo.transform.SetParent(originGo.transform, false);
            origin.camera = camera;

            originGo.AddComponent<ARPlaneManager>();
            originGo.AddComponent<ARRaycastManager>();
            originGo.AddComponent<AROriginPlacer>();

            return camera;
        }

        public static SharedOrigin BuildSharedOrigin()
        {
            var go = new GameObject("Shared Origin");
            return go.AddComponent<SharedOrigin>();
        }

        public static Material MakeLitMaterial(Color color)
        {
            Shader shader = GraphicsSettings.currentRenderPipeline == null
                ? FindFirst("Standard", "Legacy Shaders/Diffuse", "Universal Render Pipeline/Lit")
                : FindFirst("Universal Render Pipeline/Lit", "Standard");

            var material = new Material(shader);
            material.name = "ARDuelLit";
            material.color = color;
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Color")) material.SetColor("_Color", color);
            if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", 0.15f);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.15f);
            return material;
        }

        public static Material MakeUnlitMaterial(Color color)
        {
            Shader shader = GraphicsSettings.currentRenderPipeline == null
                ? FindFirst("Unlit/Color", "Sprites/Default", "Universal Render Pipeline/Unlit")
                : FindFirst("Universal Render Pipeline/Unlit", "Unlit/Color", "Sprites/Default");

            var material = new Material(shader);
            material.name = "ARDuelUnlit";
            material.color = color;
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Color")) material.SetColor("_Color", color);
            return material;
        }

        static Shader FindFirst(params string[] names)
        {
            for (int i = 0; i < names.Length; i++)
            {
                Shader shader = Shader.Find(names[i]);
                if (shader != null) return shader;
            }
            return null;
        }

        public static Color TeamColor(int team)
        {
            return team == 0 ? new Color(0.86f, 0.27f, 0.27f) : new Color(0.28f, 0.48f, 0.93f);
        }
    }
}
