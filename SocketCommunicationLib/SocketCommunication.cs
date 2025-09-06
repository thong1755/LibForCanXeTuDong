using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace SocketCommunicationLib
{
    public class SocketCommunication
    {
        private Socket _socket;

        private string _deviceIp;

        private int _devicePort;

        private Timer _timer;

        private bool _firstRecei;

        public event Action<uint> OnDataReceived;

        public SocketCommunication(string deviceIp, int devicePort)
        {
            _deviceIp = deviceIp;
            _devicePort = devicePort;
            _firstRecei = true;
        }

        public bool Connect()
        {
            try
            {
                _socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                _socket.Connect(_deviceIp, _devicePort);
                Debug.WriteLine("Successfully connected to the device.");
                SendData(new byte[12]
                {
                170, 1, 118, 4, 0, 254, 254, 254, 254, 70,
                119, 85
                });
                if (CheckResponse())
                {
                    Debug.WriteLine("Correct response received. Connection successful!");
                    _timer = new Timer(SendRequestReadCard, null, 0, 200);
                    return true;
                }

                Debug.WriteLine("Response does not match. Connection failed!");
                _socket.Close();
                return false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Connection error: " + ex.Message);
                return false;
            }
        }

        private bool CheckResponse()
        {
            byte[] array = new byte[1024];
            int num = _socket.Receive(array);
            byte[] array2 = new byte[num];
            Array.Copy(array, array2, num);
            byte[] array3 = new byte[9] { 170, 1, 201, 1, 0, 243, 19, 217, 85 };
            if (array2.Length == array3.Length)
            {
                for (int i = 0; i < array3.Length; i++)
                {
                    if (array2[i] != array3[i])
                    {
                        return false;
                    }
                }

                return true;
            }

            return false;
        }

        public void SendData(byte[] data)
        {
            try
            {
                _socket.Send(data);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error sending data: " + ex.Message);
            }
        }

        public void ListenForData()
        {
            byte[] array = new byte[1024];
            try
            {
                while (true)
                {
                    int num = _socket.Receive(array);
                    byte[] array2 = new byte[num];
                    Array.Copy(array, array2, num);
                    if (array2.Length >= 9)
                    {
                        byte[] array3 = new byte[5] { 170, 1, 200, 16, 0 };
                        bool flag = true;
                        for (int i = 0; i < array3.Length; i++)
                        {
                            if (array2[i] != array3[i])
                            {
                                flag = false;
                                break;
                            }
                        }

                        if (flag)
                        {
                            byte[] array4 = new byte[4];
                            Array.Copy(array2, 5, array4, 0, 4);
                            int num2 = BitConverter.ToInt32(array4, 0);
                            if (_firstRecei)
                            {
                                _firstRecei = false;
                            }
                            else if (num2 != 0)
                            {
                                this.OnDataReceived?.Invoke((uint)num2);
                            }
                        }
                        else
                        {
                            Debug.WriteLine("The first 5 bytes do not match the expected prefix.");
                        }
                    }
                    else
                    {
                        Debug.WriteLine("The response does not contain enough data.");
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error receiving data: " + ex.Message);
            }
        }

        public void CloseConnection()
        {
            _socket?.Close();
            Debug.WriteLine("Connection closed.");
        }

        private void SendRequestReadCard(object state)
        {
            SendData(new byte[8] { 170, 1, 11, 0, 0, 112, 62, 85 });
        }
    }
}
