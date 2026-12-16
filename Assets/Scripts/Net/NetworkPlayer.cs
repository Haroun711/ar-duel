using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using ARDuel.Bootstrap;
using ARDuel.Core;
using ARDuel.Gameplay;
using ARDuel.Player;
using ARDuel.UI;
using ARDuel.Weapons;

namespace ARDuel.Net
{
    /// <summary>
    /// One phone in the match. The server (host phone) owns health, ammo, damage,
    /// cover and score. The owner of this object only reports where the phone is and
    /// where it is aiming.
    /// </summary>
    public class NetworkPlayer : NetworkBehaviour
    {
        public static readonly List<NetworkPlayer> All = new List<NetworkPlayer>();

        public NetworkVariable<int> Team = new NetworkVariable<int>(0);
        public NetworkVariable<bool> Ready = new NetworkVariable<bool>(false);
        public NetworkVariable<Vector3> PoseLocal = new NetworkVariable<Vector3>(Vector3.zero);
        public NetworkVariable<float> Yaw = new NetworkVariable<float>(0f);
        public NetworkVariable<float> Health = new NetworkVariable<float>(GameRules.MaxHealth);
        public NetworkVariable<bool> Alive = new NetworkVariable<bool>(false);
        public NetworkVariable<int> WeaponId = new NetworkVariable<int>(1);
        public NetworkVariable<int> Ammo = new NetworkVariable<int>(0);
        public NetworkVariable<bool> InCover = new NetworkVariable<bool>(false);
        public NetworkVariable<int> Kills = new NetworkVariable<int>(0);
        public NetworkVariable<int> Deaths = new NetworkVariable<int>(0);

        // Server-only bookkeeping. Never read these on a client.
        float lastShotServer;
        float lastDamageServer;
        float reloadDoneServer;
        float respawnServer;
        float nextCoverCheckServer;
        float lastPoseSend;

        public WeaponDefinition Weapon
        {
            get { return WeaponLibrary.ByIndex(WeaponId.Value); }
        }

        public bool IsLocalPlayer
        {
            get { return IsSpawned && IsOwner; }
        }

        public override void OnNetworkSpawn()
        {
            if (!All.Contains(this)) All.Add(this);

            if (IsServer)
            {
                Team.Value = PickBalancedTeamServer();
                Health.Value = GameRules.MaxHealth;
                Alive.Value = true;
                WeaponId.Value = 1;
                Ammo.Value = Weapon != null ? Weapon.magazineSize : 0;
                PoseLocal.Value = Vector3.zero;
                Yaw.Value = 0f;
                InCover.Value = false;
                Kills.Value = 0;
                Deaths.Value = 0;
            }
        }

        public override void OnNetworkDespawn()
        {
            All.Remove(this);
        }

        int PickBalancedTeamServer()
        {
            int teamA = 0;
            int teamB = 0;
            for (int i = 0; i < All.Count; i++)
            {
                NetworkPlayer other = All[i];
                if (other == null || other == this) continue;
                if (other.Team.Value == 0) teamA++;
                else teamB++;
            }
            return teamA <= teamB ? 0 : 1;
        }

        void Update()
        {
            if (!IsSpawned) return;
            if (IsServer) ServerTick();
            if (IsOwner) OwnerTick();
        }

        void OwnerTick()
        {
            if (!SharedOrigin.Ready) return;
            if (GameApp.Instance == null || GameApp.Instance.ArCamera == null) return;
            if (Time.time - lastPoseSend < GameRules.PoseSendInterval) return;
            lastPoseSend = Time.time;

            Transform cameraTransform = GameApp.Instance.ArCamera.transform;
            SharedOrigin origin = SharedOrigin.Instance;

            Vector3 localPosition = origin.ToLocal(cameraTransform.position);
            Vector3 localForward = origin.DirToLocal(cameraTransform.forward);
            localForward.y = 0f;
            float yaw = Yaw.Value;
            if (localForward.sqrMagnitude > 0.0001f)
            {
                yaw = Quaternion.LookRotation(localForward.normalized, Vector3.up).eulerAngles.y;
            }

            SubmitPoseServerRpc(localPosition, yaw);
        }

        [ServerRpc]
        void SubmitPoseServerRpc(Vector3 localPosition, float yaw)
        {
            PoseLocal.Value = localPosition;
            Yaw.Value = yaw;
        }

        void ServerTick()
        {
            float now = Time.time;

            if (!Alive.Value)
            {
                if (respawnServer > 0f && now >= respawnServer) RespawnServer();
                return;
            }

            if (reloadDoneServer > 0f && now >= reloadDoneServer)
            {
                reloadDoneServer = 0f;
                Ammo.Value = Weapon != null ? Weapon.magazineSize : 0;
            }

            if (now >= nextCoverCheckServer)
            {
                nextCoverCheckServer = now + GameRules.CoverCheckInterval;
                InCover.Value = IsInCoverServer();
            }

            if (InCover.Value && now - lastDamageServer >= GameRules.RegenDelaySeconds && Health.Value < GameRules.MaxHealth)
            {
                Health.Value = Mathf.Min(GameRules.MaxHealth, Health.Value + GameRules.RegenPerSecond * Time.deltaTime);
            }
        }

        /// <summary>True when at least one enemy has no line of sight to this player's chest.</summary>
        bool IsInCoverServer()
        {
            if (!SharedOrigin.Ready) return false;

            Vector3 chest = ChestWorldServer();
            for (int i = 0; i < All.Count; i++)
            {
                NetworkPlayer enemy = All[i];
                if (enemy == null || enemy == this) continue;
                if (!enemy.Alive.Value) continue;
                if (enemy.Team.Value == Team.Value) continue;

                RaycastHit hit;
                if (Physics.Linecast(enemy.EyeWorldServer(), chest, out hit, ~0, QueryTriggerInteraction.Ignore))
                {
                    if (hit.collider.GetComponentInParent<CoverProp>() != null) return true;
                }
            }
            return false;
        }

