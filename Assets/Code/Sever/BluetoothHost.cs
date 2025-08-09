using UnityEngine;
using System;
using System.IO;
using System.Threading.Tasks;

namespace BluetoothExample
{
    public class BluetoothHost : MonoBehaviour
    {
        private AndroidJavaObject bluetoothAdapter;
        private AndroidJavaObject serverSocket;
        private AndroidJavaObject socket;
        private StreamReader reader;
        private StreamWriter writer;

        public event Action<string> OnMessageReceived;

        private const string APP_UUID = "00001101-0000-1000-8000-00805F9B34FB"; // UUID มาตรฐานสำหรับ SPP

        void Start()
        {
            InitializeBluetooth();
        }

        /// <summary>
        /// เริ่มต้น Bluetooth
        /// </summary>
        void InitializeBluetooth()
        {
            using (AndroidJavaClass bluetoothClass = new AndroidJavaClass("android.bluetooth.BluetoothAdapter"))
            {
                bluetoothAdapter = bluetoothClass.CallStatic<AndroidJavaObject>("getDefaultAdapter");
            }

            if (bluetoothAdapter == null)
            {
                Debug.LogError("Bluetooth ไม่รองรับบนอุปกรณ์นี้.");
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

        /// <summary>
        /// ขอให้ผู้ใช้เปิด Bluetooth ถ้ายังไม่ได้เปิด
        /// </summary>
        void EnableBluetooth()
        {
            using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            {
                AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                AndroidJavaObject intent = new AndroidJavaObject("android.content.Intent", "android.bluetooth.adapter.action.REQUEST_ENABLE");
                currentActivity.Call("startActivityForResult", intent, 1);
            }

            // รอให้ผู้ใช้เปิด Bluetooth และเริ่มเซิร์ฟเวอร์
            Invoke("StartServer", 2f); // รอ 2 วินาทีเพื่อให้ผู้ใช้เปิด Bluetooth
        }

        /// <summary>
        /// สร้าง Server Socket และรอการเชื่อมต่อจาก Client
        /// </summary>
        void StartServer()
        {
            if (bluetoothAdapter == null) return;

            if (!bluetoothAdapter.Call<bool>("isEnabled"))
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

        /// <summary>
        /// รอรับการเชื่อมต่อจาก Client
        /// </summary>
        private async void AcceptConnectionsAsync()
        {
            try
            {
                // รอจนกว่าจะมี Client เรียก connect เข้ามา
                socket = await Task.Run(() => serverSocket.Call<AndroidJavaObject>("accept"));
                if (socket != null)
                {
                    Debug.Log("Client เชื่อมต่อแล้ว.");

                    var inputStream = socket.Call<AndroidJavaObject>("getInputStream");
                    var outputStream = socket.Call<AndroidJavaObject>("getOutputStream");

                    reader = new StreamReader(new AndroidJavaStream(inputStream, true));
                    writer = new StreamWriter(new AndroidJavaStream(outputStream, false));

                    ListenForMessagesAsync();
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"เกิดข้อผิดพลาดในการรับการเชื่อมต่อ: {e.Message}");
            }
        }

        /// <summary>
        /// อ่านข้อความจาก Client แบบต่อเนื่อง
        /// </summary>
        private async void ListenForMessagesAsync()
        {
            try
            {
                while (true)
                {
                    string message = await Task.Run(() => reader.ReadLine());
                    if (!string.IsNullOrEmpty(message))
                    {
                        OnMessageReceived?.Invoke(message);
                        Debug.Log($"ได้รับข้อความจาก Client: {message}");
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"เกิดข้อผิดพลาดในการอ่านข้อความ: {e.Message}");
            }
        }

        /// <summary>
        /// ส่งข้อความไปยัง Client
        /// </summary>
        public void SendMessageToClient(string message)
        {
            if (writer != null)
            {
                try
                {
                    writer.WriteLine(message);
                    writer.Flush();
                    Debug.Log($"ส่งข้อความไปยัง Client: {message}");
                }
                catch (Exception e)
                {
                    Debug.LogError($"เกิดข้อผิดพลาดในการส่งข้อความ: {e.Message}");
                }
            }
            else
            {
                Debug.LogError("Writer ยังไม่ได้ถูกตั้งค่า.");
            }
        }

        void OnDestroy()
        {
            try
            {
                if (socket != null)
                {
                    socket.Call("close");
                }
                if (serverSocket != null)
                {
                    serverSocket.Call("close");
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"เกิดข้อผิดพลาดในการปิด Socket: {e.Message}");
            }
        }

        // Helper method เพื่อสร้าง UUID object จาก string
        private AndroidJavaObject CreateUUID(string uuid)
        {
            using (AndroidJavaClass uuidClass = new AndroidJavaClass("java.util.UUID"))
            {
                return uuidClass.CallStatic<AndroidJavaObject>("fromString", uuid);
            }
        }

        // Wrapper สำหรับ InputStream และ OutputStream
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