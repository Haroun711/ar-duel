using System;
using UnityEngine;

namespace ARDuel.Core
{
    /// <summary>
    /// The one spot on the floor that every phone places at the start of a round.
    /// All gameplay positions travel over the network as coordinates in this object's
    /// local space, so no internet service or cloud anchor is involved.
    /// </summary>
    public class SharedOrigin : MonoBehaviour
    {
        public static SharedOrigin Instance { get; private set; }

        public bool IsPlaced { get; private set; }

        public event Action OnPlaced;

        void Awake()
        {
            Instance = this;
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public static bool Ready
        {
            get { return Instance != null && Instance.IsPlaced; }
        }

        public void Place(Vector3 worldPosition, float yawDegrees)
        {
            transform.SetPositionAndRotation(worldPosition, Quaternion.Euler(0f, yawDegrees, 0f));
            IsPlaced = true;
            if (OnPlaced != null) OnPlaced();
        }

        public Vector3 ToLocal(Vector3 world)
        {
            return transform.InverseTransformPoint(world);
        }

        public Vector3 ToWorld(Vector3 local)
        {
            return transform.TransformPoint(local);
        }

        public Vector3 DirToLocal(Vector3 worldDirection)
        {
            return transform.InverseTransformDirection(worldDirection);
        }

        public Vector3 DirToWorld(Vector3 localDirection)
        {
            return transform.TransformDirection(localDirection);
        }
    }
}
