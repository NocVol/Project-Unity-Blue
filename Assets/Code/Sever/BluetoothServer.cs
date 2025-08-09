using UnityEngine;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Collections.Generic;
using MessageReceivedEventArgsAlias = UnityAndroidBluetooth.MessageReceivedEventArgs; // Alias for MessageReceivedEventArgs
using ClientConnectedEventArgsAlias = UnityAndroidBluetooth.ClientConnectedEventArgs; // Alias for ClientConnectedEventArgs
using ClientDisconnectedEventArgsAlias = UnityAndroidBluetooth.ClientDisconnectedEventArgs; // Alias for ClientDisconnectedEventArgs
using BluetoothDeviceAlias = UnityAndroidBluetooth.BluetoothDevice; // Ensure correct alias is used
using UnityAndroidBluetooth; // Use the correct namespace

namespace UnityAndroidBluetooth
{
    public class BluetoothServer : MonoBehaviour
    {
        private AndroidJavaObject bluetoothAdapter;
        private AndroidJavaObject serverSocket;
        private List<AndroidJavaObject> connectedClients = new List<AndroidJavaObject>();

#pragma warning disable CS0436 // Suppress namespace conflict warnings
        public event EventHandler<MessageReceivedEventArgsAlias> MessageReceived;
        public event EventHandler<ClientConnectedEventArgsAlias> ClientConnected;
        public event EventHandler<ClientDisconnectedEventArgsAlias> ClientDisconnected;
#pragma warning restore CS0436
#pragma warning disable CS0067 // Suppress unused event warnings
        public event Action OnClientDisconnected;
        public event Action<string> OnMessageReceived;
#pragma warning restore CS0067

        private const string APP_UUID = "00001101-0000-1000-8000-00805F9B34FB";

        public void Start() // Ensure this method is public
        {
            if (bluetoothAdapter == null || !bluetoothAdapter.Call<bool>("isEnabled"))
            {
                Debug.LogError("Bluetooth is disabled.");
                return;
            }

            try
            {
                AndroidJavaObject uuidObject = CreateUUID(APP_UUID);
                serverSocket = bluetoothAdapter.Call<AndroidJavaObject>(
                    "listenUsingRfcommWithServiceRecord",
                    "UnityBluetooth",
                    uuidObject
                );
                Debug.Log("Server socket created. Waiting for connections...");

                AcceptConnectionsAsync();
            }
            catch (Exception e)
            {
                Debug.LogError($"Error starting server: {e.Message}");
            }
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
                EnableBluetooth();
            }
            else
            {
                StartServer();
            }
        }

        void EnableBluetooth()
        {
            using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            {
                AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                AndroidJavaObject intent = new AndroidJavaObject("android.content.Intent", "android.bluetooth.adapter.action.REQUEST_ENABLE");
                currentActivity.Call("startActivityForResult", intent, 1);
            }
            Invoke("StartServer", 2f);
        }

        void StartServer()
        {
            if (bluetoothAdapter == null || !bluetoothAdapter.Call<bool>("isEnabled"))
            {
                Debug.LogError("Bluetooth ถูกปิดอยู่.");
                return;
            }

            try
            {
                AndroidJavaObject uuidObject = CreateUUID(APP_UUID);
                serverSocket = bluetoothAdapter.Call<AndroidJavaObject>(
                    "listenUsingRfcommWithServiceRecord",
                    "UnityBluetooth",
                    uuidObject
                );
                Debug.Log("สร้าง Server socket แล้ว รอการเชื่อมต่อ...");

                AcceptConnectionsAsync();
            }
            catch (Exception e)
            {
                Debug.LogError($"เกิดข้อผิดพลาดในการเริ่มเซิร์ฟเวอร์: {e.Message}");
            }
        }

