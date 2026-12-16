using System;
using System.Net;
using System.Net.Sockets;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using ARDuel.Core;

namespace ARDuel.Net
{
    /// <summary>
    /// Host / join over the local network only. There is no relay, no matchmaking and
    /// no internet service: the host phone listens on a UDP port and the other phones
    /// connect to its Wi-Fi address.
    /// </summary>
    public class LanConnection : MonoBehaviour
    {
        public NetworkManager Manager { get; private set; }
        public UnityTransport Transport { get; private set; }
        public string StatusMessage = "";

        public event Action Connected;
        public event Action<ulong> ClientConnected;
        public event Action Disconnected;

        public bool IsServer
        {
            get { return Manager != null && Manager.IsServer; }
        }

        public bool IsListening
        {
            get { return Manager != null && Manager.IsListening; }
        }

        public void Initialize(GameObject playerPrefab, GameObject sessionPrefab)
        {
            var go = new GameObject("NetworkManager");

            Manager = go.AddComponent<NetworkManager>();
            Transport = go.AddComponent<UnityTransport>();

            if (Manager.NetworkConfig == null) Manager.NetworkConfig = new NetworkConfig();
            Manager.NetworkConfig.NetworkTransport = Transport;
            Manager.NetworkConfig.PlayerPrefab = playerPrefab;
            Manager.NetworkConfig.EnableSceneManagement = false;
            Manager.NetworkConfig.ConnectionApproval = false;

            if (Manager.NetworkConfig.Prefabs == null)
            {
                Manager.NetworkConfig.Prefabs = new System.Collections.Generic.List<NetworkPrefab>();
            }

            if (sessionPrefab != null && sessionPrefab.GetComponent<NetworkObject>() != null)
            {
                Manager.NetworkConfig.Prefabs.Add(new NetworkPrefab { Prefab = sessionPrefab });
            }

            Manager.OnClientConnectedCallback += HandleClientConnected;
            Manager.OnClientDisconnectCallback += HandleClientDisconnect;
        }

        void OnDestroy()
        {
            if (Manager == null) return;
            Manager.OnClientConnectedCallback -= HandleClientConnected;
            Manager.OnClientDisconnectCallback -= HandleClientDisconnect;
        }

        public bool Host(ushort port)
        {
            if (Manager == null) return false;
            Transport.SetConnectionData("0.0.0.0", port);
            bool started = Manager.StartHost();
            StatusMessage = started ? "Hosting on port " + port : "Could not start hosting";
            return started;
        }

        public bool Join(string address, ushort port)
        {
            if (Manager == null) return false;
            if (string.IsNullOrEmpty(address)) return false;
            Transport.SetConnectionData(address.Trim(), port);
            bool started = Manager.StartClient();
            StatusMessage = started ? "Connecting to " + address.Trim() : "Could not start connecting";
            return started;
        }

        public void Shutdown()
        {
            if (Manager != null && Manager.IsListening) Manager.Shutdown();
            StatusMessage = "Not connected";
        }

        void HandleClientConnected(ulong clientId)
        {
            if (ClientConnected != null) ClientConnected(clientId);
            if (Manager != null && clientId == Manager.LocalClientId && Connected != null) Connected();
        }

        void HandleClientDisconnect(ulong clientId)
        {
            if (Manager == null) return;
            if (clientId != Manager.LocalClientId) return;
            StatusMessage = "Disconnected. Check that both phones are on the same Wi-Fi and the address is right.";
            if (Disconnected != null) Disconnected();
        }

        /// <summary>Best-effort Wi-Fi address to type into the other phones.</summary>
        public static string LocalIPv4()
        {
            try
            {
                IPHostEntry host = Dns.GetHostEntry(Dns.GetHostName());
                for (int i = 0; i < host.AddressList.Length; i++)
                {
                    IPAddress address = host.AddressList[i];
                    if (address.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(address))
                    {
                        return address.ToString();
                    }
                }
            }
            catch (Exception)
            {
                // Fall through to the loopback hint below.
            }
            return "127.0.0.1";
        }
    }
}
