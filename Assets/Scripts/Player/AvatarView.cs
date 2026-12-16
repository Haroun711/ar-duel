using UnityEngine;
using ARDuel.Bootstrap;
using ARDuel.Core;
using ARDuel.Net;
using NetworkPlayer = ARDuel.Net.NetworkPlayer;

namespace ARDuel.Player
{
    /// <summary>
    /// The thing you shoot at: a capsule standing where the other player really is,
    /// plus a small health bar. Your own avatar is invisible to you because you are
    /// looking through the camera from inside it.
    /// </summary>
    public class AvatarView : MonoBehaviour
    {
        NetworkPlayer player;
        Transform body;
        Renderer bodyRenderer;
        Collider bodyCollider;
        Transform barRoot;
        Transform barFill;
        Material bodyMaterial;
        Material fillMaterial;
        int lastTeam = -1;
        bool lastAlive = true;
        bool lastLocal = false;

        void Awake()
        {
            player = GetComponent<NetworkPlayer>();
            BuildVisual();
        }

        void BuildVisual()
        {
            var capsule = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            capsule.name = "Body";
            capsule.transform.SetParent(transform, false);
            capsule.transform.localPosition = new Vector3(0f, 0.85f, 0f);
            capsule.transform.localScale = new Vector3(0.55f, 0.85f, 0.55f);
            body = capsule.transform;
            bodyRenderer = capsule.GetComponent<Renderer>();
            bodyCollider = capsule.GetComponent<Collider>();
            bodyMaterial = SceneFactory.MakeLitMaterial(SceneFactory.TeamColor(0));
            if (bodyRenderer != null) bodyRenderer.sharedMaterial = bodyMaterial;

            var bar = new GameObject("HealthBar");
            bar.transform.SetParent(transform, false);
            bar.transform.localPosition = new Vector3(0f, 2.05f, 0f);
            barRoot = bar.transform;

            var back = GameObject.CreatePrimitive(PrimitiveType.Quad);
            back.name = "Back";
            Strip(back);
            back.transform.SetParent(barRoot, false);
            back.transform.localScale = new Vector3(0.6f, 0.07f, 1f);
            var backRenderer = back.GetComponent<Renderer>();
            if (backRenderer != null) backRenderer.sharedMaterial = SceneFactory.MakeUnlitMaterial(new Color(0.1f, 0.1f, 0.1f));

            var fill = GameObject.CreatePrimitive(PrimitiveType.Quad);
            fill.name = "Fill";
            Strip(fill);
            fill.transform.SetParent(barRoot, false);
            fill.transform.localPosition = new Vector3(0f, 0f, -0.01f);
            fill.transform.localScale = new Vector3(0.58f, 0.05f, 1f);
            barFill = fill.transform;
            fillMaterial = SceneFactory.MakeUnlitMaterial(new Color(0.3f, 0.9f, 0.35f));
            var fillRenderer = fill.GetComponent<Renderer>();
            if (fillRenderer != null) fillRenderer.sharedMaterial = fillMaterial;
        }

        static void Strip(GameObject go)
        {
            Collider collider = go.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
        }

        void LateUpdate()
        {
            if (player == null || !player.IsSpawned) return;

            SharedOrigin origin = SharedOrigin.Instance;
            if (origin == null) return;

            transform.position = origin.ToWorld(player.PoseLocal.Value);
            transform.rotation = Quaternion.Euler(0f, origin.transform.eulerAngles.y + player.Yaw.Value, 0f);

            int team = player.Team.Value;
            if (team != lastTeam)
            {
                lastTeam = team;
                if (bodyMaterial != null) bodyMaterial.color = SceneFactory.TeamColor(team);
            }

            bool local = player.IsOwner;
            bool alive = player.Alive.Value;
            if (local != lastLocal || alive != lastAlive)
            {
                lastLocal = local;
                lastAlive = alive;
                ApplyVisibility(local, alive);
            }

            float fraction = Mathf.Clamp01(player.Health.Value / GameRules.MaxHealth);
            if (barFill != null)
            {
                barFill.localScale = new Vector3(0.58f * fraction, 0.05f, 1f);
                barFill.localPosition = new Vector3(-0.29f * (1f - fraction), 0f, -0.01f);
            }
            if (fillMaterial != null) fillMaterial.color = Color.Lerp(new Color(0.9f, 0.25f, 0.2f), new Color(0.3f, 0.9f, 0.35f), fraction);

            if (barRoot != null)
            {
                Camera camera = GameApp.Instance != null ? GameApp.Instance.ArCamera : Camera.main;
                if (camera != null) barRoot.rotation = Quaternion.LookRotation(barRoot.position - camera.transform.position, Vector3.up);
            }
        }

        void ApplyVisibility(bool local, bool alive)
        {
            bool visible = alive && !local;
            if (bodyRenderer != null) bodyRenderer.enabled = visible;
            if (barRoot != null) barRoot.gameObject.SetActive(visible);
            if (bodyCollider != null) bodyCollider.enabled = alive;
        }
    }
}
