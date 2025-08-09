using System;

namespace BluetoothExample
{
    /// <summary>
    /// EventArgs สำหรับข้อความที่รับจาก Bluetooth (Custom)
    /// </summary>
    public class CustomMessageReceivedEventArgs : EventArgs
    {
        public CustomBluetoothDevice Sender { get; private set; }
        public string Message { get; private set; }

        public CustomMessageReceivedEventArgs(CustomBluetoothDevice sender, string message)
        {
            Sender = sender;
            Message = message;
        }
    }
}
