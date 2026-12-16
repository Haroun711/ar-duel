using UnityEngine;
using ARDuel.Core;
using ARDuel.Bootstrap;
using ARDuel.Net;
using ARDuel.Weapons;
using NetworkPlayer = ARDuel.Net.NetworkPlayer;

namespace ARDuel.Player
{
    /// <summary>
    /// Owns the weapon in the corner of the screen and turns taps into shots.
    /// Shots are only requests: the host phone decides whether they hit.
    /// </summary>
    public class LocalShooter : MonoBehaviour
    {
        NetworkPlayer player;
        Camera arCamera;
        Transform viewModel;
        Transform muzzle;
        Vector3 viewModelHome;
        float nextShotLocal;
        float flashUntil;
        float kick;
        GameObject muzzleFlash;
        bool built;

        void Awake()
        {
            player = GetComponent<NetworkPlayer>();
        }

        void Start()
        {
            if (player == null || !player.IsOwner) return;
            arCamera = GameApp.Instance != null ? GameApp.Instance.ArCamera : Camera.main;
            BuildViewModel();
            built = true;
        }

        void BuildViewModel()
        {
            if (arCamera == null) return;

            var root = new GameObject("WeaponViewModel");
            root.transform.SetParent(arCamera.transform, false);
            root.transform.localPosition = new Vector3(0.24f, -0.2f, 0.55f);
            root.transform.localRotation = Quaternion.Euler(3f, -9f, 0f);
            viewModel = root.transform;
            viewModelHome = root.transform.localPosition;

            AddPart(root.transform, "Receiver", new Vector3(0f, 0f, 0f), new Vector3(0.07f, 0.09f, 0.44f), new Color(0.16f, 0.16f, 0.18f));
            AddPart(root.transform, "Grip", new Vector3(0f, -0.09f, -0.04f), new Vector3(0.055f, 0.15f, 0.12f), new Color(0.12f, 0.12f, 0.14f));
            AddPart(root.transform, "Magazine", new Vector3(0f, -0.07f, 0.07f), new Vector3(0.05f, 0.13f, 0.08f), new Color(0.22f, 0.2f, 0.18f));
            AddPart(root.transform, "Barrel", new Vector3(0f, 0.015f, 0.28f), new Vector3(0.035f, 0.035f, 0.2f), new Color(0.24f, 0.24f, 0.26f));
            AddPart(root.transform, "Sight", new Vector3(0f, 0.065f, 0.02f), new Vector3(0.02f, 0.03f, 0.06f), new Color(0.1f, 0.1f, 0.1f));

            var flash = GameObject.CreatePrimitive(PrimitiveType.Quad);
            flash.name = "MuzzleFlash";
            Collider flashCollider = flash.GetComponent<Collider>();
            if (flashCollider != null) Destroy(flashCollider);
            flash.transform.SetParent(root.transform, false);
            flash.transform.localPosition = new Vector3(0f, 0.015f, 0.4f);
            flash.transform.localScale = new Vector3(0.09f, 0.09f, 1f);
            var flashRenderer = flash.GetComponent<Renderer>();
            if (flashRenderer != null) flashRenderer.sharedMaterial = SceneFactory.MakeUnlitMaterial(new Color(1f, 0.9f, 0.4f));
            muzzleFlash = flash;
            muzzleFlash.SetActive(false);

            var muzzleTransform = new GameObject("Muzzle");
            muzzleTransform.transform.SetParent(root.transform, false);
            muzzleTransform.transform.localPosition = new Vector3(0f, 0.015f, 0.4f);
            muzzle = muzzleTransform.transform;
        }

        static void AddPart(Transform parent, string name, Vector3 localPosition, Vector3 scale, Color color)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            Collider collider = go.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localScale = scale;
            var renderer = go.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = SceneFactory.MakeLitMaterial(color);
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;
            }
        }

        void Update()
        {
            if (!built || player == null || !player.IsOwner) return;

            if (muzzleFlash != null && muzzleFlash.activeSelf && Time.time > flashUntil) muzzleFlash.SetActive(false);

            if (viewModel != null)
            {
                kick = Mathf.Max(0f, kick - Time.deltaTime * 8f);
                viewModel.localPosition = viewModelHome + new Vector3(0f, 0.01f * kick, -0.05f * kick);
                viewModel.localRotation = Quaternion.Euler(3f + 4f * kick, -9f, 0f);
            }

            if (!player.Alive.Value) return;
            if (GameSession.Instance != null && GameSession.Instance.Phase.Value != GameSession.PhasePlaying) return;

            WeaponDefinition weapon = player.Weapon;
            if (weapon == null) return;

            Vector2 pointerPosition;
            bool began, held, ended;
            int pointerId;
            bool hasPointer = InputCompat.TryPointer(out pointerPosition, out began, out held, out ended, out pointerId);
            if (!hasPointer) return;
            if (InputCompat.IsPointerOverUI(pointerId)) return;

            bool wantsFire = weapon.automatic ? held : began;
            if (!wantsFire) return;
            if (Time.time < nextShotLocal) return;

            if (player.Ammo.Value <= 0)
            {
                player.ReloadServerRpc();
                nextShotLocal = Time.time + 0.3f;
                return;
            }

            Fire(weapon);
        }

        void Fire(WeaponDefinition weapon)
        {
            nextShotLocal = Time.time + weapon.SecondsPerShot;

            SharedOrigin origin = SharedOrigin.Instance;
            if (origin == null || arCamera == null) return;

            Vector3 localOrigin = origin.ToLocal(arCamera.transform.position);
            Vector3 localDirection = origin.DirToLocal(arCamera.transform.forward);
            if (localDirection.sqrMagnitude < 0.0001f) return;

            player.ShootServerRpc(localOrigin, localDirection.normalized);

            kick = 1f;
            flashUntil = Time.time + 0.05f;
            if (muzzleFlash != null) muzzleFlash.SetActive(true);
        }
    }
}
