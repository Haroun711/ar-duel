using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

namespace ARDuel.UI
{
    /// <summary>
    /// One line of text in the corner that says what the AR session is doing.
    /// A black screen on its own says nothing: it can mean ARCore is missing, the
    /// camera permission was refused, or the session never started. This line tells
    /// the difference, so a screenshot is enough to diagnose it.
    /// </summary>
    public class ArStatusOverlay : MonoBehaviour
    {
        Text label;
        ARCameraManager cameraManager;
        float nextRefresh;

        public static ArStatusOverlay Create(Transform parent)
        {
            Canvas canvas = UIFactory.CreateCanvas("Diagnostics", 90);
            canvas.transform.SetParent(parent, false);

            Text text = UIFactory.Label(canvas.transform, "AR Status", "", 24, TextAnchor.UpperLeft,
                new Color(0.75f, 1f, 0.75f, 0.95f));

            var rect = (RectTransform)text.transform;
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.sizeDelta = new Vector2(-48f, 90f);
            rect.anchoredPosition = new Vector2(0f, -18f);

            var overlay = text.gameObject.AddComponent<ArStatusOverlay>();
            overlay.label = text;
            return overlay;
        }

        void Update()
        {
            if (label == null) return;
            if (Time.unscaledTime < nextRefresh) return;
            nextRefresh = Time.unscaledTime + 0.5f;

            if (cameraManager == null) cameraManager = FindObjectOfType<ARCameraManager>();

            string camera = cameraManager == null
                ? "no camera manager"
                : (cameraManager.permissionGranted ? "camera ok" : "camera NOT granted");

            label.text = "AR: " + ARSession.state +
                         "  |  " + ARSession.notTrackingReason +
                         "  |  " + camera;
        }
    }
}
