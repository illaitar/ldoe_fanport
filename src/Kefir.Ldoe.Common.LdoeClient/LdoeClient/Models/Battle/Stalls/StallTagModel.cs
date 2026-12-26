// PORTED_CLASS: LdoeClient.Models.Battle.Stalls.StallTagModel
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using Models.Entities;
using Models.Model.Stall;
using Models.Model.Tag;

namespace LdoeClient.Models.Battle.Stalls
{
    public class StallTagModel : IClientTagModel, IListener
    {
        private readonly IUpdater<IBattleWorldEntity> _updater;
        private readonly IStall _stall;
        private string _oldTag;
        private long _oldIndex = -1;
        private bool _isDirty;

        // PORTED_RVA: 0x8a28b40
        public event TagFieldChangedHandler TagChanged;

        // PORTED_RVA: 0x8a294c4
        public ITagDescription Description { get; }

        // PORTED_RVA: 0x8a28df0
        public string Name => _stall.TagName;

        // PORTED_RVA: 0x8a28e94
        public long Index => _stall.TagIndex;

        // PORTED_RVA: 0x8a28f38
        public string BattleTag => Description.Format(Name, Index);

        // PORTED_RVA: 0x8a26c44
        public StallTagModel(IUpdater<IBattleWorldEntity> updater, IStall stall)
        {
            _updater = updater;
            _stall = stall;
            Description = updater.Entity.Context.References.Get<ITagDescription>("tags")["0"];
        }

        // PORTED_RVA: 0x8a28c78
        private void OnTagChanged(IStall stall, string oldTag, string newTag)
        {
            _oldTag = oldTag;
            _isDirty = true;
        }

        // PORTED_RVA: 0x8a28ca0
        private void OnTagIndexChanged(IStall stall, long oldIndex, long newIndex)
        {
            _oldIndex = oldIndex;
            _isDirty = true;
        }

        // PORTED_RVA: 0x8a28cb0
        private void OnUpdated(long ts)
        {
            if (!_isDirty)
            {
                return;
            }
            string oldTag = _oldTag ?? Name;
            long oldIndex = _oldIndex != -1 ? _oldIndex : Index;
            string oldBattleTag = Description.Format(oldTag, oldIndex);
            _oldTag = null;
            _oldIndex = -1;
            _isDirty = false;
            TagChanged?.Invoke(oldBattleTag, BattleTag);
        }

        // PORTED_RVA: 0x8a28ffc
        public void AddListener()
        {
            _stall.TagNameChanged += OnTagChanged;
            _stall.TagIndexChanged += OnTagIndexChanged;
            _updater.Updated += OnUpdated;
        }

        // PORTED_RVA: 0x8a29260
        public void RemoveListener()
        {
            _stall.TagNameChanged -= OnTagChanged;
            _stall.TagIndexChanged -= OnTagIndexChanged;
            _updater.Updated += OnUpdated;
        }
    }
}
