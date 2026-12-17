using System.Text;
using UnityEngine;
using UnityEngine.UI;
using ARDuel.Bootstrap;
using ARDuel.Core;
using ARDuel.Net;
using NetworkPlayer = ARDuel.Net.NetworkPlayer;

namespace ARDuel.UI
{
    /// <summary>
    /// The three menu screens: place the shared spot, host/join, and the lobby.
    /// </summary>
    public class LobbyUI : MonoBehaviour
    {
        GameObject placingPanel;
        GameObject connectPanel;
        GameObject lobbyPanel;

        Text placingText;
        Text statusText;
        Text addressHintText;
        Text playersText;
        Text teamText;
        Text weaponText;
        Text readyText;

        InputField addressField;
        Button hostButton;
        Button joinButton;
        Button readyButton;
        Button teamButton;
        Button weaponButton;
        Button startButton;

        public void Build(Transform canvas)
        {
            BuildPlacing(canvas);
            BuildConnect(canvas);
            BuildLobby(canvas);
            HideAll();
        }

        void BuildPlacing(Transform canvas)
        {
            placingPanel = UIFactory.Panel(canvas, "PlacingPanel", new Color(0f, 0f, 0f, 0.35f), true, false);

            placingText = UIFactory.Label(placingPanel.transform, "Instruction",
                "AR Duel v" + BuildInfo.Version + "\nAim the phone at the floor and tap the marker on the ground.\nEvery player must tap the SAME spot.",
                34, TextAnchor.MiddleCenter, Color.white);
            UIFactory.Place((RectTransform)placingText.transform, 0f, 620f, 940f, 220f);

            Text note = UIFactory.Label(placingPanel.transform, "Note",
                "Stand roughly in the same place and face the same way when you tap.",
                26, TextAnchor.MiddleCenter, new Color(1f, 1f, 1f, 0.8f));
            UIFactory.Place((RectTransform)note.transform, 0f, 470f, 900f, 120f);
        }

        void BuildConnect(Transform canvas)
        {
            connectPanel = UIFactory.Panel(canvas, "ConnectPanel", new Color(0f, 0f, 0f, 0.62f), true, true);

            Text title = UIFactory.Label(connectPanel.transform, "Title", "AR DUEL", 72, TextAnchor.MiddleCenter, Color.white);
            UIFactory.Place((RectTransform)title.transform, 0f, 640f, 900f, 120f);

            Text subtitle = UIFactory.Label(connectPanel.transform, "Subtitle",
                "Same Wi-Fi network. One phone hosts, the rest join.  \u00b7  v" + BuildInfo.Version, 28, TextAnchor.MiddleCenter, new Color(1f, 1f, 1f, 0.8f));
            UIFactory.Place((RectTransform)subtitle.transform, 0f, 540f, 900f, 90f);

            hostButton = UIFactory.Button(connectPanel.transform, "HostButton", "HOST A GAME", null, new Color(0.2f, 0.55f, 0.3f, 0.95f));
            UIFactory.Place((RectTransform)hostButton.transform, 0f, 330f, 640f, 140f);

            addressField = UIFactory.Field(connectPanel.transform, "AddressField", "host phone address, e.g. 192.168.1.20", "");
            UIFactory.Place((RectTransform)addressField.transform, 0f, 120f, 720f, 120f);

            joinButton = UIFactory.Button(connectPanel.transform, "JoinButton", "JOIN A GAME", null, new Color(0.22f, 0.4f, 0.75f, 0.95f));
            UIFactory.Place((RectTransform)joinButton.transform, 0f, -60f, 640f, 140f);

            statusText = UIFactory.Label(connectPanel.transform, "Status", "", 26, TextAnchor.MiddleCenter, new Color(1f, 0.9f, 0.6f));
            UIFactory.Place((RectTransform)statusText.transform, 0f, -230f, 900f, 120f);

            addressHintText = UIFactory.Label(connectPanel.transform, "AddressHint", "", 26, TextAnchor.MiddleCenter, new Color(1f, 1f, 1f, 0.75f));
            UIFactory.Place((RectTransform)addressHintText.transform, 0f, -420f, 900f, 160f);
        }

        void BuildLobby(Transform canvas)
        {
            lobbyPanel = UIFactory.Panel(canvas, "LobbyPanel", new Color(0f, 0f, 0f, 0.62f), true, true);

            Text title = UIFactory.Label(lobbyPanel.transform, "Title", "LOBBY", 64, TextAnchor.MiddleCenter, Color.white);
            UIFactory.Place((RectTransform)title.transform, 0f, 700f, 900f, 110f);

            playersText = UIFactory.Label(lobbyPanel.transform, "Players", "", 30, TextAnchor.UpperLeft, Color.white);
            UIFactory.Place((RectTransform)playersText.transform, 0f, 330f, 860f, 520f);

            teamButton = UIFactory.Button(lobbyPanel.transform, "TeamButton", "TEAM", null, new Color(0.35f, 0.35f, 0.4f, 0.95f));
            UIFactory.Place((RectTransform)teamButton.transform, -230f, 0f, 420f, 130f);
            teamText = teamButton.GetComponentInChildren<Text>();

            weaponButton = UIFactory.Button(lobbyPanel.transform, "WeaponButton", "WEAPON", null, new Color(0.35f, 0.35f, 0.4f, 0.95f));
            UIFactory.Place((RectTransform)weaponButton.transform, 230f, 0f, 420f, 130f);
            weaponText = weaponButton.GetComponentInChildren<Text>();

            readyButton = UIFactory.Button(lobbyPanel.transform, "ReadyButton", "READY", null, new Color(0.2f, 0.55f, 0.3f, 0.95f));
            UIFactory.Place((RectTransform)readyButton.transform, 0f, -160f, 640f, 140f);
            readyText = readyButton.GetComponentInChildren<Text>();

            startButton = UIFactory.Button(lobbyPanel.transform, "StartButton", "START ROUND", null, new Color(0.75f, 0.45f, 0.15f, 0.95f));
            UIFactory.Place((RectTransform)startButton.transform, 0f, -340f, 640f, 140f);

            Text hint = UIFactory.Label(lobbyPanel.transform, "Hint",
                "Host: share the address above with the other phones.", 24, TextAnchor.MiddleCenter, new Color(1f, 1f, 1f, 0.7f));
            UIFactory.Place((RectTransform)hint.transform, 0f, -520f, 900f, 100f);
        }

