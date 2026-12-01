using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Fusion;
using Fusion.Sockets;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class BasicSpawner : MonoBehaviour, INetworkRunnerCallbacks
{
    [SerializeField] private NetworkPrefabRef _playerPrefab;
    private readonly Dictionary<PlayerRef, NetworkObject> _spawnedCharacters = new();
    private NetworkRunner _runner;
    private bool _connecting;
    private string _status = "WASD to move";

    private async Task StartGame(GameMode mode, string sessionName = "TestPhoton")
    {
        _connecting = true;
        _status = mode == GameMode.Client ? "Joining session…" : "Starting session…";
        var runnerObject = new GameObject("Fusion Runner");
        var runner = runnerObject.AddComponent<NetworkRunner>();
        _runner = runner;
        runner.ProvideInput = true;
        runner.AddCallbacks(this);

        SceneRef scene = SceneRef.FromIndex(SceneManager.GetActiveScene().buildIndex);
        var sceneInfo = new NetworkSceneInfo();
        sceneInfo.AddSceneRef(scene, LoadSceneMode.Additive);

        try
        {
            var result = await runner.StartGame(new StartGameArgs
            {
                GameMode = mode,
                SessionName = sessionName,
                Scene = sceneInfo,
                SceneManager = runnerObject.AddComponent<NetworkSceneManagerDefault>(),
                EnableClientSessionCreation = false
            });

            if (result.Ok)
            {
                _status = $"{mode}: {sessionName} | WASD to move";
                return;
            }

            _status = $"Connection failed: {result.ShutdownReason}";
            Debug.LogWarning(_status, this);
            Destroy(runnerObject);
            _runner = null;
        }
        catch (Exception exception)
        {
            _status = "Connection failed. See the Console for details.";
            Debug.LogException(exception, this);
            Destroy(runnerObject);
            _runner = null;
        }
        finally
        {
            _connecting = false;
        }
    }

    private void OnGUI()
    {
        GUILayout.BeginArea(new Rect(12, 12, 310, 130), GUI.skin.box);
        GUILayout.Label(_status);
        if (_runner == null && !_connecting)
        {
            if (GUILayout.Button("Host"))
            {
                _ = StartGame(GameMode.Host);
            }
            if (GUILayout.Button("Join"))
            {
                _ = StartGame(GameMode.Client);
            }
        }
        GUILayout.EndArea();
    }
    void INetworkRunnerCallbacks.OnConnectedToServer(NetworkRunner runner) { }
    void INetworkRunnerCallbacks.OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason) { }
    void INetworkRunnerCallbacks.OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token) { }
    void INetworkRunnerCallbacks.OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data) { }
    void INetworkRunnerCallbacks.OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason) { }
    void INetworkRunnerCallbacks.OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken) { }
    void INetworkRunnerCallbacks.OnInput(NetworkRunner runner, NetworkInput input)
    {
        var data = new NetworkInputData();
        Keyboard keyboard = Keyboard.current;

        if (keyboard != null)
        {
            data.Direction.x = (keyboard.dKey.isPressed ? 1 : 0) - (keyboard.aKey.isPressed ? 1 : 0);
            data.Direction.z = (keyboard.wKey.isPressed ? 1 : 0) - (keyboard.sKey.isPressed ? 1 : 0);
        }

        input.Set(data);
    }
    void INetworkRunnerCallbacks.OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input) { }
    void INetworkRunnerCallbacks.OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
    void INetworkRunnerCallbacks.OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
    void INetworkRunnerCallbacks.OnPlayerJoined(NetworkRunner runner, PlayerRef player)
    {
        if (runner.IsServer && !_spawnedCharacters.ContainsKey(player))
        {
            // Creating a spawn location
            Vector3 spawnPosition = new Vector3((player.RawEncoded % runner.Config.Simulation.PlayerCount) * 3, 1, 0);
            // Spawn is the Photon version of Instantiate
            NetworkObject networkPlayerObject = runner.Spawn(_playerPrefab, spawnPosition, Quaternion.identity, player);
            // Save a reference of the spawned player into the Dictionary.
            _spawnedCharacters.Add(player, networkPlayerObject);
        }
    }
    void INetworkRunnerCallbacks.OnPlayerLeft(NetworkRunner runner, PlayerRef player)
    {
        // Try to get the player that left
        if (_spawnedCharacters.TryGetValue(player, out NetworkObject networkObject))
        {
            // Remove from the Network Runner
            runner.Despawn(networkObject);
            // Remove from the Dictionary
            _spawnedCharacters.Remove(player);
        }
    }
    void INetworkRunnerCallbacks.OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress) { }
    void INetworkRunnerCallbacks.OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, ReadOnlySpan<byte> data) { }
    void INetworkRunnerCallbacks.OnSceneLoadDone(NetworkRunner runner) { }
    void INetworkRunnerCallbacks.OnSceneLoadStart(NetworkRunner runner) { }
    void INetworkRunnerCallbacks.OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList) { }
    void INetworkRunnerCallbacks.OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason)
    {
        if (runner == _runner)
        {
            _spawnedCharacters.Clear();
            _runner = null;
            _status = $"Session ended: {shutdownReason}";
        }
    }
}