        public Vector3 EyeWorldServer()
        {
            return SharedOrigin.Instance.ToWorld(PoseLocal.Value + Vector3.up * 1.55f);
        }

        public Vector3 ChestWorldServer()
        {
            return SharedOrigin.Instance.ToWorld(PoseLocal.Value + Vector3.up * 1.0f);
        }

        public void ApplyDamageServer(float amount, NetworkPlayer attacker)
        {
            if (!IsServer || !Alive.Value) return;

            Health.Value = Mathf.Max(0f, Health.Value - amount);
            lastDamageServer = Time.time;

            if (Health.Value > 0f) return;

            Alive.Value = false;
            Deaths.Value = Deaths.Value + 1;
            respawnServer = Time.time + GameRules.RespawnSeconds;

            if (attacker != null && attacker != this)
            {
                attacker.Kills.Value = attacker.Kills.Value + 1;
                attacker.NotifyHitClientRpc();
                if (GameSession.Instance != null) GameSession.Instance.AddScoreServer(attacker.Team.Value);
            }
        }

        void RespawnServer()
        {
            respawnServer = 0f;
            lastDamageServer = 0f;
            reloadDoneServer = 0f;
            Health.Value = GameRules.MaxHealth;
            Alive.Value = true;
            Ammo.Value = Weapon != null ? Weapon.magazineSize : 0;
        }

        public void ResetForRoundServer()
        {
            if (!IsServer) return;
            Health.Value = GameRules.MaxHealth;
            Alive.Value = true;
            Ammo.Value = Weapon != null ? Weapon.magazineSize : 0;
            Kills.Value = 0;
            Deaths.Value = 0;
            InCover.Value = false;
            respawnServer = 0f;
            reloadDoneServer = 0f;
            lastDamageServer = 0f;
            lastShotServer = 0f;
        }

        [ServerRpc]
        public void ShootServerRpc(Vector3 aimOriginLocal, Vector3 aimDirectionLocal)
        {
            if (!IsServer || !Alive.Value) return;
            if (!SharedOrigin.Ready) return;

            WeaponDefinition weapon = Weapon;
            if (weapon == null) return;
            if (reloadDoneServer > 0f && Time.time < reloadDoneServer) return;
            if (Time.time - lastShotServer < weapon.SecondsPerShot) return;
            if (Ammo.Value <= 0) return;

            lastShotServer = Time.time;
            Ammo.Value = Ammo.Value - 1;

            SharedOrigin origin = SharedOrigin.Instance;
            Vector3 from = origin.ToWorld(aimOriginLocal);
            Vector3 direction = origin.DirToWorld(aimDirectionLocal);
            if (direction.sqrMagnitude < 0.0001f) return;
            direction.Normalize();

            if (weapon.spreadDegrees > 0f)
            {
                Vector3 axis = Random.onUnitSphere;
                direction = Quaternion.AngleAxis(Random.Range(-weapon.spreadDegrees, weapon.spreadDegrees), axis) * direction;
            }

            RaycastHit[] hits = Physics.RaycastAll(from, direction, weapon.rangeMeters, ~0, QueryTriggerInteraction.Ignore);
            if (hits == null || hits.Length == 0) return;
            System.Array.Sort(hits, delegate(RaycastHit a, RaycastHit b) { return a.distance.CompareTo(b.distance); });

            for (int i = 0; i < hits.Length; i++)
            {
                NetworkPlayer target = hits[i].collider.GetComponentInParent<NetworkPlayer>();
                if (target == null) return;          // a crate or other geometry blocked the shot
                if (target == this) continue;        // ignore our own collider
                if (!target.Alive.Value) return;
                if (target.Team.Value == Team.Value) return;   // no friendly fire

                target.ApplyDamageServer(weapon.damage, this);
                NotifyHitClientRpc();
                return;
            }
        }

        [ServerRpc]
        public void ReloadServerRpc()
        {
            if (!IsServer || !Alive.Value) return;
            if (reloadDoneServer > 0f) return;
            WeaponDefinition weapon = Weapon;
            if (weapon == null) return;
            if (Ammo.Value >= weapon.magazineSize) return;
            reloadDoneServer = Time.time + weapon.reloadSeconds;
        }

        [ServerRpc]
        public void SetReadyServerRpc(bool ready)
        {
            if (!IsServer) return;
            Ready.Value = ready;
        }

        [ServerRpc]
        public void CycleTeamServerRpc()
        {
            if (!IsServer) return;
            int wanted = Team.Value == 0 ? 1 : 0;
            int count = 0;
            for (int i = 0; i < All.Count; i++)
            {
                NetworkPlayer other = All[i];
                if (other == null || other == this) continue;
                if (other.Team.Value == wanted) count++;
            }
            if (count >= GameRules.MaxPlayersPerTeam) return;
            Team.Value = wanted;
        }

        [ServerRpc]
        public void CycleWeaponServerRpc()
        {
            if (!IsServer) return;
            int count = WeaponLibrary.Count;
            if (count <= 0) return;
            WeaponId.Value = (WeaponId.Value + 1) % count;
            Ammo.Value = Weapon != null ? Weapon.magazineSize : 0;
            reloadDoneServer = 0f;
        }

        [ClientRpc]
        void NotifyHitClientRpc()
        {
            if (IsOwner && HudView.Instance != null) HudView.Instance.FlashHitMarker();
        }
    }
}