        public void HideAll()
        {
            if (placingPanel != null) placingPanel.SetActive(false);
            if (connectPanel != null) connectPanel.SetActive(false);
            if (lobbyPanel != null) lobbyPanel.SetActive(false);
        }

        public void ShowPlacing()
        {
            HideAll();
            if (placingPanel != null) placingPanel.SetActive(true);
        }

        public void ShowConnect()
        {
            HideAll();
            if (connectPanel != null) connectPanel.SetActive(true);
            if (hostButton != null)
            {
                hostButton.onClick.RemoveAllListeners();
                hostButton.onClick.AddListener(delegate { GameApp.Instance.HostGame(); });
            }
            if (joinButton != null)
            {
                joinButton.onClick.RemoveAllListeners();
                joinButton.onClick.AddListener(delegate { GameApp.Instance.JoinGame(addressField != null ? addressField.text : ""); });
            }
            if (addressHintText != null)
            {
                addressHintText.text = "Host phone: tap HOST, then read the address it shows.\nEveryone else: type that address and tap JOIN.";
            }
        }

        public void ShowLobby()
        {
            HideAll();
            if (lobbyPanel != null) lobbyPanel.SetActive(true);

            if (teamButton != null)
            {
                teamButton.onClick.RemoveAllListeners();
                teamButton.onClick.AddListener(delegate { GameApp.Instance.CycleTeam(); });
            }
            if (weaponButton != null)
            {
                weaponButton.onClick.RemoveAllListeners();
                weaponButton.onClick.AddListener(delegate { GameApp.Instance.CycleWeapon(); });
            }
            if (readyButton != null)
            {
                readyButton.onClick.RemoveAllListeners();
                readyButton.onClick.AddListener(delegate { GameApp.Instance.ToggleReady(); });
            }
            if (startButton != null)
            {
                startButton.onClick.RemoveAllListeners();
                startButton.onClick.AddListener(delegate { GameApp.Instance.StartRound(); });
            }
        }

        public void ShowPlaying()
        {
            HideAll();
        }

        void Update()
        {
            if (connectPanel != null && connectPanel.activeSelf && statusText != null &&
                GameApp.Instance != null && GameApp.Instance.Lan != null)
            {
                statusText.text = GameApp.Instance.Lan.StatusMessage;
            }

            if (lobbyPanel == null || !lobbyPanel.activeSelf) return;

            LanConnection lan = GameApp.Instance != null ? GameApp.Instance.Lan : null;
            NetworkPlayer me = GameApp.Instance != null ? GameApp.Instance.LocalPlayer : null;

            if (playersText != null)
            {
                var builder = new StringBuilder();
                builder.AppendLine("Players connected: " + NetworkPlayer.All.Count + " / " + GameRules.MaxPlayers);
                builder.AppendLine();
                for (int i = 0; i < NetworkPlayer.All.Count; i++)
                {
                    NetworkPlayer player = NetworkPlayer.All[i];
                    if (player == null) continue;
                    string team = player.Team.Value == 0 ? "RED" : "BLUE";
                    string weapon = player.Weapon != null ? player.Weapon.displayName : "-";
                    string state = player.Ready.Value ? "READY" : "not ready";
                    string mark = player.IsOwner ? "  <-- you" : "";
                    builder.AppendLine("P" + (player.OwnerClientId + 1) + "   " + team + "   " + weapon + "   " + state + mark);
                }
                if (lan != null && lan.IsServer) builder.AppendLine("\nHost address: " + LanConnection.LocalIPv4() + " : " + GameRules.DefaultPort);
                playersText.text = builder.ToString();
            }

            if (me != null)
            {
                if (teamText != null) teamText.text = me.Team.Value == 0 ? "TEAM: RED" : "TEAM: BLUE";
                if (weaponText != null) weaponText.text = me.Weapon != null ? "GUN: " + me.Weapon.displayName.ToUpper() : "GUN";
                if (readyText != null) readyText.text = me.Ready.Value ? "CANCEL READY" : "READY";
            }

            if (startButton != null)
            {
                bool isHost = lan != null && lan.IsServer;
                startButton.gameObject.SetActive(isHost);
                GameSession session = GameSession.Instance;
                startButton.interactable = isHost && session != null && session.AllPlayersReady();
            }
        }
    }
}
