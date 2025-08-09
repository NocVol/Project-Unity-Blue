using UnityEngine;
using System;
using UnityAndroidBluetooth; // Use the correct namespace for BluetoothDevice
using BluetoothDeviceAlias = UnityAndroidBluetooth.BluetoothDevice; // Alias for BluetoothDevice

namespace UnityAndroidBluetooth
{
    public class ScanCallback : MonoBehaviour
    {
        private BluetoothClient bluetoothClient;

        void Start()
        {
            // สร้างหรือเพิ่ม component BluetoothClient ไปยัง GameObject นี้
            bluetoothClient = gameObject.AddComponent<BluetoothClient>();

            // Subscribe ให้กับ event OnDeviceFound ที่มี delegate Action<BluetoothDevice>
            bluetoothClient.OnDeviceFound += DeviceFound;

            // เริ่มสแกนอุปกรณ์
            bluetoothClient.ScanForDevices();
        }

        // เปลี่ยน signature ให้อยู่ในรูปแบบ Action<BluetoothDevice>
        private void DeviceFound(BluetoothDeviceAlias device)
        {
            if (string.IsNullOrEmpty(device.Address))
            {
                Debug.Log("Bluetooth scan completed.");
                return;
            }

            Debug.Log($"Discovered Bluetooth device: {device.Name} - {device.Address}");
        }

        void OnDestroy()
        {
            if (bluetoothClient != null)
            {
                bluetoothClient.OnDeviceFound -= DeviceFound; // ยกเลิก Subscribe เมื่ออ็อบเจ็กต์ถูกทำลาย
            }
        }
    }
}