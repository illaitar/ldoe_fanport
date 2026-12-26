// PORTED_CLASS: Models.Model.StringSetModel.StringSetModel
using System.Collections;
using System.Collections.Generic;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;

namespace Models.Model.StringSetModel
{
    public class StringSetModel : Model<StringSetProperty>, IStringSetModel, IModel, IProperty, IIdentified, ICollection<string>, IEnumerable<string>, IEnumerable
    {
        // PORTED_RVA: 0x8b3c3e4
        // PORTED_RVA: 0x8b3c480
        public event StringSetModelHandler ModelChanged;

        // PORTED_RVA: 0x8b3c8f8
        public int Count => _data.Count;

        // PORTED_RVA: 0x8b3c948
        public bool IsReadOnly => _data.IsReadOnly;

        // PORTED_RVA: 0x8b3c51c
        public StringSetModel(string id, IEntity entity)
            : base(entity, new StringSetProperty(id))
        {
            _data.Updated += OnUpdated;
        }

        // PORTED_RVA: 0x8b3c62c
        private void OnUpdated(ICollection<string> collection)
        {
            CallModelChanged();
        }

        // PORTED_RVA: 0x8b3c66c
        public IEnumerator<string> GetEnumerator()
        {
            return _data.GetEnumerator();
        }

        // PORTED_RVA: 0x8b3c6bc
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x8b3c6c0
        public void Add(string item)
        {
            _data.Add(item);
            CallModelChanged();
        }

        // PORTED_RVA: 0x8b3c740
        public void Clear()
        {
            _data.Clear();
            CallModelChanged();
        }

        // PORTED_RVA: 0x8b3c7b8
        public bool Contains(string item)
        {
            return _data.Contains(item);
        }

        // PORTED_RVA: 0x8b3c810
        public void CopyTo(string[] array, int arrayIndex)
        {
            _data.CopyTo(array, arrayIndex);
        }

        // PORTED_RVA: 0x8b3c878
        public bool Remove(string item)
        {
            bool removed = _data.Remove(item);
            CallModelChanged();
            return removed;
        }

        // PORTED_RVA: 0x8b3c64c
        private void CallModelChanged()
        {
            ModelChanged?.Invoke(this);
        }
    }
}
