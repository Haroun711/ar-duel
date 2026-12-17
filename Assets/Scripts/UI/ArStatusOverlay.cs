using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using ARDuel.Core;

namespace ARDuel.UI
{
    /// <summary>
    /// One line of text at the top of the screen that says which build is running and
    /// what the AR session is doing. A black screen on its own says nothing: it can mean
    /// ARCore is missing, the camera permission was refused, the session never started,
    /// or something threw. This line tells the difference, so a screenshot is enough.
    /// It lives in the same canvas as the rest of the interface, so it appears whenever
    /// any other text does.
    /// </summary>
    public class ArStatusOverlay : MonoBehaviour
    {
        Text label;
        ARCameraManager cameraManager;
        float nextRefresh;
        string lastError = "";
        bool installRequested;

        public static ArStatusOverlay Create(Transform canvas)
        {
            Text text = UIFactory.Label(canvas, "AR Status", "AR Duel v" + BuildInfo.Version + " | AR: starting...",
                22, TextAnchor.UpperLeft, new Color(0.75f, 1f, 0.75f, 0.95f));

            var rect = (RectTransform)text.transform;
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.sizeDelta = new Vector2(-48f, 150f);
            rect.anchoredPosition = new Vector2(0f, -18f);

            var overlay = text.gameObject.AddComponent<ArStatusOverlay>();
            overlay.label = text;
            return overlay;
        }

        /// <summary>Keep the line above the panels that are built after it.</summary>
        public void BringToFront()
        {
            transform.SetAsLastSibling();
        }

        void OnEnable()
        {
            Application.logMessageReceived += HandleLog;
        }

        void OnDisable()
        {
            Application.logMessageReceived -= HandleLog;
        }

        void HandleLog(string condition, string stackTrace, LogType type)
        {
            if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return;
            lastError = condition;
            if (lastError != null && lastError.Length > 220) lastError = lastError.Substring(0, 220);
        }

        void Update()
        {
            if (label == null) return;
            if (Time.unscaledTime < nextRefresh) return;
            nextRefresh = Time.unscaledTime + 0.5f;

            if (cameraManager == null) cameraManager = FindObjectOfType<ARCameraManager>();

            ARSessionState state = ARSession.state;
            if (state == ARSessionState.NeedsInstall && !installRequested)
            {
                installRequested = true;
                StartCoroutine(InstallArCore());
            }

            string camera = cameraManager == null
                ? "no camera manager"
                : (cameraManager.permissionGranted ? "cam ok" : "cam NOT granted");

            string line = "AR Duel v" + BuildInfo.Version + " | AR: " + state + " | " + ARSession.notTrackingReason + " | " + camera;

            if (state == ARSessionState.Unsupported)
            {
                line += "\nThis phone does not support ARCore, so the camera feed cannot start.";
            }
            else if (state == ARSessionState.NeedsInstall || state == ARSessionState.Installing)
            {
                line += "\nInstalling Google Play Services for AR. Accept it, then reopen the app.";
            }
            else if (!string.IsNullOrEmpty(lastError))
            {
                line += "\n" + lastError;
            }

            label.text = line;
        }

        static IEnumerator InstallArCore()
        {
            yield return ARSession.Install();
        }
    }
}
