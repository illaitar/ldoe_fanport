// PORTED_CLASS: LdoeClient.Models.Battle.Entities.BattleCharacterEntityModel
#pragma warning disable 0414
using Framework.Legacy.Core.Now;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Timers;
using Framework.Legacy.Resource.Limited;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using LdoeClient.Models.Inventories;
using LdoeClient.Models.Skins;
using LdoeClient.Models.SpellSlot;
using LdoeClient.Utils;
using Models.Entities;
using Models.Model.Business;
using Models.Model.CharacterDescription;
using Models.Model.HidingZoneInfo;
using Models.Model.SpellTarget;
using Models.Model.UnlockedSkins;
using Models.SpellCastController;

namespace LdoeClient.Models.Battle.Entities
{
    public class BattleCharacterEntityModel : IBattleCharacterEntityModel, ISpellCastEntityModel, INavEntityModel, IHealthBattleEntityModel, IMovedEntityModel, IBattleEntityModel
    {
        private readonly int _clientId;
        private readonly IBattleCharacterEntity _entity;
        private readonly IMoveModel _moveModel;
        private readonly IHealthModel _healthModel;
        private readonly INavModel _navModel;
        private readonly ISelectedSpellField _selectedSpellField;
        private readonly ISpellTarget _spellTarget;
        private readonly ISpellSlotsModel _slots;
        private readonly IStunModel _stunModel;
        private readonly ITimeEffectsModel _timeEffectsModel;
        private readonly IBubbleModel _bubbleModel;
        private readonly IInventoriesModel _inventories;
        private readonly ISpeedModel _speedModel;
        private readonly ILongField _maxHealth;
        private readonly ILongField _maxHealthRadiationModifier;
        private readonly IAppearanceModel _appearanceModel;
        private readonly ISelectedSkinsModel _selectedSkinsModel;
        private readonly IStealthStateModel _stealthStateModel;
        private readonly LimitedResourceField _dirtyLevelField;
        private readonly IBoolField _chatMode;
        private readonly IIntField _useFurnitureEntityIndexField;
        private readonly IField<long> _invisibleBlockTsField;
        private readonly InvisibleModel _invisibleModel;

        // PORTED_RVA: 0x8a35d70
        public string Id
        {
            get
            {
                return _entity.Id;
            }
        }

        // PORTED_RVA: 0x8a3521c
        public ICharacterDescription CharacterDescription
        {
            get
            {
                return _entity.Character.Value;
            }
        }

        // PORTED_RVA: 0x8a35e10
        public IEntityDescription Description
        {
            get
            {
                return _entity.Description;
            }
        }

        // PORTED_RVA: 0x8a35eb0
        public IEntity EntityForBehavior
        {
            get
            {
                return _entity;
            }
        }

        // PORTED_RVA: 0x8a35eb8
        public IInventoriesModel Inventories
        {
            get
            {
                return _inventories;
            }
        }

        // PORTED_RVA: 0x8a35ec0
        public INavModel NavModel
        {
            get
            {
                return _navModel;
            }
        }

        // PORTED_RVA: 0x8a35ec8
        public IMoveModel MoveModel
        {
            get
            {
                return _moveModel;
            }
        }

        // PORTED_RVA: 0x8a35ed0
        public IHealthModel HealthModel
        {
            get
            {
                return _healthModel;
            }
        }

        // PORTED_RVA: 0x8a35ed8
        public ISelectedSpellField SelectedSpellField
        {
            get
            {
                return _selectedSpellField;
            }
        }

        // PORTED_RVA: 0x8a35ee0
        public ISpellTarget SpellTarget
        {
            get
            {
                return _spellTarget;
            }
        }

        // PORTED_RVA: 0x8a35ee8
        public ISpellSlotsModel Slots
        {
            get
            {
                return _slots;
            }
        }

        // PORTED_RVA: 0x8a35ef0
        public IStunModel StunModel
        {
            get
            {
                return _stunModel;
            }
        }

