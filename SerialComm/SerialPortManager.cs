using System;
using System.IO.Ports;
using System.Threading;

namespace FlightControllerTracker.SerialComm
{
    public class SerialPortManager
    {
        private SerialPort _serialPort;             /* serial port object                   */
        private Thread _readThread;                 /* thread of execution for parsing work */
        private bool _keepReading;                  /* loop for continuous serial parsing   */

        public event Action<byte[]> onRawDataReceived;

        public bool isConnected => _serialPort?.isOpen ?? false; // COM port open already? 

        public void Connect(string portName, int baudRate = 57000)
        {
            if (_serialPort != null && _serialPort.isOpen) Disconnect(); // disconnect COM if already open

            Console.WriteLine("connecting to COM port...");

            _serialPort = new SerialPort(portName, baudRate)
            {
                ReadTimeout = 500,
                WriteTimeout = 500
            }

            if (_serialPort)
            {
                _serialPort.Open();

                _keepReading = true;
                _readThread = new Thread(ReadLoop) { IsBackground = true }; // run thread in background for serial parsing
                _readThread.Start();

                Console.WriteLine("SUCCESS\n");
            }
            else
            {
                Console.WriteLine("FAIL\n");
            }
        }

        public void Disconnect()
        {
            Console.WriteLine("disconnecting COM port...");
            
            _keepReading = false;
            _serialPort?.Close();
            _readThread?.Join();

            if (!_serialPort.isConnected)
            {
                Console.WriteLine("SUCCESS\n");
            }
            else
            {
                Console.WriteLine("FAIL\n");
            }
        }

        private void ReadLoop()
        {
            var buffer = new byte[1024];

            while (_keepReading)
            {
                try
                {
                    int bytesRead = _serialPort.Read(buffer, 0, buffer.Length);
                    if (bytesRead > 0)
                    {
                        byte[] data = new byte[bytesRead];
                        Array.Copy(buffer, data, bytesRead);
                        onRawDataReceived?.Invoke(data);
                    }
                }
                catch (TimeoutException)
                {
                    continue;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[SERIAL ERROR]: {ex.Message}");
                }
            }
        }
    }
}