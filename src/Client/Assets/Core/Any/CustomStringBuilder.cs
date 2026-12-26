// PORTED_CLASS: Assets.Core.Any.CustomStringBuilder
using System;
using System.Text;
using Assets.Core.Any.StringFormatter;

namespace Assets.Core.Any
{
    public unsafe class CustomStringBuilder
    {
        private int _length;
        private int _capacity;
        private char[] _data;

        // PORTED_RVA: 0x53189ac
        public CustomStringBuilder(int capacity)
        {
            _capacity = capacity;
            _data = new char[capacity];
        }

        // PORTED_RVA: 0x5318a20
        public CustomStringBuilder(char[] data)
        {
            _data = data;
            _capacity = _data.Length;
        }

        // PORTED_RVA: 0x5318a6c
        public int GetLength()
        {
            return _length;
        }

        // PORTED_RVA: 0x5318a74
        public char[] GetData()
        {
            return _data;
        }

        // PORTED_RVA: 0x5318a7c
        public int CopyData(ref char[] value)
        {
            if (value.Length < _length)
            {
                Array.Resize(ref value, _length);
            }

            for (int i = 0; i < _length; i++)
            {
                value[i] = _data[i];
            }

            return _length;
        }

        // PORTED_RVA: 0x5318b48
        public void Append(char value)
        {
            Resize(1);
            _data[_length++] = value;
        }

        // PORTED_RVA: 0x5318b9c
        private void Resize(int addCount)
        {
            int required = _length + addCount;
            if (required <= _capacity)
            {
                return;
            }

            int doubled = _capacity * 2;
            _capacity = doubled > required ? doubled : required;
            Array.Resize(ref _data, _capacity);
        }

        // PORTED_RVA: 0x5318c14
        public void Append(char[] value)
        {
            Resize(value.Length);
            Array.Copy(value, 0, _data, _length, value.Length);
            _length += value.Length;
        }

        // PORTED_RVA: 0x5318c6c
        public void Append(char* value, int count)
        {
            Resize(count);
            for (int i = 0; i < count; i++)
            {
                _data[_length++] = *value++;
            }
        }

        // PORTED_RVA: 0x5318ce4
        public void RevAppend(char[] value)
        {
            Resize(value.Length);
            for (int i = 0; i < value.Length; i++)
            {
                _data[_length++] = (char)(value[i] ^ 0x35);
            }
        }

        // PORTED_RVA: 0x5318d64
        public void Append(string value)
        {
            Resize(value.Length);
            value.CopyTo(0, _data, _length, value.Length);
            _length += value.Length;
        }

        // PORTED_RVA: 0x5318dbc
        public void Append(char[] value, int runIndex, int count)
        {
            Resize(count);
            Array.Copy(value, runIndex, _data, _length, count);
            _length += count;
        }

        // PORTED_RVA: 0x5318e18
        public void Append(string value, int runIndex, int count)
        {
            Resize(count);
            value.CopyTo(runIndex, _data, _length, count);
            _length += count;
        }

        // PORTED_RVA: 0x5318e7c
        public void Append(int value)
        {
            NumberToStringConverter.FormatInt32(this, value);
        }

        // PORTED_RVA: 0x5318e84
        public void Append(long value)
        {
            NumberToStringConverter.FormatInt64(this, value);
        }

        // PORTED_RVA: 0x5318e8c
        public void Append(double value)
        {
            NumberToStringConverter.FormatDouble(this, value);
        }

        // PORTED_RVA: 0x5318e94
        public void Append(float value)
        {
            NumberToStringConverter.FormatSingle(this, value);
        }

        // PORTED_RVA: 0x5318e9c
        private void AddChar(char c)
        {
            Resize(1);
            _data[_length++] = c;
        }

        // PORTED_RVA: 0x5318ef0
        public string GetString()
        {
            return new string(_data, 0, _length);
        }

        // PORTED_RVA: 0x5318f0c
        public int GetBytes(ref byte[] bytes)
        {
            return Encoding.UTF8.GetBytes(_data, 0, _length, bytes, 0);
        }

        // PORTED_RVA: 0x5318f58
        public void Clear(bool resetData = false)
        {
            if (resetData)
            {
                for (int i = 0; i < _length; i++)
                {
                    _data[i] = ' ';
                }
            }

            _length = 0;
        }
    }
}
