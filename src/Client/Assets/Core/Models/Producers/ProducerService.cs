// PORTED_CLASS: Assets.Core.Models.Producers.ProducerService
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Users;
using LocalPackages.Producer.Runtime;

namespace Assets.Core.Models.Producers
{
    public class ProducerService
    {
        private readonly IndependentEventService _independentEvents = new IndependentEventService();
        private GameManager _game;
        private LocationModel _eventLocation;
        private bool _gameReadyEventSent;
        private IReadOnlyList<string> _resumedPlayerProducers;

        // PORTED_RVA: 0x5c9074c
        public WorldProducerClock Clock { get; } = new WorldProducerClock();

        // PORTED_RVA: 0x5c90754
        // PORTED_RVA: 0x5c9075c
        public ProducerManager Manager { get; private set; }

        // PORTED_RVA: 0x5c90764
        // PORTED_RVA: 0x5c9076c
        public ProducerScopes Scopes { get; private set; }

        // PORTED_RVA: 0x5c90774
        // PORTED_RVA: 0x5c9077c
        public ProducerQuests Quests { get; private set; }

        // PORTED_RVA: 0x5c90784
        public void Reinitialize(GameManager game)
        {
            Quests?.Detach();
            Manager?.Dispose();
            Scopes?.EndAll();

            _game = game;
            _eventLocation = null;
            _resumedPlayerProducers = null;
            _gameReadyEventSent = false;

            if (game == null)
            {
                return;
            }

            _independentEvents.Initialize(game.References.IndependentEvents);
            Manager = new ProducerManager(
                game.References.Producers,
                game.EntityContext,
                // PORTED_RVA: 0x5c91034
                (type, description, context) => FactoryManager.Factory.Build<ProducerTask>(type, description, context),
                Clock,
                game.GameEventsManager);
            Scopes = new ProducerScopes();
            Quests = new ProducerQuests(Manager, Scopes, game.References.QuestCatalog);
            Manager.AttachQuestJournal(Quests);
        }

        // PORTED_RVA: 0x5c90a4c
        public void OnGameReady()
        {
            Quests.Attach(_game.Player);
            if (!_gameReadyEventSent)
            {
                _gameReadyEventSent = true;
                _resumedPlayerProducers = Manager.ResumeSavedProducers(Scopes.Root);
                Dispatch(IndependentEventCatalog.GameReady, _game.LocationsManager.CurrentLocation);
            }

            Manager.AutostartProducers(Scopes.Root, _resumedPlayerProducers);
        }

        // PORTED_RVA: 0x5c90cd0
        public void OnLocationEntered(LocationModel location)
        {
            _eventLocation = location;
            if (location == null)
            {
                return;
            }

            Quests.Attach(_game.Player);
            Manager.ResumeSavedProducers(Scopes.ForLocation(location));
            Dispatch(IndependentEventCatalog.LocationReady, location);
        }

        // PORTED_RVA: 0x5c90d9c
        public void EndLocationVisit()
        {
            LocationModel location = _eventLocation;
            _eventLocation = null;
            if (location != null)
            {
                Dispatch(IndependentEventCatalog.LocationLeaving, location);
            }

            Scopes.EndLocationVisit();
        }

        // PORTED_RVA: 0x5c90b30
        private void Dispatch(string eventId, LocationModel location)
        {
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddEntity("player", _game.Player);
            arguments.AddEntity("character", _game.Player.Character);
            arguments.AddEntity("location", location);
            arguments.AddEntity("current_location", location);

            string filterValue = eventId == IndependentEventCatalog.GameReady ? null : location.Description.Id;
            _independentEvents.Dispatch(eventId, filterValue, _game.Player, arguments);
        }

        // PORTED_RVA: 0x5c90e28
        public void Tick(float deltaTime)
        {
            Clock.Advance(deltaTime);
            Quests?.Tick();
            Manager?.Update();
        }

        // PORTED_RVA: 0x5c90e98
        public void PrepareForSave()
        {
            Quests?.PrepareForSave();
        }

        // PORTED_RVA: 0x5c90ed4
        public void Shutdown()
        {
            Quests?.Detach();
            _eventLocation = null;
            Manager?.Dispose();
        }

        // PORTED_RVA: 0x5c90f14
        public ProducerService()
        {
        }
    }
}
