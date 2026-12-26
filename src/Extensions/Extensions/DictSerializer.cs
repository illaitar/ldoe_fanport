// PORTED_CLASS: Extensions.DictSerializer
using System.Collections.Generic;
using System.IO;

namespace Extensions
{
    public class DictSerializer
    {
        private readonly BinaryWriter _stream;
        private readonly BinaryReader _readerStream;
        private readonly IProxyValue _value;
        private readonly CollectionsValue _collectionsValue = new CollectionsValue();
        private IDictionary<string, object> _data;

        // PORTED_RVA: 0x60b228c
        public DictSerializer(IDictionary<string, object> data, BinaryWriter stream)
        {
            _stream = stream;
            _value = new DictValue(data, _collectionsValue);
        }

        // PORTED_RVA: 0x60b2c30
        public DictSerializer(BinaryReader readerStream)
        {
            _readerStream = readerStream;
        }

        // PORTED_RVA: 0x60b2cb4
        public void Write()
        {
            _collectionsValue.IntCollectionValue.Serialize(_stream);
            _collectionsValue.LongCollectionValue.Serialize(_stream);
            _collectionsValue.FloatCollectionValue.Serialize(_stream);
            _collectionsValue.DoubleCollectionValue.Serialize(_stream);
            _collectionsValue.BoolCollectionValue.Serialize(_stream);
            _collectionsValue.StringCollectionValue.Serialize(_stream);
            _value.Serialize(_stream);
        }

        // PORTED_RVA: 0x60b2e7c
        public void Read()
        {
            _collectionsValue.IntCollectionValue.Deserialize(_readerStream, true);
            _collectionsValue.LongCollectionValue.Deserialize(_readerStream, true);
            _collectionsValue.FloatCollectionValue.Deserialize(_readerStream, true);
            _collectionsValue.DoubleCollectionValue.Deserialize(_readerStream, true);
            _collectionsValue.BoolCollectionValue.Deserialize(_readerStream, true);
            _collectionsValue.StringCollectionValue.Deserialize(_readerStream, true);
            _readerStream.ReadByte();
            DictResultValue result = new DictResultValue();
            result.Deserialize(_collectionsValue, _readerStream);
            _data = result;
        }

        // PORTED_RVA: 0x60b3040
        public IDictionary<string, object> GetData()
        {
            return _data;
        }
    }
}
