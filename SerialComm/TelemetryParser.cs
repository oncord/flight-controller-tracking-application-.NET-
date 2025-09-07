using System;
using System.Collections.Generic;

namespace FlightControllerTracker.SerialComm
{
    public class TelemetryParse
    {
        private const byte SYNC_BYTE0 = 0x46;
        private const byte SYNC_BYTE1 = 0x43;
        private const byte EXPECTED_ID = 0x10;
        private const int PACKET_SIZE = 20;

        private List<byte> _buffer = new();

        public event Action<AHRSData> onPacketParsed;

        public void IncomingData(byte[] data)
        {
            _buffer.AddRange(data);
            BufferRead();
        }

        private void BufferRead()
        {
            while (_buffer.Count >= PACKET_SIZE)
            {
                if (_buffer[0] == SYNC_BYTE0 && _buffer[1] == SYNC_BYTE1)
                {
                    // candidate packet
                    byte[] packet = _buffer.GetRange(0, PACKET_SIZE).ToArray();

                    // validate checksum
                    byte expectedChksum = packet[PACKET_SIZE - 1];
                    byte calculatedChksum = CalculateChksum(packet, PACKET_SIZE - 1);

                    if (expectedChksum == calculatedChksum)
                    {
                        // message ID
                        if (packet[2] == EXPECTED_ID)
                        {
                            var model = ParseAHRS(packet);
                            onPacketParsed?.Invoke(model);
                        }

                        _buffer.RemoveRange(0, PACKET_SIZE);
                    }
                    else
                    {
                        Console.WriteLine("checksum mismatch.");
                        _buffer.RemoveAt(0); // discard byte + reparse
                    }
                }
                else
                {
                    _buffer.RemoveAt(0); // discard byte + reparse
                }
            }
        }

        private AHRSData ParseAHRS(byte[] packet)
        {
            using MemoryStream ms = new(packet);
            using BinaryReader br = new(ms);

            br.ReadByte(); // sync0
            br.ReadByte(); // sync1
            br.ReadByte(); // id

            short roll = br.ReadInt16();
            short pitch = br.ReadInt16();
            ushort yaw = br.ReadUInt16();
            short altitude = br.ReadInt16();
            short targetRoll = br.ReadInt16();
            short targetPitch = br.ReadInt16();
            ushort targetYaw = br.ReadUInt16();
            short targetAlt = br.ReadInt16(); // ignored
            byte checksum = br.ReadByte(); // validated

            return new AHRSData
            {
                Roll = roll / 100f,
                Pitch = pitch / 100f,
                Yaw = yaw / 100f,
                Altitude = altitude / 10f,
                TargetRoll = targetRoll / 100f,
                TargetPitch = targetPitch / 100f,
                TargetYaw = targetYaw / 100f
            };
        }

        private byte CalculateChksum(byte[] data, int length)
        {
            byte sum = 0;
            for (int i = 0; i < length; i++)
            {
                sum += data[i];
            }
            return sum;
        }

    }
}