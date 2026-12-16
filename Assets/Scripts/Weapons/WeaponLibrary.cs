using System.Collections.Generic;
using UnityEngine;

namespace ARDuel.Weapons
{
    /// <summary>
    /// Loads the weapon assets once and hands them out by index. If the assets are
    /// missing for any reason the game falls back to the same numbers in code, so a
    /// broken asset import can never stop the match from starting.
    /// </summary>
    public static class WeaponLibrary
    {
        static WeaponDefinition[] cache;

        public static WeaponDefinition[] All
        {
            get
            {
                if (cache == null || cache.Length == 0) cache = Load();
                return cache;
            }
        }

        static WeaponDefinition[] Load()
        {
            var list = new List<WeaponDefinition>();
            WeaponDefinition[] found = Resources.LoadAll<WeaponDefinition>("Weapons");
            if (found != null && found.Length > 0)
            {
                list.AddRange(found);
                list.Sort(delegate(WeaponDefinition a, WeaponDefinition b) { return a.weaponId.CompareTo(b.weaponId); });
            }

            if (list.Count == 0)
            {
                Debug.LogWarning("[ARDuel] No weapon assets found under Resources/Weapons. Using built-in defaults.");
                list.AddRange(CreateDefaults());
            }

            return list.ToArray();
        }

        public static WeaponDefinition ByIndex(int index)
        {
            WeaponDefinition[] all = All;
            if (all == null || all.Length == 0) return null;
            if (index < 0) index = 0;
            if (index >= all.Length) index = all.Length - 1;
            return all[index];
        }

        public static int Count
        {
            get { return All.Length; }
        }

        public static WeaponDefinition[] CreateDefaults()
        {
            return new[]
            {
                Make(0, "Pistol", 34f, 220f, 8, 1.4f, 0.9f, false, 45f),
                Make(1, "Rifle", 18f, 650f, 30, 2.2f, 1.1f, true, 60f),
                Make(2, "Marksman", 65f, 95f, 5, 2.6f, 0.25f, false, 90f)
            };
        }

        static WeaponDefinition Make(int id, string displayName, float damage, float rpm, int magazine,
                                     float reload, float spread, bool automatic, float range)
        {
            WeaponDefinition weapon = ScriptableObject.CreateInstance<WeaponDefinition>();
            weapon.weaponId = id;
            weapon.displayName = displayName;
            weapon.damage = damage;
            weapon.roundsPerMinute = rpm;
            weapon.magazineSize = magazine;
            weapon.reloadSeconds = reload;
            weapon.spreadDegrees = spread;
            weapon.automatic = automatic;
            weapon.rangeMeters = range;
            return weapon;
        }
    }
}
