// PORTED_CLASS: Models.Entities.PartyRoom.PartyMemberModel
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Utility.Logger;

namespace Models.Entities.PartyRoom
{
    public class PartyMemberModel : Model<ArrayProperty>
    {
        private readonly StringProperty _name = new StringProperty("name");
        private readonly LongProperty _index = new LongProperty("index");
        private readonly IntProperty _partyIndex = new IntProperty("partyIndex");
        private readonly IntProperty _keysCount = new IntProperty("keys");
        private readonly StringProperty _equipmentSet = new StringProperty("set");
        private readonly IntProperty _maxLocationComplexity = new IntProperty("mlc");
        private readonly IntProperty _currentBattleType = new IntProperty("cb");
        private readonly BoolProperty _isOnline = new BoolProperty("io");
        private readonly ILogger _logger;
        private long _lastSession;
        private long _lastBattleUpdateVersion;

        // PORTED_RVA: 0x8c43a44
        public event UpdatedHandler<bool> OnlineChanged
        {
            add => _isOnline.Updated += value;
            remove => _isOnline.Updated -= value;
        }

        // PORTED_RVA: 0x8c43af4
        public event UpdatedHandler<int> CurrentBattleTypeChanged
        {
            add => _currentBattleType.Updated += value;
            remove => _currentBattleType.Updated -= value;
        }

        // PORTED_RVA: 0x8c43ba4
        public event UpdatedHandler<string> EquipmentSetChanged
        {
            add => _equipmentSet.Updated += value;
            remove => _equipmentSet.Updated -= value;
        }

        // PORTED_RVA: 0x8c43c54
        public event UpdatedHandler<int> KeysAmountChanged
        {
            add => _keysCount.Updated += value;
            remove => _keysCount.Updated -= value;
        }

        // PORTED_RVA: 0x8c43d04
        public string Name => _name.Value;

        // PORTED_RVA: 0x8c43d4c
        public long Index => _index.Value;

        // PORTED_RVA: 0x8c43d94
        public int KeysCount => _keysCount.Value;

        // PORTED_RVA: 0x8c43ddc
        public string EquipmentSet => _equipmentSet.Value;

        // PORTED_RVA: 0x8c43e24
        public int MaxLocationComplexity => _maxLocationComplexity.Value;

        // PORTED_RVA: 0x8c43e6c
        public bool IsOnline => _isOnline.Value;

        // PORTED_RVA: 0x8c43eb4
        public BattleType.BattleType CurrentBattleType => (BattleType.BattleType)_currentBattleType.Value;

        // PORTED_RVA: 0x8c43efc
        public PartyMemberModel(string propertyId, IEntity entity)
            : base(entity, new ArrayProperty(propertyId))
        {
            _data.AddProperty(_name);
            _data.AddProperty(_index);
            _data.AddProperty(_partyIndex);
            _data.AddProperty(_keysCount);
            _data.AddProperty(_equipmentSet);
            _data.AddProperty(_maxLocationComplexity);
            _data.AddProperty(_currentBattleType);
            _data.AddProperty(_isOnline);
            _logger = entity.Context.Loggers.ToggleableGet("PartyMemberModel");
        }
    }
}
