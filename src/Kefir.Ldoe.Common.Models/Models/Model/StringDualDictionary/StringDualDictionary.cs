// PORTED_CLASS: Models.Model.StringDualDictionary.StringDualDictionary
using System.Collections.Generic;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Models.Property;

namespace Models.Model.StringDualDictionary
{
    public class StringDualDictionary : Model<StringDualDictionaryProperty>, IStringDualDictionary, IModel, IProperty, IIdentified
    {
        // PORTED_RVA: 0x8b3cab4
        // PORTED_RVA: 0x8b3cb50
        public event StringDualDictionaryHandler ModelChanged;

        // PORTED_RVA: 0x8b3ceac
        public IEnumerable<string> FirstValues => _data.Keys;

        // PORTED_RVA: 0x8b3cbec
        public StringDualDictionary(string id, IEntity entity)
            : base(entity, new StringDualDictionaryProperty(id))
        {
            _data.Updated += OnUpdated;
        }

        // PORTED_RVA: 0x8b3ccfc
        private void OnUpdated(IDictionary<string, string> collection)
        {
            CallModelChanged();
        }

        // PORTED_RVA: 0x8b3cd3c
        public bool TryGetFirst(string second, out string first)
        {
            return _data.TryGetFirst(second, out first);
        }

        // PORTED_RVA: 0x8b3cda4
        public string GetFirst(string second)
        {
            return _data.GetFirst(second);
        }

        // PORTED_RVA: 0x8b3cdfc
        public string GetSecond(string first)
        {
            return _data[first];
        }

        // PORTED_RVA: 0x8b3ce54
        public bool ContainsFirst(string first)
        {
            return _data.ContainsKey(first);
        }

        // PORTED_RVA: 0x8b3cd1c
        private void CallModelChanged()
        {
            ModelChanged?.Invoke(this);
        }
    }
}
