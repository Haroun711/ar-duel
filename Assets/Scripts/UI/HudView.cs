using UnityEngine;
using UnityEngine.UI;
using ARDuel.Bootstrap;
using ARDuel.Core;
using ARDuel.Net;
using NetworkPlayer = ARDuel.Net.NetworkPlayer;

namespace ARDuel.UI
{
    /// <summary>
    /// In-round heads-up display: health, ammo, score, timer, cover hint, hit marker,
    /// death overlay and the round-end panel.
    /// </summary>
    public class HudView : MonoBehaviour
    {
        public static HudView Instance { get; private set; }

        GameObject hudRoot;
        GameObject hitMarker;
        GameObject deathOverlay;
        GameObject roundEndPanel;

        Image healthFill;
        Text healthText;
        Text ammoText;
        Text weaponText;
        Text scoreText;
        Text timerText;
        Text coverText;
        Text deathText;
        Text roundEndText;
        Button backButton;

        float hitMarkerUntil;

        void Awake()
        {
            Instance = this;
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void Build(Transform canvas)
        {
            BuildHud(canvas);
            BuildDeathOverlay(canvas);
            BuildRoundEnd(canvas);
            hudRoot.SetActive(false);
            deathOverlay.SetActive(false);
            roundEndPanel.SetActive(false);
        }

        void BuildHud(Transform canvas)
        {
            hudRoot = new GameObject("HudRoot", typeof(RectTransform));
            hudRoot.transform.SetParent(canvas, false);
            UIFactory.Stretch((RectTransform)hudRoot.transform);

            // Crosshair
            Image crossHorizontal = UIFactory.Solid(hudRoot.transform, "CrossH", new Color(1f, 1f, 1f, 0.85f), false);
            UIFactory.Place((RectTransform)crossHorizontal.transform, 0f, 0f, 46f, 3f);
            Image crossVertical = UIFactory.Solid(hudRoot.transform, "CrossV", new Color(1f, 1f, 1f, 0.85f), false);
            UIFactory.Place((RectTransform)crossVertical.transform, 0f, 0f, 3f, 46f);

            // Hit marker
            hitMarker = new GameObject("HitMarker", typeof(RectTransform));
            hitMarker.transform.SetParent(hudRoot.transform, false);
            UIFactory.Place((RectTransform)hitMarker.transform, 0f, 0f, 60f, 60f);
            Image hitA = UIFactory.Solid(hitMarker.transform, "A", new Color(1f, 0.3f, 0.25f, 0.95f), false);
            UIFactory.Place((RectTransform)hitA.transform, 0f, 0f, 54f, 4f);
            hitA.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            Image hitB = UIFactory.Solid(hitMarker.transform, "B", new Color(1f, 0.3f, 0.25f, 0.95f), false);
            UIFactory.Place((RectTransform)hitB.transform, 0f, 0f, 54f, 4f);
            hitB.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -45f);
            hitMarker.SetActive(false);

            // Health
            healthFill = UIFactory.Bar(hudRoot.transform, "HealthFill", new Color(0.3f, 0.85f, 0.4f, 0.95f));
            UIFactory.Place((RectTransform)healthFill.transform, -240f, -780f, 420f, 34f);

            healthText = UIFactory.Label(hudRoot.transform, "HealthText", "100", 30, TextAnchor.MiddleLeft, Color.white);
            UIFactory.Place((RectTransform)healthText.transform, -240f, -730f, 420f, 40f);

            coverText = UIFactory.Label(hudRoot.transform, "CoverText", "", 30, TextAnchor.MiddleLeft, new Color(0.6f, 0.95f, 0.7f));
            UIFactory.Place((RectTransform)coverText.transform, 0f, -650f, 700f, 50f);

            ammoText = UIFactory.Label(hudRoot.transform, "AmmoText", "0 / 0", 44, TextAnchor.MiddleRight, Color.white);
            UIFactory.Place((RectTransform)ammoText.transform, 300f, -780f, 420f, 60f);

            weaponText = UIFactory.Label(hudRoot.transform, "WeaponText", "", 30, TextAnchor.MiddleRight, new Color(1f, 1f, 1f, 0.8f));
            UIFactory.Place((RectTransform)weaponText.transform, 300f, -730f, 420f, 40f);

            scoreText = UIFactory.Label(hudRoot.transform, "ScoreText", "", 40, TextAnchor.MiddleLeft, Color.white);
            UIFactory.Place((RectTransform)scoreText.transform, -280f, 840f, 500f, 60f);

            timerText = UIFactory.Label(hudRoot.transform, "TimerText", "", 44, TextAnchor.MiddleCenter, Color.white);
            UIFactory.Place((RectTransform)timerText.transform, 0f, 840f, 300f, 60f);
        }

