using Unity.Netcode;
using UnityEngine;
using ARDuel.Core;

namespace ARDuel.Net
{
    /// <summary>
    /// Round state: lobby, playing, ended. Lives on the server (the host phone) and
    /// replicates to everyone. Scores are per team.
    /// </summary>
    public class GameSession : NetworkBehaviour
    {
        public static GameSession Instance { get; private set; }

        public const int PhaseLobby = 0;
        public const int PhasePlaying = 1;
        public const int PhaseEnded = 2;

        public NetworkVariable<int> Phase = new NetworkVariable<int>(PhaseLobby);
        public NetworkVariable<float> TimeLeft = new NetworkVariable<float>(GameRules.RoundSeconds);
        public NetworkVariable<int> ScoreTeamA = new NetworkVariable<int>(0);
        public NetworkVariable<int> ScoreTeamB = new NetworkVariable<int>(0);
        public NetworkVariable<int> WinnerTeam = new NetworkVariable<int>(-1);

        public override void OnNetworkSpawn()
        {
            Instance = this;
            if (IsServer)
            {
                Phase.Value = PhaseLobby;
                TimeLeft.Value = GameRules.RoundSeconds;
                WinnerTeam.Value = -1;
            }
        }

        public override void OnNetworkDespawn()
        {
            if (Instance == this) Instance = null;
        }

        void Update()
        {
            if (!IsServer || !IsSpawned) return;
            if (Phase.Value != PhasePlaying) return;

            TimeLeft.Value = Mathf.Max(0f, TimeLeft.Value - Time.deltaTime);
            if (TimeLeft.Value <= 0f) EndRoundServer();
        }

        public bool AllPlayersReady()
        {
            bool any = false;
            var players = NetworkPlayer.All;
            for (int i = 0; i < players.Count; i++)
            {
                NetworkPlayer player = players[i];
                if (player == null) continue;
                any = true;
                if (!player.Ready.Value) return false;
            }
            return any;
        }

        public void StartRoundServer()
        {
            if (!IsServer) return;
            if (Phase.Value == PhasePlaying) return;

            ScoreTeamA.Value = 0;
            ScoreTeamB.Value = 0;
            WinnerTeam.Value = -1;
            TimeLeft.Value = GameRules.RoundSeconds;

            var players = NetworkPlayer.All;
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i] != null) players[i].ResetForRoundServer();
            }

            Phase.Value = PhasePlaying;
        }

        public void AddScoreServer(int team)
        {
            if (!IsServer) return;
            if (team == 0) ScoreTeamA.Value = ScoreTeamA.Value + 1;
            else ScoreTeamB.Value = ScoreTeamB.Value + 1;

            if (ScoreTeamA.Value >= GameRules.ScoreToWin || ScoreTeamB.Value >= GameRules.ScoreToWin)
            {
                EndRoundServer();
            }
        }

        public void EndRoundServer()
        {
            if (!IsServer) return;
            if (Phase.Value == PhaseEnded) return;
            Phase.Value = PhaseEnded;
            if (ScoreTeamA.Value == ScoreTeamB.Value) WinnerTeam.Value = -1;
            else WinnerTeam.Value = ScoreTeamA.Value > ScoreTeamB.Value ? 0 : 1;
        }

        public void BackToLobbyServer()
        {
            if (!IsServer) return;
            Phase.Value = PhaseLobby;
            TimeLeft.Value = GameRules.RoundSeconds;
            WinnerTeam.Value = -1;

            var players = NetworkPlayer.All;
            for (int i = 0; i < players.Count; i++)
            {
                NetworkPlayer player = players[i];
                if (player == null) continue;
                player.Ready.Value = false;
                player.ResetForRoundServer();
            }
        }
    }
}
