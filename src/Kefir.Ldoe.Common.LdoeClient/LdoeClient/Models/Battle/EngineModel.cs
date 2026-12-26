// PORTED_CLASS: LdoeClient.Models.Battle.EngineModel
#pragma warning disable 0414
using System.Collections.Generic;
using Framework.Legacy.Ecs.Engine;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.System;
using LdoeClient.Models.Battle.Entities;
using LdoeClient.Models.Battle.Systems;
using LdoeClient.Models.Fields.Base;
using Models.Model.SpellTarget;
using Models.Systems;

namespace LdoeClient.Models.Battle
{
    public class EngineModel : IEngineModel, IListener
    {
        private readonly IList<ISystem> _engineSystems = new List<ISystem>();
        private readonly IList<IUpdateSystem> _engineUpdateSystems = new List<IUpdateSystem>();
        private readonly IEngine _engine;
        private readonly INavGridModel _navGridModel;
        private readonly IEntitiesModel _entitiesModel;
        private readonly IEntityContext _entityContext;
        private readonly Framework.Legacy.Core.Collection.IReadOnlyCollection<ISpellTargetDescription> _spellTargetDescriptions;
        private IEntity _playerEntity;

        // PORTED_RVA: 0x8a0985c
        public EngineModel(IEngine engine, INavGridModel navGridModel, IEntitiesModel entitiesModel, IEntityContext entityContext)
        {
            _engine = engine;
            _navGridModel = navGridModel;
            _entitiesModel = entitiesModel;
            _entityContext = entityContext;
            _spellTargetDescriptions = entityContext.References.Get<ISpellTargetDescription>("spell_targets");
        }

        // PORTED_RVA: 0x8a09ac8
        private void OnNavGridInited()
        {
            AddSystems();
            _playerEntity = GetPlayerEntity();
            AddPlayer(_playerEntity);
        }

        // PORTED_RVA: 0x8a0b1c4
        private void OnNavGridCleared()
        {
            RemovePlayer(_playerEntity);
            _playerEntity = null;
            RemoveSystems();
        }

        // PORTED_RVA: 0x8a0bbdc
        private void OnContainerAdded(IBattleEntityContainer container)
        {
            if (_playerEntity == null)
            {
                return;
            }

            if (container != _entitiesModel.PlayerContainer)
            {
                return;
            }

            IEntity playerEntity = GetPlayerEntity();
            if (playerEntity != _playerEntity)
            {
                RemovePlayer(_playerEntity);
                _playerEntity = playerEntity;
                AddPlayer(_playerEntity);
            }
        }

        // PORTED_RVA: 0x8a0acf4
        private IEntity GetPlayerEntity()
        {
            return _entitiesModel.PlayerContainer.Server<IPlayerEntityModel>().EntityForBehavior;
        }

        // PORTED_RVA: 0x8a0ae9c
        private void AddPlayer(IEntity playerEntity)
        {
            foreach (ISystem system in GetEngineSystems())
            {
                system.Add(playerEntity);
            }
        }

        // PORTED_RVA: 0x8a0b1fc
        private void RemovePlayer(IEntity playerEntity)
        {
            foreach (ISystem system in GetEngineSystems())
            {
                system.Remove(playerEntity);
            }
        }

