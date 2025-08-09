using System;
using System.Collections.Generic;
using UnityEngine;

namespace BluetoothExample
{
    /// <summary>
    /// คลาสสำหรับอ็อบเจ็กต์อุปกรณ์ Bluetooth
    /// </summary>
    [Serializable]
    public class BluetoothDevice
    {
        public string Name { get; private set; }
        public string Address { get; private set; }

        public BluetoothDevice(string name, string address)
        {
            Name = name;
            Address = address;
        }
    }

    /// <summary>
    /// ตัวจัดการ Bluetooth สำหรับดึงรายชื่ออุปกรณ์ที่จับคู่ไว้
    /// </summary>
    public class BluetoothManager : MonoBehaviour
    {
        private AndroidJavaObject bluetoothAdapter;

        void Start()
        {
            InitializeBluetooth();
        }

        void InitializeBluetooth()
        {
            using (AndroidJavaClass bluetoothClass = new AndroidJavaClass("android.bluetooth.BluetoothAdapter"))
            {
                bluetoothAdapter = bluetoothClass.CallStatic<AndroidJavaObject>("getDefaultAdapter");
            }

            if (bluetoothAdapter == null)
            {
                Debug.LogError("อุปกรณ์นี้ไม่รองรับ Bluetooth.");
                return;
            }

            if (!bluetoothAdapter.Call<bool>("isEnabled"))
            {
                Debug.LogError("Bluetooth ยังไม่ได้เปิดใช้งาน.");
                return;
            }

            List<BluetoothDevice> pairedDevices = GetPairedDevices();
            if (pairedDevices.Count > 0)
            {
                foreach (BluetoothDevice device in pairedDevices)
                {
                    Debug.Log("พบอุปกรณ์ที่จับคู่ไว้: " + device.Name + " (" + device.Address + ")");
                }
            }
            else
            {
                Debug.Log("ไม่พบอุปกรณ์ที่จับคู่ไว้");
            }

            DiscoverDevices();
        }

        List<BluetoothDevice> GetPairedDevices()
        {
            List<BluetoothDevice> devicesList = new List<BluetoothDevice>();
            AndroidJavaObject bondedDevices = bluetoothAdapter.Call<AndroidJavaObject>("getBondedDevices");
            if (bondedDevices == null)
                return devicesList;

            AndroidJavaObject iterator = bondedDevices.Call<AndroidJavaObject>("iterator");
            while (iterator.Call<bool>("hasNext"))
            {
                AndroidJavaObject device = iterator.Call<AndroidJavaObject>("next");
                string name = device.Call<string>("getName");
                string address = device.Call<string>("getAddress");
                devicesList.Add(new BluetoothDevice(name, address));
            }
            return devicesList;
        }

        void DiscoverDevices()
        {
            bluetoothAdapter.Call("startDiscovery");
            bluetoothAdapter.Call("setDiscoveryListener", new BluetoothDiscoveryListener());
        }
    }

    /// <summary>
    /// คลาสที่ใช้สำหรับการค้นหาของอุปกรณ์ Bluetooth
    /// </summary>
    class BluetoothDiscoveryListener : AndroidJavaProxy
    {
        public BluetoothDiscoveryListener() : base("android.bluetooth.BluetoothAdapter$DiscoveryListener") { }

        public void onDeviceFound(AndroidJavaObject device)
        {
            string deviceName = device.Call<string>("getName");
            string deviceAddress = device.Call<string>("getAddress");
            Debug.Log($"พบอุปกรณ์ใหม่: {deviceName} ({deviceAddress})");
        }

        public void onDiscoveryStarted() 
        {
            Debug.Log("เริ่มการค้นหาอุปกรณ์ Bluetooth");
        }

        public void onDiscoveryFinished() 
        {
            Debug.Log("การค้นหาอุปกรณ์ Bluetooth เสร็จสิ้น");
        }
    }

    /// <summary>
    /// Utility class สำหรับช่วยแปลง BluetoothDevice เป็น AndroidJavaObject
    /// </summary>
    public static class BluetoothUtility
    {
        public static AndroidJavaObject ConvertDeviceToJavaObject(BluetoothDevice device)
        {
            // ปรับแก้ค่า parameter ตามที่ระบบ Android ของคุณต้องการ
            AndroidJavaObject javaDevice = new AndroidJavaObject("com.example.Device", device.Address, device.Name);
            return javaDevice;
        }
    }
}
