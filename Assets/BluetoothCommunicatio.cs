using UnityEngine;
using System.IO;

public class BluetoothCommunication : MonoBehaviour
{
    private AndroidJavaObject bluetoothSocket;
    private AndroidJavaObject bluetoothAdapter;
    private AndroidJavaObject bluetoothDevice;
    private AndroidJavaObject outputStream;

    void Start()
    {
        ConnectToSocket();
    }

    void ConnectToSocket()
    {
        // Initialize Bluetooth Adapter
        using (AndroidJavaClass bluetoothAdapterClass = new AndroidJavaClass("android.bluetooth.BluetoothAdapter"))
        {
            bluetoothAdapter = bluetoothAdapterClass.CallStatic<AndroidJavaObject>("getDefaultAdapter");
        }

        // Check if Bluetooth is enabled
        if (bluetoothAdapter != null && bluetoothAdapter.Call<bool>("isEnabled"))
        {
            // Connect to a specific Bluetooth device by address (replace with your device address)
            string deviceAddress = "XX:XX:XX:XX:XX:XX"; // Replace with actual Bluetooth address
            bluetoothDevice = bluetoothAdapter.Call<AndroidJavaObject>("getRemoteDevice", deviceAddress);

            // Create RFCOMM socket and connect
            using (AndroidJavaObject socket = bluetoothDevice.Call<AndroidJavaObject>("createRfcommSocketToServiceRecord", new AndroidJavaObject("java.util.UUID", "00001101-0000-1000-8000-00805F9B34FB")))
            {
                bluetoothSocket = socket;
                bluetoothSocket.Call("connect");

                // Get the output stream for communication
                outputStream = bluetoothSocket.Call<AndroidJavaObject>("getOutputStream");
            }
        }
        else
        {
            Debug.Log("Bluetooth is not enabled or device not found.");
        }
    }

    // Use the 'new' keyword to avoid hiding inherited SendMessage method
    public new void SendMessage(string message)
    {
        if (outputStream != null)
        {
            // Convert message to bytes and send over Bluetooth
            byte[] messageBytes = System.Text.Encoding.ASCII.GetBytes(message);
            using (AndroidJavaObject byteArrayOutputStream = new AndroidJavaObject("java.io.ByteArrayOutputStream"))
            {
                byteArrayOutputStream.Call("write", messageBytes, 0, messageBytes.Length);
                outputStream.Call("write", byteArrayOutputStream.Call<byte[]>("toByteArray"));
            }

            Debug.Log("Message sent: " + message);
        }
    }
}