        void BuildDeathOverlay(Transform canvas)
        {
            deathOverlay = UIFactory.Panel(canvas, "DeathOverlay", new Color(0.3f, 0f, 0f, 0.45f), true, false);
            deathText = UIFactory.Label(deathOverlay.transform, "DeathText", "ELIMINATED", 64, TextAnchor.MiddleCenter, Color.white);
            UIFactory.Place((RectTransform)deathText.transform, 0f, 60f, 900f, 120f);

            Text hint = UIFactory.Label(deathOverlay.transform, "DeathHint", "", 30, TextAnchor.MiddleCenter, new Color(1f, 1f, 1f, 0.8f));
            UIFactory.Place((RectTransform)hint.transform, 0f, -40f, 900f, 90f);
        }

        void BuildRoundEnd(Transform canvas)
        {
            roundEndPanel = UIFactory.Panel(canvas, "RoundEndPanel", new Color(0f, 0f, 0f, 0.75f), true, true);
            roundEndText = UIFactory.Label(roundEndPanel.transform, "RoundEndText", "", 60, TextAnchor.MiddleCenter, Color.white);
            UIFactory.Place((RectTransform)roundEndText.transform, 0f, 220f, 940f, 240f);

            backButton = UIFactory.Button(roundEndPanel.transform, "BackButton", "BACK TO LOBBY", null, new Color(0.25f, 0.45f, 0.7f, 0.95f));
            UIFactory.Place((RectTransform)backButton.transform, 0f, -120f, 640f, 140f);
            backButton.onClick.AddListener(delegate
            {
                if (GameSession.Instance != null) GameSession.Instance.BackToLobbyServer();
            });
        }

        public void ShowPlaying()
        {
            if (hudRoot != null) hudRoot.SetActive(true);
            if (roundEndPanel != null) roundEndPanel.SetActive(false);
        }

        public void HidePlaying()
        {
            if (hudRoot != null) hudRoot.SetActive(false);
            if (deathOverlay != null) deathOverlay.SetActive(false);
        }

        public void ShowRoundEnd(int winnerTeam)
        {
            HidePlaying();
            if (roundEndPanel == null) return;

            roundEndPanel.SetActive(true);
            if (roundEndText != null)
            {
                if (winnerTeam < 0) roundEndText.text = "DRAW";
                else roundEndText.text = (winnerTeam == 0 ? "RED TEAM WINS" : "BLUE TEAM WINS");
            }
            if (backButton != null)
            {
                bool isHost = GameApp.Instance != null && GameApp.Instance.Lan != null && GameApp.Instance.Lan.IsServer;
                backButton.gameObject.SetActive(isHost);
            }
        }

        public void HideRoundEnd()
        {
            if (roundEndPanel != null) roundEndPanel.SetActive(false);
        }

        public void FlashHitMarker()
        {
            hitMarkerUntil = Time.time + 0.12f;
        }

        void Update()
        {
            if (hitMarker != null) hitMarker.SetActive(Time.time < hitMarkerUntil);
            if (hudRoot == null || !hudRoot.activeSelf) return;

            NetworkPlayer me = GameApp.Instance != null ? GameApp.Instance.LocalPlayer : null;
            GameSession session = GameSession.Instance;

            if (session != null)
            {
                if (scoreText != null) scoreText.text = "RED " + session.ScoreTeamA.Value + " : " + session.ScoreTeamB.Value + " BLUE";
                if (timerText != null)
                {
                    float timeLeft = Mathf.Max(0f, session.TimeLeft.Value);
                    int minutes = Mathf.FloorToInt(timeLeft / 60f);
                    int seconds = Mathf.FloorToInt(timeLeft - minutes * 60f);
                    timerText.text = minutes.ToString("00") + ":" + seconds.ToString("00");
                }
            }

            if (me == null) return;

            if (healthFill != null) healthFill.fillAmount = Mathf.Clamp01(me.Health.Value / GameRules.MaxHealth);
            if (healthText != null) healthText.text = "HP " + Mathf.RoundToInt(me.Health.Value);
            if (ammoText != null)
            {
                int magazine = me.Weapon != null ? me.Weapon.magazineSize : 0;
                ammoText.text = me.Ammo.Value + " / " + magazine;
            }
            if (weaponText != null) weaponText.text = me.Weapon != null ? me.Weapon.displayName.ToUpper() : "";
            if (coverText != null)
            {
                if (!me.Alive.Value) coverText.text = "";
                else coverText.text = me.InCover.Value ? "IN COVER - REGENERATING" : "";
            }

            if (deathOverlay != null)
            {
                bool dead = !me.Alive.Value && session != null && session.Phase.Value == GameSession.PhasePlaying;
                if (deathOverlay.activeSelf != dead) deathOverlay.SetActive(dead);
                if (dead && deathText != null) deathText.text = "ELIMINATED";
            }
        }
    }
}
