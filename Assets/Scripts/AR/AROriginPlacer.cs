using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using ARDuel.Core;
using ARDuel.Bootstrap;

namespace ARDuel.AR
{
    /// <summary>
    /// Tap the floor where the agreed marker is to drop the shared origin.
    /// Every phone does this once, at the start of the round, on the same physical spot.
    ///
    /// Plane detection is a convenience, not a requirement: when no plane has been
    /// detected yet (bad light, plain carpet, a phone that is slow at it) the tap still
    /// places the origin at an estimated spot about a metre and a half in front of the
    /// phone, one phone-height below the camera. The reticle changes colour so the
    /// player can tell a measured spot from an estimated one.
    /// </summary>
    public class AROriginPlacer : MonoBehaviour
    {
        public static AROriginPlacer Instance { get; private set; }

        public bool PlacementAllowed = true;
        public System.Action<Vector3> OnOriginPlaced;

        const float EstimatedDistance = 1.6f;
        const float EstimatedHoldHeight = 1.35f;

        readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
        ARRaycastManager raycastManager;
        Camera arCamera;
        GameObject reticle;
        Renderer reticleRenderer;
        Material measuredMaterial;
        Material estimatedMaterial;

        void Awake()
        {
            Instance = this;
            raycastManager = GetComponent<ARRaycastManager>();
            arCamera = GetComponentInChildren<Camera>();
            reticle = BuildReticle();
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
            if (reticle != null) Destroy(reticle);
        }

        GameObject BuildReticle()
        {
            measuredMaterial = SceneFactory.MakeUnlitMaterial(new Color(1f, 0.85f, 0.2f, 1f));
            estimatedMaterial = SceneFactory.MakeUnlitMaterial(new Color(0.25f, 0.85f, 1f, 1f));

            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = "Origin Reticle";
            Collider collider = go.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            go.transform.localScale = new Vector3(0.22f, 0.004f, 0.22f);
            reticleRenderer = go.GetComponent<Renderer>();
            if (reticleRenderer != null) reticleRenderer.sharedMaterial = measuredMaterial;
            go.SetActive(false);
            return go;
        }

        void Update()
        {
            if (!PlacementAllowed || reticle == null)
            {
                if (reticle != null && reticle.activeSelf) reticle.SetActive(false);
                return;
            }

            if (arCamera == null)
            {
                arCamera = GetComponentInChildren<Camera>();
                if (arCamera == null) return;
            }

            Vector3 target;
            bool measured = TryGetPlanePoint(out target);
            if (!measured) target = EstimateFloorPoint();

            reticle.SetActive(true);
            reticle.transform.position = target;
            if (reticleRenderer != null && measuredMaterial != null && estimatedMaterial != null)
            {
                reticleRenderer.sharedMaterial = measured ? measuredMaterial : estimatedMaterial;
            }

            Vector2 pointer;
            bool began, held, ended;
            int pointerId;
            bool hasPointer = InputCompat.TryPointer(out pointer, out began, out held, out ended, out pointerId);
            if (!hasPointer || !began) return;
            if (InputCompat.IsPointerOverUI(pointerId)) return;
            if (SharedOrigin.Instance == null) return;

            SharedOrigin.Instance.Place(target, CameraYaw());
            PlacementAllowed = false;
            reticle.SetActive(false);

            if (OnOriginPlaced != null) OnOriginPlaced(target);
        }

        bool TryGetPlanePoint(out Vector3 point)
        {
            point = Vector3.zero;
            if (raycastManager == null) return false;

            var screenCenter = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            hits.Clear();
            if (!raycastManager.Raycast(screenCenter, hits, TrackableType.PlaneWithinPolygon)) return false;
            if (hits.Count == 0) return false;

            point = hits[0].pose.position;
            return true;
        }

        Vector3 EstimateFloorPoint()
        {
            Vector3 forward = arCamera.transform.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.0001f) forward = Vector3.forward;

            Vector3 point = arCamera.transform.position + forward.normalized * EstimatedDistance;
            point.y = arCamera.transform.position.y - EstimatedHoldHeight;
            return point;
        }

        float CameraYaw()
        {
            if (arCamera == null) return 0f;
            Vector3 forward = arCamera.transform.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.0001f) return 0f;
            return Quaternion.LookRotation(forward.normalized, Vector3.up).eulerAngles.y;
        }
    }
}