        // PORTED_RVA: 0x8a09b08
        private void AddSystems()
        {
            PlayerMovementInputSystemDescription playerMovementInputDesc = new PlayerMovementInputSystemDescription("player_movement_input", "player_movement_input");
            PlayerMovementInputSystem playerMovementInputSystem = new PlayerMovementInputSystem("player_movement_input", playerMovementInputDesc, _entityContext);
            _engine.Add(playerMovementInputSystem);
            _engineUpdateSystems.Add(playerMovementInputSystem);

            StopCastInputSystemDescription stopCastInputDesc = new StopCastInputSystemDescription("stop_cast_input", "stop_cast_input");
            StopCastInputSystem stopCastInputSystem = new StopCastInputSystem("stop_cast_input", stopCastInputDesc, _entityContext);
            _engine.Add(stopCastInputSystem);
            _engineUpdateSystems.Add(stopCastInputSystem);

            TargetInputSystemDescription targetInputDesc = new TargetInputSystemDescription("target_input", "target_input");
            TargetInputSystem targetInputSystem = new TargetInputSystem("target_input", targetInputDesc, _entityContext);
            _engine.Add(targetInputSystem);
            _engineUpdateSystems.Add(targetInputSystem);

            SpellInputSystemDescription spellInputDesc = new SpellInputSystemDescription("spell_input", "spell_input");
            SpellInputSystem spellInputSystem = new SpellInputSystem("spell_input", spellInputDesc, _entityContext);
            _engine.Add(spellInputSystem);
            _engineUpdateSystems.Add(spellInputSystem);

            StealthInputSystemDescription stealthInputDesc = new StealthInputSystemDescription("stealth_input", "stealth_input");
            StealthInputSystem stealthInputSystem = new StealthInputSystem("stealth_input", stealthInputDesc, _entityContext);
            _engine.Add(stealthInputSystem);
            _engineUpdateSystems.Add(stealthInputSystem);

            ClientSelectedSpellControllerSystemDescription selectedSpellControllerDesc = new ClientSelectedSpellControllerSystemDescription("selected_spell_controller", "selected_spell_controller");
            ClientSelectedSpellControllerSystem selectedSpellControllerSystem = new ClientSelectedSpellControllerSystem("selected_spell_controller", selectedSpellControllerDesc, _entityContext);
            _engine.Add(selectedSpellControllerSystem);
            _engineSystems.Add(selectedSpellControllerSystem);

            StealthStateSystemDescription stealthStateDesc = new StealthStateSystemDescription("stealth_state_system", "stealth_state_system");
            StealthStateSystem stealthStateSystem = new StealthStateSystem("stealth_state_system", stealthStateDesc, _entityContext);
            _engine.Add(stealthStateSystem);
            _engineUpdateSystems.Add(stealthStateSystem);

            SpellCastSystemDescription spellCastDesc = new SpellCastSystemDescription("spell_cast", "spell_cast");
            SpellCastSystem spellCastSystem = new SpellCastSystem("spell_cast", spellCastDesc, _entityContext);
            _engine.Add(spellCastSystem);
            _engineUpdateSystems.Add(spellCastSystem);

            DropStealthBySpellCastSystemDescription dropStealthDesc = new DropStealthBySpellCastSystemDescription("drop_stealth_by_spell_cast", "drop_stealth_by_spell_cast");
            DropStealthBySpellCastSystem dropStealthSystem = new DropStealthBySpellCastSystem("drop_stealth_by_spell_cast", dropStealthDesc, _entityContext);
            _engine.Add(dropStealthSystem);
            _engineUpdateSystems.Add(dropStealthSystem);

            MoveSystemDescription moveDesc = new MoveSystemDescription("move", "move");
            MoveSystem moveSystem = new MoveSystem("move", moveDesc, _entityContext, _navGridModel.NavGridMovement, null, null, null, null);
            _engine.Add(moveSystem);
            _engineUpdateSystems.Add(moveSystem);

            StealthSystemDescription stealthDesc = new StealthSystemDescription("stealth", "stealth");
            StealthSystem stealthSystem = new StealthSystem("stealth", stealthDesc, _entityContext);
            _engine.Add(stealthSystem);
            _engineUpdateSystems.Add(stealthSystem);

            SpellCastFinishSystemDescription spellCastFinishDesc = new SpellCastFinishSystemDescription("spell_cast_finish", "spell_cast_finish");
            SpellCastFinishSystem spellCastFinishSystem = new SpellCastFinishSystem("spell_cast_finish", spellCastFinishDesc, _entityContext);
            _engine.Add(spellCastFinishSystem);
            _engineUpdateSystems.Add(spellCastFinishSystem);

            ClearPlayerInputSystemDescription clearPlayerInputDesc = new ClearPlayerInputSystemDescription("clear_player_input", "clear_player_input");
            ClearPlayerInputSystem clearPlayerInputSystem = new ClearPlayerInputSystem("clear_player_input", clearPlayerInputDesc, _entityContext);
            _engine.Add(clearPlayerInputSystem);
            _engineUpdateSystems.Add(clearPlayerInputSystem);
        }

        // PORTED_RVA: 0x8a0b528
        private void RemoveSystems()
        {
            foreach (ISystem system in _engineSystems)
            {
                _engine.Remove(system);
            }

            _engineSystems.Clear();

            foreach (IUpdateSystem system in _engineUpdateSystems)
            {
                _engine.Remove(system);
            }

            _engineUpdateSystems.Clear();
        }

        // PORTED_RVA: 0x8a0bcec
        private IEnumerable<ISystem> GetEngineSystems()
        {
            string[] names = new string[]
            {
                "player_movement_input",
                "stop_cast_input",
                "target_input",
                "spell_input",
                "stealth_input",
                "selected_spell_controller",
                "stealth_state_system",
                "spell_cast",
                "drop_stealth_by_spell_cast",
                "move",
                "stealth",
                "spell_cast_finish",
                "clear_player_input"
            };
            foreach (string name in names)
            {
                yield return _engine.Get(name);
            }
        }

        // PORTED_RVA: 0x8a0bea0
        public void AddListener()
        {
            _navGridModel.Inited += OnNavGridInited;
            _navGridModel.Cleared += OnNavGridCleared;
            _entitiesModel.ContainerAdded += OnContainerAdded;
        }

        // PORTED_RVA: 0x8a0c19c
        public void RemoveListener()
        {
            _navGridModel.Inited -= OnNavGridInited;
            _navGridModel.Cleared -= OnNavGridCleared;
            _entitiesModel.ContainerAdded -= OnContainerAdded;
        }
    }
}
