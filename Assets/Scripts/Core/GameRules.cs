using UnityEngine;

namespace ARDuel.Core
{
    /// <summary>
    /// Values every device in the match must agree on. Keep this file boring:
    /// changing a number here changes the rules for everyone.
    /// </summary>
    public static class GameRules
    {
        public const int TeamCount = 2;
        public const int MaxPlayersPerTeam = 4;
        public const int MaxPlayers = TeamCount * MaxPlayersPerTeam;

        public const ushort DefaultPort = 7777;

        public const float MaxHealth = 100f;
        public const float RegenPerSecond = 9f;
        public const float RegenDelaySeconds = 4f;
        public const float RespawnSeconds = 3f;

        public const float RoundSeconds = 300f;
        public const int ScoreToWin = 25;

        public const float PoseSendInterval = 0.066f;
        public const float CoverCheckInterval = 0.25f;
    }

    public enum AppPhase
    {
        Placing = 0,
        Connect = 1,
        Lobby = 2,
        Playing = 3,
        Ended = 4
    }
}
