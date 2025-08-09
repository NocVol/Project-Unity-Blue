using UnityEngine;
using UnityEngine.UI;
using System;
using MyCustomBluetooth; // Updated namespace
using MyBluetoothManager = MyCustomBluetooth.BluetoothManager; // Alias for BluetoothManager
using BluetoothExample; // Add namespace for CustomBluetoothDevice
using BluetoothDeviceAlias = UnityAndroidBluetooth.BluetoothDevice; // Alias for BluetoothDevice

public class BluetoothUIManager : MonoBehaviour
{
    public Text statusText;
    public Button startServerButton;
    public Button startScanButton;
    public Button connectButton;
    public Dropdown deviceDropdown;
    public PlayerSpawner playerSpawner;

    private MyBluetoothManager bluetoothManager; // Use alias for clarity

    void Start()
    {
        if (statusText == null || startServerButton == null || startScanButton == null || connectButton == null || deviceDropdown == null)
        {
            Debug.LogError("One or more UI components are not assigned in the Inspector.");
            return;
        }

        bluetoothManager = UnityEngine.Object.FindFirstObjectByType<MyBluetoothManager>(); // Use fully qualified name
        if (bluetoothManager == null)
        {
            Debug.LogError("BluetoothManager not found in Scene");
            return;
        }

        startServerButton.onClick.AddListener(() => {
            bluetoothManager.bluetoothServer?.Start();
            UpdateStatus("Server started. Waiting for connections...");
        });

        startScanButton.onClick.AddListener(() => {
            deviceDropdown.ClearOptions();
            bluetoothManager.StartScan();
            UpdateStatus("Scanning for Bluetooth devices...");
        });

        connectButton.onClick.AddListener(ConnectToSelectedDevice);

        bluetoothManager.OnCustomMessageReceived += (sender, e) => {
            UpdateStatus($"Message received: {e.Message}");
        };
    }

    void StartServer()
    {
        bluetoothManager.bluetoothServer?.Start(); // Fixed missing reference
        UpdateStatus("Server started. Waiting for connections...");
    }

    void StartScan()
    {
        deviceDropdown.ClearOptions();
        bluetoothManager.StartScan();
        UpdateStatus("Scanning for Bluetooth devices...");
    }

    void ConnectToSelectedDevice()
    {
        if (deviceDropdown.options.Count > 0)
        {
            string selectedOption = deviceDropdown.options[deviceDropdown.value].text;
            int startIdx = selectedOption.LastIndexOf('(');
            int endIdx = selectedOption.LastIndexOf(')');
            if (startIdx == -1 || endIdx == -1)
            {
                UpdateStatus("Invalid device format.");
                return;
            }
            string address = selectedOption.Substring(startIdx + 1, endIdx - startIdx - 1);
            bluetoothManager.ConnectToDevice(address); // Correct method signature
            UpdateStatus($"Connecting to {selectedOption.Substring(0, startIdx).Trim()}...");
        }
        else
        {
            UpdateStatus("No device selected.");
        }
    }

    void UpdateDeviceDropdown(BluetoothDeviceAlias device)
    {
        if (!string.IsNullOrEmpty(device.Address))
        {
            deviceDropdown.options.Add(new Dropdown.OptionData($"{device.Name} ({device.Address})"));
            deviceDropdown.RefreshShownValue();
        }
        else
        {
            UpdateStatus("Scan completed.");
        }
    }

    void OnClientConnected()
    {
        UpdateStatus("Connected to server.");
        if (playerSpawner != null)
            playerSpawner.SpawnPlayer("Player", UnityEngine.Random.Range(0, playerSpawner.spawnPoints.Length));
    }

    void OnClientDisconnected()
    {
        UpdateStatus("Disconnected from server.");
    }

    public void UpdateStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;
        Debug.Log(message);
    }
}
