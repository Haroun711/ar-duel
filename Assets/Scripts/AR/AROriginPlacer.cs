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
    /// </summary>
    public class AROriginPlacer : MonoBehaviour
    {
        public static AROriginPlacer Instance { get; private set; }

        public bool PlacementAllowed = true;
        public System.Action<Vector3> OnOriginPlaced;

        readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
        ARRaycastManager raycastManager;
        Camera arCamera;
        GameObject reticle;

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
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = "Origin Reticle";
            Collider collider = go.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            go.transform.localScale = new Vector3(0.22f, 0.004f, 0.22f);
            var renderer = go.GetComponent<Renderer>();
            if (renderer != null) renderer.sharedMaterial = SceneFactory.MakeUnlitMaterial(new Color(1f, 0.85f, 0.2f, 1f));
            go.SetActive(false);
            return go;
        }

        void Update()
        {
            if (!PlacementAllowed || raycastManager == null)
            {
                if (reticle != null && reticle.activeSelf) reticle.SetActive(false);
                return;
            }

            var screenCenter = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            hits.Clear();
            bool found = raycastManager.Raycast(screenCenter, hits, TrackableType.PlaneWithinPolygon);

            if (!found || hits.Count == 0)
            {
                if (reticle.activeSelf) reticle.SetActive(false);
                return;
            }

            ARRaycastHit hit = hits[0];
            reticle.SetActive(true);
            reticle.transform.position = hit.pose.position;

            Vector2 pointer;
            bool began, held, ended;
            int pointerId;
            bool hasPointer = InputCompat.TryPointer(out pointer, out began, out held, out ended, out pointerId);
            if (!hasPointer || !began) return;
            if (InputCompat.IsPointerOverUI(pointerId)) return;
            if (SharedOrigin.Instance == null) return;

            float yaw = 0f;
            if (arCamera != null)
            {
                Vector3 forward = arCamera.transform.forward;
                forward.y = 0f;
                if (forward.sqrMagnitude > 0.0001f)
                {
                    yaw = Quaternion.LookRotation(forward.normalized, Vector3.up).eulerAngles.y;
                }
            }

            SharedOrigin.Instance.Place(hit.pose.position, yaw);
            PlacementAllowed = false;
            reticle.SetActive(false);

            if (OnOriginPlaced != null) OnOriginPlaced(hit.pose.position);
        }
    }
}
