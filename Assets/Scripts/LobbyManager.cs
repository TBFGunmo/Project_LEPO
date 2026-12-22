using System.Threading.Tasks;
using TMPro;
using Unity.Netcode;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LobbyManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_InputField joinCodeInput;
    [SerializeField] private TMP_Text statusText;

    private ISession currentSession;

    private async void Start()
    {
        UpdateStatus("กำลังเชื่อมต่อ Unity Services...");
        await UnityServices.InitializeAsync();

        if (!AuthenticationService.Instance.IsSignedIn)
        {
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }

        UpdateStatus("พร้อมใช้งาน!");
        Debug.Log($"เข้าสู่ระบบสำเร็จ Player ID: {AuthenticationService.Instance.PlayerId}");
    }

    // ผูกกับปุ่ม CreateRoomBtn (รองรับ 1-4 คน)
    public async void CreateRoom()
    {
        try
        {
            UpdateStatus("กำลังสร้างห้อง...");
            var options = new SessionOptions
            {
                MaxPlayers = 4
            }.WithRelayNetwork();

            currentSession = await MultiplayerService.Instance.CreateSessionAsync(options);
            UpdateStatus($"Join Code: {currentSession.Code}");
            Debug.Log($"สร้างห้องสำเร็จ! Join Code: {currentSession.Code}");
        }
        catch (System.Exception e)
        {
            UpdateStatus($"สร้างห้องไม่สำเร็จ: {e.Message}");
            Debug.LogError(e);
        }
    }

    // ผูกกับปุ่ม JoinRoomBtn
    public async void JoinRoom()
    {
        string code = joinCodeInput != null ? joinCodeInput.text.Trim() : "";
        if (string.IsNullOrEmpty(code))
        {
            UpdateStatus("กรุณากรอก Join Code");
            return;
        }

        try
        {
            UpdateStatus("กำลังเข้าห้อง...");
            currentSession = await MultiplayerService.Instance.JoinSessionByCodeAsync(code);
            UpdateStatus($"เข้าห้องสำเร็จ! ({code})");
        }
        catch (System.Exception e)
        {
            UpdateStatus($"เข้าห้องไม่สำเร็จ: {e.Message}");
            Debug.LogError(e);
        }
    }

    // ผูกกับปุ่ม Start Game (ใช้ตอนมีซีนด่านเกมแล้ว กดได้เฉพาะ Host)
    public void StartGame(string gameplaySceneName)
    {
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsHost)
        {
            NetworkManager.Singleton.SceneManager.LoadScene(gameplaySceneName, LoadSceneMode.Single);
        }
    }

    private void UpdateStatus(string msg)
    {
        if (statusText != null) statusText.text = msg;
        Debug.Log(msg);
    }
}
