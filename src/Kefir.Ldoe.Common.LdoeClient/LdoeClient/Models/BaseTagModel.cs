// PORTED_CLASS: LdoeClient.Models.BaseTagModel
using LdoeClient.Models.Fields.Base;
using Models.Model.Tag;

namespace LdoeClient.Models
{
    public abstract class BaseTagModel : IClientTagModel, IListener
    {
        protected string _name;
        protected long _index;

        // PORTED_RVA: 0x8943374
        // PORTED_RVA: 0x8943410
        public event TagFieldChangedHandler TagChanged;

        // PORTED_RVA: 0x8943680
        public string Name => _name;

        // PORTED_RVA: 0x8943688
        public long Index => _index;

        // PORTED_RVA: 0x8943690
        public string BattleTag => Description.Format(_name, _index);

        public abstract ITagDescription Description { get; }

        // PORTED_RVA: 0x89434ac
        protected void OnChanged(string name, long index)
        {
            if (name == _name && _index == index)
            {
                return;
            }

            string oldTag = Description.Format(_name, _index);
            string newTag = Description.Format(name, index);
            _name = name;
            _index = index;
            TagChanged?.Invoke(oldTag, newTag);
        }

        public abstract void AddListener();

        public abstract void RemoveListener();

        // PORTED_RVA: 0x8943750
        protected BaseTagModel()
        {
        }
    }
}
