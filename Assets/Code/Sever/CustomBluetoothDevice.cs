using System;

namespace BluetoothExample
{
    /// <summary>
    /// คลาสสำหรับอ็อบเจ็กต์อุปกรณ์ Bluetooth (Custom)
    /// </summary>
    public class CustomBluetoothDevice
    {
        public string Name { get; private set; }
        public string Address { get; private set; }

        public CustomBluetoothDevice(string name, string address)
        {
            Name = name;
            Address = address;
        }
    }
}
