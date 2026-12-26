// PORTED_CLASS: Framework.Legacy.Core.DescriptionReader.DescriptionReader
using System.Collections.Generic;
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.DescriptionContext;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.DescriptionReader
{
    public class DescriptionReader : IDescriptionReader
    {
        private readonly IDescriptionContext _context;
        private readonly IValue _value;

        // PORTED_RVA: 0x88edd58
        public string Id { get; }

        public IEnumerable<string> Keys
        {
            // PORTED_RVA: 0x88f1778
            get => _value.Keys;
        }

        public bool IsNull
        {
            // PORTED_RVA: 0x88f181c
            get => _value.IsNull;
        }

        // PORTED_RVA: 0x88edce8
        public DescriptionReader(IDescriptionContext context, IValue value)
        {
            _context = context;
            _value = value;
        }

        // PORTED_RVA: 0x88edd2c
        public DescriptionReader(IDescriptionContext context, IValue value, string id)
            : this(context, value)
        {
            Id = id;
        }

        // PORTED_RVA: 0x88edd60
        public bool AsBool()
        {
            return _value.AsBool();
        }

        // PORTED_RVA: 0x88ede00
        public byte AsByte()
        {
            return _value.AsByte();
        }

        // PORTED_RVA: 0x88edea4
        public int AsInt()
        {
            return _value.AsInt();
        }

        // PORTED_RVA: 0x88edf48
        public long AsLong()
        {
            return _value.AsLong();
        }

        // PORTED_RVA: 0x88edfec
        public float AsFloat()
        {
            return _value.AsFloat();
        }

        // PORTED_RVA: 0x88ee090
        public string AsString()
        {
            return _value.AsString();
        }

        // PORTED_RVA: 0x88ee134
        public bool AsBool(bool defaultValue)
        {
            return _value.AsBool(defaultValue);
        }

        // PORTED_RVA: 0x88ee1e0
        public short AsShort(short defaultValue)
        {
            return _value.AsShort(defaultValue);
        }

        // PORTED_RVA: 0x88ee28c
        public int AsInt(int defaultValue)
        {
            return _value.AsInt(defaultValue);
        }

        // PORTED_RVA: 0x88ee338
        public long AsLong(long defaultValue)
        {
            return _value.AsLong(defaultValue);
        }

        // PORTED_RVA: 0x88ee3e4
        public float AsFloat(float defaultValue)
        {
            return _value.AsFloat(defaultValue);
        }

        // PORTED_RVA: 0x88ee498
        public string AsString(string defaultValue)
        {
            return _value.AsString(defaultValue);
        }

        // PORTED_RVA: 0x88ee544
        public IList<short> AsShortList()
        {
            IList<short> result = new List<short>();
            foreach (IValue item in _value.AsList())
            {
                result.Add(item.AsShort());
            }

            return result;
        }

        // PORTED_RVA: 0x88ee988
        public IList<int> AsIntList()
        {
            IList<int> result = new List<int>();
            foreach (IValue item in _value.AsList())
            {
                result.Add(item.AsInt());
            }

            return result;
        }

        // PORTED_RVA: 0x88eedcc
        public IList<long> AsLongList()
        {
            IList<long> result = new List<long>();
            foreach (IValue item in _value.AsList())
            {
                result.Add(item.AsLong());
            }

            return result;
        }

        // PORTED_RVA: 0x88ef210
        public IList<float> AsFloatList()
        {
            IList<float> result = new List<float>();
            foreach (IValue item in _value.AsList())
            {
                result.Add(item.AsFloat());
            }

            return result;
        }

        // PORTED_RVA: 0x88ef65c
        public IList<string> AsStringList()
        {
            IList<string> result = new List<string>();
            foreach (IValue item in _value.AsList())
            {
                result.Add(item.AsString());
            }

            return result;
        }

        // PORTED_RVA: 0x88efaa0
        public IList<int> TryAsIntList()
        {
            IList<int> result = new List<int>();
            foreach (IValue item in _value.TryAsList())
            {
                result.Add(item.AsInt());
            }

            return result;
        }

        // PORTED_RVA: 0x88efee4
        public IList<long> TryAsLongList()
        {
            IList<long> result = new List<long>();
            foreach (IValue item in _value.TryAsList())
            {
                result.Add(item.AsLong());
            }

            return result;
        }

        // PORTED_RVA: 0x88f0328
        public IList<float> TryAsFloatList()
        {
            IList<float> result = new List<float>();
            foreach (IValue item in _value.TryAsList())
            {
                result.Add(item.AsFloat());
            }

            return result;
        }

        // PORTED_RVA: 0x88f0774
        public IList<string> TryAsStringList()
        {
            IList<string> result = new List<string>();
            foreach (IValue item in _value.TryAsList())
            {
                result.Add(item.AsString());
            }

            return result;
        }

        // PORTED_RVA: 0x88f0bb8
        public IList<IDescriptionReader> AsNodeList()
        {
            List<IDescriptionReader> result = new List<IDescriptionReader>();
            foreach (IValue item in _value.AsList())
            {
                result.Add(CreateNode(item));
            }

            return result;
        }

        // PORTED_RVA: 0x88f1000
        public IList<IDescriptionReader> TryAsNodeList()
        {
            List<IDescriptionReader> result = new List<IDescriptionReader>();
            foreach (IValue item in _value.TryAsList())
            {
                result.Add(CreateNode(item));
            }

            return result;
        }

        // PORTED_RVA: 0x88f13dc
        public IDescriptionReader GetNode(string key)
        {
            return CreateNode(_value[key], key);
        }

        // PORTED_RVA: 0x88f1518
        public IDescriptionReader TryGetNode(string key)
        {
            return CreateNode(_value.TryGetNode(key), key);
        }

        // PORTED_RVA: 0x88f15d4
        public bool TryGetNode(string key, out IDescriptionReader value)
        {
            if (_value.TryGetValue(key, out IValue node))
            {
                value = CreateNode(node, key);
                return true;
            }

            value = null;
            return false;
        }

        // PORTED_RVA: 0x6610110
        public T AsItem<T>(string reference) where T : class
        {
            return AsItem<T>(reference, AsString());
        }

        // PORTED_RVA: 0x6610f0c
        public T TryAsItem<T>(string reference) where T : class
        {
            string id = _value.AsString(null);
            return id != null ? AsItem<T>(reference, id) : null;
        }

        // PORTED_RVA: 0x66100c0
        public Collection.IReadOnlyCollection<T> AsCollection<T>(string reference) where T : class
        {
            return CreateProxy<T>(reference, AsStringList());
        }

        // PORTED_RVA: 0x6610ebc
        public Collection.IReadOnlyCollection<T> TryAsCollection<T>(string reference) where T : class
        {
            return CreateProxy<T>(reference, TryAsStringList());
        }

        // PORTED_RVA: 0x6610320
        public T Build<T>() where T : class
        {
            return _context.Factories.Get<T, IDescriptionReader>().Build(this);
        }

        // PORTED_RVA: 0x66104cc
        public Collection.IReadOnlyCollection<T> BuildArray<T>() where T : class
        {
            return new ArrayLazyDescriptions<T>(Factory<T>, _value);
        }

        // PORTED_RVA: 0x6610568
        public Collection.IReadOnlyCollection<T> BuildDictionary<T>() where T : class
        {
            return new DictionaryLazyDescriptions<T>(Factory<T>, _value);
        }

        // PORTED_RVA: 0x88f16cc
        public bool Contains(string key)
        {
            return _value.Contains(key);
        }

        // PORTED_RVA: 0x6610160
        private T AsItem<T>(string reference, string id) where T : class
        {
            return _context.References.Get<T>(reference)[id];
        }

        // PORTED_RVA: 0x6610604
        private Collection.IReadOnlyCollection<T> CreateProxy<T>(string reference, IList<string> keys) where T : class
        {
            return new ProxyCollection<T>(_context.References.Get<T>(reference), keys);
        }

        // PORTED_RVA: 0x88f1498
        private IDescriptionReader CreateNode(IValue value, string id)
        {
            return new DescriptionReader(_context, value, id);
        }

        // PORTED_RVA: 0x88f0f94
        private IDescriptionReader CreateNode(IValue value)
        {
            return new DescriptionReader(_context, value);
        }

        // PORTED_RVA: 0x6610c00
        private T Factory<T>(string key, IValue value)
        {
            return Factory<T>(CreateNode(value, key));
        }

        // PORTED_RVA: 0x6610b7c
        private T Factory<T>(int index, IValue value)
        {
            return Factory<T>(CreateNode(value));
        }

        // PORTED_RVA: 0x661078c
        private T Factory<T>(IDescriptionReader reader)
        {
            return _context.Factories.Get<T, IDescriptionReader>().Build(reader);
        }
    }
}
