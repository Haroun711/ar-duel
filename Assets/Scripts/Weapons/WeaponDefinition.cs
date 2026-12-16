using UnityEngine;

namespace ARDuel.Weapons
{
    /// <summary>
    /// A weapon the players can pick in the lobby. These live as .asset files in
    /// Assets/Resources/Weapons so the numbers can be tuned without touching code.
    /// </summary>
    [CreateAssetMenu(menuName = "AR Duel/Weapon", fileName = "Weapon")]
    public class WeaponDefinition : ScriptableObject
    {
        [Tooltip("Stable order used to sync the choice over the network. Do not reorder.")]
        public int weaponId = 0;

        public string displayName = "Rifle";

        [Tooltip("Damage per pellet on a body hit.")]
        public float damage = 18f;

        [Tooltip("Rounds per minute. 600 means one shot every 0.1 seconds.")]
        public float roundsPerMinute = 600f;

        public int magazineSize = 30;

        public float reloadSeconds = 2.2f;

        [Tooltip("Random cone, in degrees, added to every shot.")]
        public float spreadDegrees = 0.4f;

        public bool automatic = true;

        public float rangeMeters = 60f;

        public float SecondsPerShot
        {
            get { return 60f / Mathf.Max(1f, roundsPerMinute); }
        }
    }
}