        // PORTED_RVA: 0x8a35ef8
        public ITimeEffectsModel TimeEffectsModel
        {
            get
            {
                return _timeEffectsModel;
            }
        }

        // PORTED_RVA: 0x8a35f00
        public ISpellCastController SpellCastController
        {
            get
            {
                return _entity.SpellCastController.Value;
            }
        }

        // PORTED_RVA: 0x8a36018
        public IBubbleModel BubbleModel
        {
            get
            {
                return _bubbleModel;
            }
        }

        // PORTED_RVA: 0x8a36020
        public ISpeedModel SpeedModel
        {
            get
            {
                return _speedModel;
            }
        }

        // PORTED_RVA: 0x8a36028
        public long LastChatTs
        {
            get
            {
                return _entity.LastChatTs.Value;
            }
        }

        // PORTED_RVA: 0x8a36140
        public ILongField MaxHealth
        {
            get
            {
                return _maxHealth;
            }
        }

        // PORTED_RVA: 0x8a36148
        public ILongField MaxHealthRadiationModifier
        {
            get
            {
                return _maxHealthRadiationModifier;
            }
        }

        // PORTED_RVA: 0x8a36150
        public IAppearanceModel AppearanceModel
        {
            get
            {
                return _appearanceModel;
            }
        }

        // PORTED_RVA: 0x8a36158
        public ISelectedSkinsModel SelectedSkinsModel
        {
            get
            {
                return _selectedSkinsModel;
            }
        }

        // PORTED_RVA: 0x8a36160
        public IModels<IUnlockedSkins> UnlockedSkins
        {
            get
            {
                return _entity.UnlockedSkins;
            }
        }

        // PORTED_RVA: 0x8a36204
        public IStealthStateModel StealthStateModel
        {
            get
            {
                return _stealthStateModel;
            }
        }

        // PORTED_RVA: 0x8a3620c
        public IInvisibleModel InvisibleModel
        {
            get
            {
                return _invisibleModel;
            }
        }

        // PORTED_RVA: 0x8a36214
        public ISetInvisibleModel SetInvisibleModel
        {
            get
            {
                return _invisibleModel;
            }
        }

        // PORTED_RVA: 0x8a3621c
        public LimitedResourceField DirtyLevelField
        {
            get
            {
                return _dirtyLevelField;
            }
        }

        // PORTED_RVA: 0x8a36224
        public bool IsMetro
        {
            get
            {
                return _entity.IsMetro.Value;
            }
        }

        // PORTED_RVA: 0x8a36340
        public bool IsApartmentOwner
        {
            get
            {
                return _entity.IsApartmentOwner.Value;
            }
        }

        // PORTED_RVA: 0x8a3645c
        public IBoolField ChatMode
        {
            get
            {
                return _chatMode;
            }
        }

        // PORTED_RVA: 0x8a36464
        public IIntField UseFurnitureEntityIndexField
        {
            get
            {
                return _useFurnitureEntityIndexField;
            }
        }

        // PORTED_RVA: 0x8a3646c
        public IField<long> InvisibleBlockTsField
        {
            get
            {
                return _invisibleBlockTsField;
            }
        }

