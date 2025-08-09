using System;

namespace UnityAndroidBluetooth
{
    public class MessageReceivedEventArgs : EventArgs
    {
        public BluetoothDevice Sender { get; }
        public string Message { get; }

        public MessageReceivedEventArgs(BluetoothDevice sender, string message)
        {
            Sender = sender;
            Message = message;
        }
    }

    public class ClientConnectedEventArgs : EventArgs
    {
        public BluetoothDevice Device { get; }

        public ClientConnectedEventArgs(BluetoothDevice device)
        {
            Device = device;
        }
    }

    public class ClientDisconnectedEventArgs : EventArgs
    {
        public BluetoothDevice Device { get; }

        public ClientDisconnectedEventArgs(BluetoothDevice device)
        {
            Device = device;
        }
    }

    public class ServerStateChangedEventArgs : EventArgs
    {
        public ServerState State { get; set; }
    }

    public class DeviceInfoEventArgs : EventArgs
    {
        public BluetoothDevice Device { get; set; }
    }

    public enum ServerState
    {
        STOPPED,
        LISTENING,
        NOT_LISTENING
    }

    // ส่วนเพิ่มเติมสำหรับ Bluetooth state และ mode โดยไม่ซ้ำกับที่มีอยู่แล้ว
    public enum BluetoothMode
    {
        NONE,
        CONNECTABLE,
        DISCOVERABLE
    }

    public class BluetoothStateChangedEventArgs : EventArgs
    {
        public bool IsOn { get; set; }
        
        public BluetoothStateChangedEventArgs() { }

        public BluetoothStateChangedEventArgs(bool isOn)
        {
            IsOn = isOn;
        }
    }

    public class BluetoothModeChangedEventArgs : EventArgs
    {
        public BluetoothMode Mode { get; set; }
        
        public BluetoothModeChangedEventArgs() { }

        public BluetoothModeChangedEventArgs(BluetoothMode mode)
        {
            Mode = mode;
        }
    }

    // Removed the redundant BluetoothDevice definition
}
