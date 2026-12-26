// PORTED_CLASS: LdoeClient.Models.Battle.Entities.EnemyEntityModel
#pragma warning disable 0414
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.SpellSlot;
using Models.Entities;
using Models.Model.CharacterDescription;
using Models.Model.SpellTarget;
using Models.SpellCastController;

namespace LdoeClient.Models.Battle.Entities
{
    public class EnemyEntityModel : IEnemyEntityModel, ISpellCastEntityModel, INavEntityModel, IHealthBattleEntityModel, IMovedEntityModel, IBattleEntityModel
    {
        private readonly int _clientId;
        private readonly IEnemyEntity _entity;
        private readonly IHealthModel _healthModel;
        private readonly INavModel _navModel;
        private readonly IMoveModel _moveModel;
        private readonly ISelectedSpellField _selectedSpellField;
        private readonly ISpellTarget _spellTarget;
        private readonly ISpellSlotsModel _slots;
        private readonly IStunModel _stunModel;
        private readonly ITimeEffectsModel _timeEffectsModel;
        private readonly IBoolField _isEliteField;

        // PORTED_RVA: 0x8a3d364
        public string Id
        {
            get
            {
                return _entity.Id;
            }
        }

        // PORTED_RVA: 0x8a3ce90
        public ICharacterDescription CharacterDescription
        {
            get
            {
                return _entity.Character.Value;
            }
        }

        // PORTED_RVA: 0x8a3d404
        public IEntityDescription Description
        {
            get
            {
                return _entity.Description;
            }
        }

        // PORTED_RVA: 0x8a3d4a4
        public IEntity EntityForBehavior
        {
            get
            {
                return _entity;
            }
        }

        // PORTED_RVA: 0x8a3d4ac
        public IMoveModel MoveModel
        {
            get
            {
                return _moveModel;
            }
        }

        // PORTED_RVA: 0x8a3d4b4
        public IHealthModel HealthModel
        {
            get
            {
                return _healthModel;
            }
        }

        // PORTED_RVA: 0x8a3d4bc
        public INavModel NavModel
        {
            get
            {
                return _navModel;
            }
        }

        // PORTED_RVA: 0x8a3d4c4
        public ISelectedSpellField SelectedSpellField
        {
            get
            {
                return _selectedSpellField;
            }
        }

        // PORTED_RVA: 0x8a3d4cc
        public ISpellTarget SpellTarget
        {
            get
            {
                return _spellTarget;
            }
        }

        // PORTED_RVA: 0x8a3d4d4
        public ISpellSlotsModel Slots
        {
            get
            {
                return _slots;
            }
        }

        // PORTED_RVA: 0x8a3d4dc
        public ISpellCastController SpellCastController
        {
            get
            {
                return _entity.SpellCastController.Value;
            }
        }

        // PORTED_RVA: 0x8a3d5f4
        public IStunModel StunModel
        {
            get
            {
                return _stunModel;
            }
        }

        // PORTED_RVA: 0x8a3d5fc
        public ITimeEffectsModel TimeEffectsModel
        {
            get
            {
                return _timeEffectsModel;
            }
        }

        // PORTED_RVA: 0x8a3d604
        public IBoolField IsEliteField
        {
            get
            {
                return _isEliteField;
            }
        }

        // PORTED_RVA: 0x8a3c458
        public EnemyEntityModel(int clientId, IUpdater<IEnemyEntity> updater)
        {
            _clientId = clientId;
            _entity = updater.Entity;
            _spellTarget = _entity.SpellTarget;
            ResourceField healthField = new ResourceField(updater, _entity.Health);
            _healthModel = new HealthHistoryModel(updater.Entity, CharacterDescription, healthField, _entity.HealthHistory);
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
            _isEliteField = new BoolField(updater, _entity.QuickTournamentEliteFlag);
            AddListeners();
        }

        // PORTED_RVA: 0x8a3cfa8
        private void AddListeners()
        {
            _slots.AddListener();
            _healthModel.AddListeners();
            _selectedSpellField.AddListener();
            _isEliteField.AddListener();
        }

        // PORTED_RVA: 0x8a3d180
        private void RemoveListeners()
        {
            _slots.RemoveListener();
            _healthModel.RemoveListeners();
            _selectedSpellField.RemoveListener();
            _isEliteField.RemoveListener();
        }

        // PORTED_RVA: 0x661e968
        public T TypedHealthModel<T>() where T : IHealthModel
        {
            return (T)_healthModel;
        }

        // PORTED_RVA: 0x8a3d60c
        public void Dispose()
        {
            RemoveListeners();
            _moveModel.Dispose();
            _navModel.Dispose();
        }
    }
}
