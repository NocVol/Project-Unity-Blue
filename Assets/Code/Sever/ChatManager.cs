using UnityEngine;
using UnityEngine.UI; // Use UnityEngine.UI for legacy Text
using System.Collections;
using System.Collections.Generic;
using System;
using MyCustomBluetooth; // Updated namespace
using MyBluetoothManager = MyCustomBluetooth.BluetoothManager; // Alias for BluetoothManager
using BluetoothExample; // Add namespace for CustomMessageReceivedEventArgs
using MessageReceivedEventArgsAlias = UnityAndroidBluetooth.MessageReceivedEventArgs; // Alias for MessageReceivedEventArgs

public class ChatManager : MonoBehaviour
{
    public InputField inputField;
    public Text chatOutput; // Use legacy Text instead of TextMeshProUGUI
    public ScrollRect scrollRect;
    public Button sendButton;

    private List<string> chatMessages = new List<string>();
    private MyBluetoothManager bluetoothManager; // Use alias for clarity

    void Start()
    {
        if (inputField == null || chatOutput == null || scrollRect == null || sendButton == null)
        {
            Debug.LogError("One or more UI components are not assigned in the Inspector.");
            return;
        }

        chatMessages.Clear();
        UpdateChatOutput();

        bluetoothManager = UnityEngine.Object.FindFirstObjectByType<MyBluetoothManager>(); // Use fully qualified name
        if (bluetoothManager == null)
        {
            Debug.LogError("BluetoothManager not found in Scene");
            return;
        }

        sendButton.onClick.AddListener(OnSendButtonClick);

        bluetoothManager.OnCustomMessageReceived += ReceiveMessageHandler; // Fixed reference
    }

    public void SendMessageToBluetooth(string message)
    {
        if (bluetoothManager != null)
        {
            bluetoothManager.bluetoothClient?.SendMessage(message);
            bluetoothManager.bluetoothServer?.SendMessageToAll(message); // Fixed missing reference
        }
    }

    private void OnSendButtonClick()
    {
        string message = inputField.text.Trim();
        if (!string.IsNullOrEmpty(message))
        {
            AppendMessage($"Me: {message}");
            inputField.text = "";
            SendMessageToBluetooth(message);
        }
    }

    private void AppendMessage(string message)
    {
        chatMessages.Add(message);
        UpdateChatOutput();
        StartCoroutine(ScrollToBottom());
    }

    private void UpdateChatOutput()
    {
        if (chatOutput != null)
        {
            chatOutput.text = string.Join("\n", chatMessages);
        }
        else
        {
            Debug.LogError("Chat output is not assigned.");
        }
    }

    private IEnumerator ScrollToBottom()
    {
        yield return new WaitForEndOfFrame();
        scrollRect.verticalNormalizedPosition = 0f;
    }

    private void ReceiveMessageHandler(object sender, MessageReceivedEventArgsAlias e)
    {
        AppendMessage($"Peer: {e.Message}");
    }

    void OnDestroy()
    {
        if (bluetoothManager != null)
        {
            bluetoothManager.OnCustomMessageReceived -= ReceiveMessageHandler; // Fixed reference
        }
    }
}
