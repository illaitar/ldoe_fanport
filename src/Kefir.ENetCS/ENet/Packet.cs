// PORTED_CLASS: ENet.Packet
using System;
using System.Runtime.InteropServices;
using ENetCS.NativeStructs;

namespace ENet
{
    public unsafe struct Packet : IDisposable
    {
        private ENetPacket* _packet;

        public void* Data
        {
            // PORTED_RVA: 0x88b09b8
            get
            {
                CheckCreated();
                return _packet->data;
            }
        }

        public int Length
        {
            // PORTED_RVA: 0x88b0a34
            get
            {
                CheckCreated();
                if ((ulong)_packet->dataLength > int.MaxValue)
                {
                    throw new ENetException(0, "Packet too long!");
                }
                return (int)_packet->dataLength;
            }
        }

        public ENetPacket* NativeData
        {
            // PORTED_RVA: 0x88b0aac
            get => _packet;
        }

        // PORTED_RVA: 0x88b09b0
        public Packet(ENetPacket* packet)
        {
            _packet = packet;
        }

        // PORTED_RVA: 0x88b09dc
        internal void CheckCreated()
        {
            if (_packet == null)
            {
                throw new InvalidOperationException("No native packet.");
            }
        }

        // PORTED_RVA: 0x88b0ab4
        public void Dispose()
        {
            if (_packet != null)
            {
                if (_packet->referenceCount == IntPtr.Zero)
                {
                    Native.enet_packet_destroy(_packet);
                }
                _packet = null;
            }
        }

        // PORTED_RVA: 0x88b0adc
        public void Create(byte[] data, int offset, int length, PacketFlags flags)
        {
            if (data == null)
            {
                throw new ArgumentNullException("data");
            }
            if (offset < 0 || length < 0 || length > data.Length - offset)
            {
                throw new ArgumentOutOfRangeException();
            }
            fixed (byte* ptr = data)
            {
                Create(ptr + offset, length, flags);
            }
        }

        // PORTED_RVA: 0x88b0b94
        public void Create(void* data, int length, PacketFlags flags)
        {
            if (_packet != null)
            {
                throw new InvalidOperationException("Already created.");
            }
            _packet = Native.enet_packet_create(data, (IntPtr)length, flags);
            if (_packet == null)
            {
                throw new ENetException(0, "Packet creation call failed.");
            }
        }

        // PORTED_RVA: 0x88b0c5c
        public void CopyTo(byte[] array)
        {
            if (array == null)
            {
                throw new ArgumentNullException("array");
            }
            CopyTo(array, 0, array.Length);
        }

        // PORTED_RVA: 0x88b0cb8
        public void CopyTo(byte[] array, int offset, int length)
        {
            if (array == null)
            {
                throw new ArgumentNullException("array");
            }
            if (offset < 0 || length < 0 || length > array.Length - offset)
            {
                throw new ArgumentOutOfRangeException();
            }
            CheckCreated();
            if (length > Length - offset)
            {
                throw new ArgumentOutOfRangeException();
            }
            if (length == 0)
            {
                return;
            }
            Marshal.Copy((IntPtr)((byte*)Data + offset), array, offset, length);
        }

        // PORTED_RVA: 0x88b0e00
        public byte[] GetBytes()
        {
            CheckCreated();
            byte[] array = new byte[Length];
            CopyTo(array);
            return array;
        }
    }
}
