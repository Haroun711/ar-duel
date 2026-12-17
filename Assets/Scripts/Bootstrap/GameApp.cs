using UnityEngine;
using UnityEngine.EventSystems;
using Unity.Netcode;
using ARDuel.AR;
using ARDuel.Core;
using ARDuel.Gameplay;
using ARDuel.Net;
using ARDuel.UI;
using NetworkPlayer = ARDuel.Net.NetworkPlayer;

namespace ARDuel.Bootstrap
{
    /// <summary>
    /// Entry point. The scene only contains this component: it builds the AR rig,
    /// the shared origin, the cover field, the network manager and the interface.
    /// </summary>
    public class GameApp : MonoBehaviour
    {
        public static GameApp Instance { get; private set; }

        public Camera ArCamera { get; private set; }
        public SharedOrigin Origin { get; private set; }
        public LanConnection Lan { get; private set; }
        public LobbyUI Lobby { get; private set; }
        public HudView Hud { get; private set; }
        public AppPhase Phase { get; private set; }
        ArStatusOverlay status;

        GameObject playerPrefab;
        GameObject sessionPrefab;
        bool sessionSpawned;

        void Awake()
        {
            Instance = this;

            Application.runInBackground = true;
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;

            if (EventSystem.current == null)
            {
                var eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                eventSystem.transform.SetParent(transform, false);
            }

            ArCamera = SceneFactory.BuildArRig();
            SceneFactory.BuildLighting();

            Canvas canvas = UIFactory.CreateCanvas("UI", 10);
            canvas.transform.SetParent(transform, false);

            // Created before the rest of the interface, and inside the same canvas that
            // draws the rest of the text, so a failure further down still leaves a
            // readable line on screen instead of a plain black rectangle.
            status = ArStatusOverlay.Create(canvas.transform);

            Origin = SceneFactory.BuildSharedOrigin();
            CoverField.Build(Origin.transform);

            playerPrefab = Resources.Load<GameObject>("PlayerAvatar");
            sessionPrefab = Resources.Load<GameObject>("SessionState");
            if (playerPrefab == null)
            {
                Debug.LogError("[ARDuel] Resources/PlayerAvatar.prefab is missing. Run 'AR Duel > Rebuild project assets' or rebuild in CI.");
            }

            Lan = gameObject.AddComponent<LanConnection>();
            Lan.Initialize(playerPrefab, sessionPrefab);
            Lan.Connected += HandleConnected;

            Lobby = gameObject.AddComponent<LobbyUI>();
            Lobby.Build(canvas.transform);

            Hud = gameObject.AddComponent<HudView>();
            Hud.Build(canvas.transform);

            Phase = AppPhase.Placing;
            Lobby.ShowPlacing();

            if (status != null) status.BringToFront();

            if (AROriginPlacer.Instance != null) AROriginPlacer.Instance.OnOriginPlaced += HandleOriginPlaced;
        }

        void OnDestroy()
        {
            if (Lan != null) Lan.Connected -= HandleConnected;
            if (AROriginPlacer.Instance != null) AROriginPlacer.Instance.OnOriginPlaced -= HandleOriginPlaced;
            if (Instance == this) Instance = null;
        }

        public NetworkPlayer LocalPlayer
        {
            get
            {
                var players = NetworkPlayer.All;
                for (int i = 0; i < players.Count; i++)
                {
                    if (players[i] != null && players[i].IsOwner) return players[i];
                }
                return null;
            }
        }

        void HandleOriginPlaced(Vector3 worldPosition)
        {
            Phase = AppPhase.Connect;
            Lobby.ShowConnect();
        }

        public void HostGame()
        {
            if (!SharedOrigin.Ready) return;
            Lan.Host(GameRules.DefaultPort);
        }

        public void JoinGame(string address)
        {
            if (!SharedOrigin.Ready) return;
            if (string.IsNullOrEmpty(address) || address.Trim().Length == 0)
            {
                Debug.LogWarning("[ARDuel] Type the host address before joining.");
                return;
            }
            Lan.Join(address, GameRules.DefaultPort);
        }

        void HandleConnected()
        {
            if (sessionSpawned) return;
            sessionSpawned = true;

            if (Lan != null && Lan.IsServer && sessionPrefab != null)
            {
                GameObject sessionObject = Instantiate(sessionPrefab);
                sessionObject.name = "SessionState";
                NetworkObject networkObject = sessionObject.GetComponent<NetworkObject>();
                if (networkObject != null) networkObject.Spawn(true);
            }

            Phase = AppPhase.Lobby;
            Lobby.ShowLobby();
        }

        public void ToggleReady()
        {
            NetworkPlayer me = LocalPlayer;
            if (me == null) return;
            me.SetReadyServerRpc(!me.Ready.Value);
        }

        public void CycleTeam()
        {
            NetworkPlayer me = LocalPlayer;
            if (me == null) return;
            me.CycleTeamServerRpc();
        }

        public void CycleWeapon()
        {
            NetworkPlayer me = LocalPlayer;
            if (me == null) return;
            me.CycleWeaponServerRpc();
        }

        public void StartRound()
        {
            if (GameSession.Instance == null) return;
            if (Lan == null || !Lan.IsServer) return;
            GameSession.Instance.StartRoundServer();
        }

        void Update()
        {
            GameSession session = GameSession.Instance;
            if (session == null) return;

            if (session.Phase.Value == GameSession.PhasePlaying && Phase != AppPhase.Playing)
            {
                Phase = AppPhase.Playing;
                Lobby.ShowPlaying();
                Hud.ShowPlaying();
            }
            else if (session.Phase.Value == GameSession.PhaseEnded && Phase != AppPhase.Ended)
            {
                Phase = AppPhase.Ended;
                Hud.ShowRoundEnd(session.WinnerTeam.Value);
            }
            else if (session.Phase.Value == GameSession.PhaseLobby && Phase == AppPhase.Ended)
            {
                Phase = AppPhase.Lobby;
                Hud.HideRoundEnd();
                Lobby.ShowLobby();
            }
        }
    }
}
