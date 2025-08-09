using UnityEngine;
using System;
using System.IO;
using System.Threading.Tasks;
using UnityAndroidBluetooth;
using BluetoothDeviceAlias = UnityAndroidBluetooth.BluetoothDevice;
using MessageReceivedEventArgsAlias = UnityAndroidBluetooth.MessageReceivedEventArgs;

namespace UnityAndroidBluetooth
{
    public class BluetoothClient : MonoBehaviour
    {
        private AndroidJavaObject device;
        private AndroidJavaObject socket;
        private StreamReader reader;
        private StreamWriter writer;

        public event EventHandler<MessageReceivedEventArgsAlias> MessageReceived;
        public event Action OnConnected;
        public event Action OnDisconnected;
        public event Action<BluetoothDeviceAlias> OnDeviceFound;

        private const string APP_UUID = "00001101-0000-1000-8000-00805F9B34FB";

        public async void ConnectToServer(string deviceAddress)
        {
            try
            {
                using (AndroidJavaClass bluetoothClass = new AndroidJavaClass("android.bluetooth.BluetoothAdapter"))
                {
                    AndroidJavaObject bluetoothAdapter = bluetoothClass.CallStatic<AndroidJavaObject>("getDefaultAdapter");
                    device = bluetoothAdapter.Call<AndroidJavaObject>("getRemoteDevice", deviceAddress);
                }

                AndroidJavaObject uuidObject = CreateUUID(APP_UUID);
                socket = device.Call<AndroidJavaObject>("createRfcommSocketToServiceRecord", uuidObject);

                await Task.Run(() => socket.Call("connect"));

                Debug.Log("Connected to server successfully.");
                OnConnected?.Invoke();

                var inputStream = socket.Call<AndroidJavaObject>("getInputStream");
                var outputStream = socket.Call<AndroidJavaObject>("getOutputStream");

                reader = new StreamReader(new AndroidJavaStream(inputStream, true));
                writer = new StreamWriter(new AndroidJavaStream(outputStream, false));

                ListenForMessages();
            }
            catch (Exception e)
            {
                Debug.LogError($"Error connecting to server: {e.Message}");
                OnDisconnected?.Invoke();
            }
        }

        private void ListenForMessages()
        {
            Task.Run(() =>
            {
                try
                {
                    while (true)
                    {
                        string message = reader.ReadLine();
                        if (!string.IsNullOrEmpty(message))
                        {
                            MessageReceived?.Invoke(this, new MessageReceivedEventArgsAlias(new BluetoothDeviceAlias("", ""), message));
                            Debug.Log($"Received message: {message}");
                        }
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError($"Error reading messages: {e.Message}");
                }
            });
        }

        public void SendBluetoothMessage(string message)
        {
            if (writer != null)
            {
                try
                {
                    writer.WriteLine(message);
                    writer.Flush();
                    Debug.Log($"Sent message: {message}");
                }
                catch (Exception e)
                {
                    Debug.LogError($"Error sending message: {e.Message}");
                }
            }
            else
            {
                Debug.LogError("Writer is not initialized.");
            }
        }

        public void ScanForDevices()
        {
            if (device == null)
            {
                Debug.LogError("Bluetooth device is not initialized.");
                return;
            }

            Debug.Log("Starting Bluetooth device scan...");
            try
            {
                device.Call("startDiscovery");
                // Simulate device discovery for demonstration purposes
                OnDeviceFound?.Invoke(new BluetoothDeviceAlias("DemoDevice", "00:11:22:33:44:55"));
            }
            catch (Exception e)
            {
                Debug.LogError($"Error starting Bluetooth scan: {e.Message}");
            }
        }

        private AndroidJavaObject CreateUUID(string uuid)
        {
            using (AndroidJavaClass uuidClass = new AndroidJavaClass("java.util.UUID"))
            {
                return uuidClass.CallStatic<AndroidJavaObject>("fromString", uuid);
            }
        }

        private class AndroidJavaStream : Stream
        {
            private AndroidJavaObject javaStream;
            private bool canRead;

            public AndroidJavaStream(AndroidJavaObject javaStream, bool canRead)
            {
                this.javaStream = javaStream;
                this.canRead = canRead;
            }

            public override bool CanRead => canRead;
            public override bool CanSeek => false;
            public override bool CanWrite => !canRead;
            public override long Length => throw new NotSupportedException();
            public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }

            public override void Flush()
            {
                if (!canRead)
                {
                    javaStream.Call("flush");
                }
            }

            public override int Read(byte[] buffer, int offset, int count)
            {
                if (!canRead) throw new NotSupportedException();
                byte[] tempBuffer = javaStream.Call<byte[]>("readNBytes", count);
                Array.Copy(tempBuffer, 0, buffer, offset, tempBuffer.Length);
                return tempBuffer.Length;
            }

            public override void Write(byte[] buffer, int offset, int count)
            {
                if (canRead) throw new NotSupportedException();
                byte[] tempBuffer = new byte[count];
                Array.Copy(buffer, offset, tempBuffer, 0, count);
                javaStream.Call("write", tempBuffer);
            }

            public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
            public override void SetLength(long value) => throw new NotSupportedException();
        }
    }
}