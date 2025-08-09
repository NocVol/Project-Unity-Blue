using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using UnityAndroidBluetooth; // For plugin classes
using BluetoothDeviceAlias = UnityAndroidBluetooth.BluetoothDevice; // Alias for BluetoothDevice
using MessageReceivedEventArgsAlias = UnityAndroidBluetooth.MessageReceivedEventArgs; // Alias for MessageReceivedEventArgs

namespace MyCustomBluetooth
{
    public class BluetoothManager : MonoBehaviour
    {
        public Text statusText;
        public Dropdown deviceDropdown;

        private AndroidJavaObject bluetoothAdapter;
        private List<BluetoothDeviceAlias> discoveredDevices = new List<BluetoothDeviceAlias>();

        public BluetoothClient bluetoothClient { get; private set; }
        public UnityAndroidBluetooth.BluetoothServer bluetoothServer { get; private set; } // Fully qualified

        public event EventHandler<MessageReceivedEventArgsAlias> OnCustomMessageReceived;

        void Start()
        {
            RequestPermissions();
            InitializeBluetooth();
        }

        private void RequestPermissions()
        {
            string[] permissions = {
                "android.permission.BLUETOOTH",
                "android.permission.BLUETOOTH_ADMIN",
                "android.permission.BLUETOOTH_CONNECT",
                "android.permission.BLUETOOTH_SCAN",
                "android.permission.ACCESS_FINE_LOCATION"
            };

            foreach (string permission in permissions)
            {
                if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(permission))
                {
                    UnityEngine.Android.Permission.RequestUserPermission(permission);
                }
            }
        }

        private void InitializeBluetooth()
        {
            using (AndroidJavaClass bluetoothClass = new AndroidJavaClass("android.bluetooth.BluetoothAdapter"))
            {
                bluetoothAdapter = bluetoothClass.CallStatic<AndroidJavaObject>("getDefaultAdapter");
            }

            if (bluetoothAdapter == null)
            {
                UpdateStatus("Bluetooth is not supported on this device.");
                return;
            }

            if (!bluetoothAdapter.Call<bool>("isEnabled"))
            {
                EnableBluetooth();
            }
            else
            {
                UpdateStatus("Bluetooth is enabled.");
            }

            bluetoothClient.MessageReceived += (sender, e) =>
            {
                OnCustomMessageReceived?.Invoke(this, e);
            };
        }

        private void EnableBluetooth()
        {
            using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            {
                AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                AndroidJavaObject intent = new AndroidJavaObject("android.content.Intent", "android.bluetooth.adapter.action.REQUEST_ENABLE");
                currentActivity.Call("startActivityForResult", intent, 1);
            }
            UpdateStatus("Prompting user to enable Bluetooth...");
        }

        public void StartScan()
        {
            if (bluetoothAdapter == null || !bluetoothAdapter.Call<bool>("isEnabled"))
            {
                UpdateStatus("Bluetooth is disabled or not initialized.");
                return;
            }

            discoveredDevices.Clear();
            deviceDropdown.ClearOptions();

            bluetoothAdapter.Call("startDiscovery");
            UpdateStatus("Scanning for devices...");
        }

        public void ConnectToDevice(string deviceAddress)
        {
            if (string.IsNullOrEmpty(deviceAddress))
            {
                UpdateStatus("Invalid device address.");
                return;
            }

            try
            {
                AndroidJavaObject device = bluetoothAdapter.Call<AndroidJavaObject>("getRemoteDevice", deviceAddress);
                bluetoothClient.ConnectToServer(deviceAddress);
                UpdateStatus($"Connecting to device: {deviceAddress}");
            }
            catch (Exception e)
            {
                UpdateStatus($"Failed to connect: {e.Message}");
            }
        }

        private void UpdateStatus(string message)
        {
            if (statusText != null)
            {
                statusText.text = message;
            }
            Debug.Log(message);
        }
    }
}