        private async void AcceptConnectionsAsync()
        {
            try
            {
                while (true)
                {
                    AndroidJavaObject clientSocket = await Task.Run(() => serverSocket.Call<AndroidJavaObject>("accept"));
                    if (clientSocket != null)
                    {
                        Debug.Log("Client เชื่อมต่อแล้ว.");
                        string clientAddress = clientSocket.Call<AndroidJavaObject>("getRemoteDevice").Call<string>("getAddress");
                        string clientName = clientSocket.Call<AndroidJavaObject>("getRemoteDevice").Call<string>("getName");

                        connectedClients.Add(clientSocket);
                        ClientConnected?.Invoke(this, new ClientConnectedEventArgsAlias(new BluetoothDeviceAlias(clientName, clientAddress)));

                        var inputStream = clientSocket.Call<AndroidJavaObject>("getInputStream");
                        var clientReader = new StreamReader(new AndroidJavaStream(inputStream, true));

                        ListenForMessagesAsync(clientSocket, clientReader);
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"เกิดข้อผิดพลาดในการรับการเชื่อมต่อ: {e.Message}");
            }
        }

        private async void ListenForMessagesAsync(AndroidJavaObject clientSocket, StreamReader clientReader)
        {
            try
            {
                while (true)
                {
                    string message = await Task.Run(() => clientReader.ReadLine());
                    if (!string.IsNullOrEmpty(message))
                    {
                        string clientName = clientSocket.Call<AndroidJavaObject>("getRemoteDevice").Call<string>("getName");
                        string clientAddress = clientSocket.Call<AndroidJavaObject>("getRemoteDevice").Call<string>("getAddress");

                        MessageReceived?.Invoke(this, new MessageReceivedEventArgsAlias(
                            new BluetoothDeviceAlias(clientName, clientAddress), message));
                        Debug.Log($"Received message from Client: {message}");
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Error reading messages: {e.Message}");
                ClientDisconnected?.Invoke(this, new ClientDisconnectedEventArgsAlias(
                    new BluetoothDeviceAlias("", ""))); // Provide a default BluetoothDevice
                clientSocket?.Call("close");
                connectedClients.Remove(clientSocket);
            }
        }

        public void SendMessageToClient(string message, AndroidJavaObject clientSocket)
        {
            try
            {
                var outputStream = clientSocket.Call<AndroidJavaObject>("getOutputStream");
                var clientWriter = new StreamWriter(new AndroidJavaStream(outputStream, false));
                clientWriter.WriteLine(message);
                clientWriter.Flush();
                Debug.Log("ส่งข้อความไปยัง Client: " + message);
            }
            catch (Exception e)
            {
                Debug.LogError($"เกิดข้อผิดพลาดในการส่งข้อความ: {e.Message}");
            }
        }

        public void SendMessageToAllClients(string message)
        {
            foreach (var client in connectedClients)
            {
                SendMessageToClient(message, client);
            }
        }

        public void SendMessageToAll(string message) // Add missing method
        {
            foreach (var client in connectedClients)
            {
                SendMessageToClient(message, client);
            }
        }

        private AndroidJavaObject CreateUUID(string uuidString)
        {
            using (AndroidJavaClass uuidClass = new AndroidJavaClass("java.util.UUID"))
            {
                return uuidClass.CallStatic<AndroidJavaObject>("fromString", uuidString);
            }
        }

        public void StopServer()
        {
            try
            {
                foreach (var client in connectedClients)
                {
                    client?.Call("close");
                }
                serverSocket?.Call("close");
                Debug.Log("หยุดเซิร์ฟเวอร์แล้ว.");
            }
            catch (Exception e)
            {
                Debug.LogError($"เกิดข้อผิดพลาดขณะปิดเซิร์ฟเวอร์: {e.Message}");
            }
        }

        public void Stop()
        {
            try
            {
                // Logic to stop the server
                Debug.Log("Bluetooth server stopped.");
            }
            catch (Exception e)
            {
                Debug.LogError($"Error stopping the Bluetooth server: {e.Message}");
            }
        }

        private void OnDestroy()
        {
            StopServer();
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