        // PORTED_RVA: 0x8a33e70
        public BattleCharacterEntityModel(
            int clientId,
            IUpdater<IBattleCharacterEntity> updater,
            INow now,
            ITimers updateTimers,
            LogChannel logChannel)
        {
            _clientId = clientId;
            _entity = updater.Entity;
            _spellTarget = _entity.SpellTarget;
            TransformPositionField positionField = new TransformPositionField(updater, _entity.Transform);
            TransformRotationField rotationField = new TransformRotationField(updater, _entity.Transform);
            _moveModel = new MoveModel(positionField, rotationField);
            IntField navCellField = new IntField(updater, _entity.NavCell);
            ByteField navNodeField = new ByteField(updater, _entity.NavNode);
            _navModel = new NavModel(navCellField, navNodeField);
            _slots = new SpellSlotsModel(updater, _entity.SpellSlots);
            _selectedSpellField = new SelectedSpellField(updater, _entity.SelectedSpell);
            ByteField stunnedField = new ByteField(updater, _entity.Stunned);
            ByteField stunImmuneField = new ByteField(updater, _entity.StunImmune);
            _stunModel = new StunModel(stunnedField, stunImmuneField);
            _timeEffectsModel = new TimeEffectsModel(_entity.TimeEffects);
            _inventories = new InventoriesModel(
                updater.Entity.Id,
                updater,
                updater.Entity.ClientOtherReplicationInventories,
                logChannel,
                new EmptyBusinessGradeChecker());
            _bubbleModel = new BubbleModel(updater, _entity.Bubble, updateTimers, now);
            _speedModel = new SpeedModel(_entity, CharacterDescription);
            _maxHealth = new LongField(updater, _entity.MaxHealth);
            _maxHealthRadiationModifier = new LongField(updater, _entity.MaxHealthRadiationModifier);
            ResourceField healthField = new ResourceField(updater, _entity.Health);
            _healthModel = new CharacterHealthModel(
                _entity,
                CharacterDescription,
                healthField,
                _entity.HealthHistory,
                _timeEffectsModel,
                _maxHealth,
                _maxHealthRadiationModifier,
                now);
            _appearanceModel = new AppearanceModel(updater, _entity.Appearance);
            _selectedSkinsModel = new SelectedSkinsModel(updater, _entity.Skins);
            _stealthStateModel = new StealthStateModel(updater, _entity.StealthState);
            _dirtyLevelField = new LimitedResourceField(updater, (LimitedResource)_entity.DirtyLevel);
            _chatMode = new BoolField(updater, _entity.ChatMode);
            _useFurnitureEntityIndexField = new IntField(updater, _entity.UseFurnitureEntityIndex);
            _invisibleBlockTsField = new GenericField<IHidingZoneInfo, long>(
                updater,
                handler => _entity.HidingZoneInfo.BlockOverTsChanged += handler,
                handler => _entity.HidingZoneInfo.BlockOverTsChanged -= handler,
                () => _entity.HidingZoneInfo.BlockOverTs);
            _invisibleModel = new InvisibleModel();
            AddListeners();
        }

        // PORTED_RVA: 0x8a35338
        private void AddListeners()
        {
            _inventories.Init();
            _slots.AddListener();
            _selectedSpellField.AddListener();
            _maxHealth.AddListener();
            _maxHealthRadiationModifier.AddListener();
            _healthModel.AddListeners();
            _appearanceModel.AddListener();
            _selectedSkinsModel.AddListener();
            _stealthStateModel.AddListeners();
            _dirtyLevelField.AddListener();
            _chatMode.AddListener();
            _useFurnitureEntityIndexField.AddListener();
            _invisibleBlockTsField.AddListener();
        }

        // PORTED_RVA: 0x8a35880
        private void RemoveListeners()
        {
            _slots.RemoveListener();
            _selectedSpellField.RemoveListener();
            _maxHealth.RemoveListener();
            _maxHealthRadiationModifier.RemoveListener();
            _healthModel.RemoveListeners();
            _appearanceModel.RemoveListener();
            _selectedSkinsModel.RemoveListener();
            _stealthStateModel.RemoveListeners();
            _dirtyLevelField.RemoveListener();
            _chatMode.RemoveListener();
            _useFurnitureEntityIndexField.RemoveListener();
            _invisibleBlockTsField.RemoveListener();
        }

        // PORTED_RVA: 0x65b04d4
        public T TypedHealthModel<T>() where T : IHealthModel
        {
            return (T)_healthModel;
        }

        // PORTED_RVA: 0x8a36474
        public void Dispose()
        {
            RemoveListeners();
            _inventories.Dispose();
            _stunModel.Dispose();
            _timeEffectsModel.Dispose();
            _navModel.Dispose();
            _moveModel.Dispose();
        }
    }
}
