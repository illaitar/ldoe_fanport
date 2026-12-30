// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerActions
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Game.Battle.Location.Generation.LocationTerrain
{
    public sealed class LocationControllerActions : global::Assets.Core.Any.BaseCoreController
    {
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController _locationController;
        private readonly global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.DomainSpecificLanguage.LocationActions.ILocationAction, global::Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ILocationActionView> _actionViews = new Dictionary<ILocationAction, ILocationActionView>();
        private readonly global::Assets.Core.Models.Users.LocationModel _location;

        // PORTED_RVA: 0x4b2654c
        public LocationControllerActions(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationController locationController)
        {
            _locationController = locationController;
            _location = _locationController.LocationModel;
        }

        // PORTED_RVA: 0x4b26660
        protected override void OnActivate()
        {
            _location.Actions.OnAddAction += TryCreateActionView;
            _location.Actions.OnRemoveAction += TryDisposeActionView;
            _location.ControlActions.OnAddAction += TryCreateActionView;
            _location.ControlActions.OnRemoveAction += TryDisposeActionView;
        }

        // PORTED_RVA: 0x4b267c8
        protected override void OnDeactivate()
        {
            _location.Actions.OnAddAction -= TryCreateActionView;
            _location.Actions.OnRemoveAction -= TryDisposeActionView;
            _location.ControlActions.OnAddAction -= TryCreateActionView;
            _location.ControlActions.OnRemoveAction -= TryDisposeActionView;
            foreach (KeyValuePair<ILocationAction, ILocationActionView> pair in _actionViews)
            {
                pair.Value.Dispose();
            }
            _actionViews.Clear();
        }

        // PORTED_RVA: 0x4b26ad0
        public void TryCreateView(global::Assets.Core.Models.Characters.CharacterModel character)
        {
            foreach (ILocationAction action in character.LocationActionsHistory)
            {
                if (action.CurrentStatus == LocationActionStatus.Running && !_actionViews.ContainsKey(action))
                {
                    TryCreateActionView(action);
                }
            }
        }

        // PORTED_RVA: 0x4b27008
        public void TryDisposeView(global::Assets.Core.Models.Characters.CharacterModel character)
        {
            foreach (ILocationAction action in character.LocationActionsHistory)
            {
                if (action.CurrentStatus == LocationActionStatus.Running)
                {
                    TryDisposeActionView(action);
                }
            }
        }

        // PORTED_RVA: 0x4b26cf4
        private void TryCreateActionView(global::Assets.Core.Models.DomainSpecificLanguage.LocationActions.ILocationAction action)
        {
            if (!CanViewBeCreated(action))
            {
                return;
            }
            LocationActionViewDescriptionBase viewDescription = _locationController.Manager.References.LocationActionsView.Get<LocationActionViewDescriptionBase>(action.GetDescription().Id);
            ILocationActionView view = FactoryManager.Factory.Build<ILocationActionView>(viewDescription.Type, _locationController.Manager, _locationController.BattleController, action);
            view.Init();
            _actionViews.Add(action, view);
        }

        // PORTED_RVA: 0x4b271e4
        private void TryDisposeActionView(global::Assets.Core.Models.DomainSpecificLanguage.LocationActions.ILocationAction action)
        {
            if (!action.GetDescription().CreateView)
            {
                return;
            }
            if (!_actionViews.TryGetValue(action, out ILocationActionView view))
            {
                AnalyticsManager.TrackClientError("LocationControllerActions::OnRemoveAction::" + action.Type + "::" + _locationController.LocationModel.Id, string.Empty);
                return;
            }
            view.Dispose();
            _actionViews.Remove(action);
        }

        // PORTED_RVA: 0x4b27474
        private bool CanViewBeCreated(global::Assets.Core.Models.DomainSpecificLanguage.LocationActions.ILocationAction action)
        {
            if (!action.GetDescription().CreateView)
            {
                return false;
            }
            if (action.CurrentStatus == LocationActionStatus.Complete)
            {
                return false;
            }
            LocationCharactersController charactersController = _locationController.BattleController.LocationCharactersController;
            if (action.Owner is CharacterModel ownerCharacter)
            {
                if (charactersController.IsCharacterScheduledOrAlreadyCulled(ownerCharacter)
                    || !_locationController.BattleController.Characters.ContainsKey(ownerCharacter))
                {
                    return false;
                }
            }
            if (action.Target is CharacterModel targetCharacter)
            {
                return !charactersController.IsCharacterScheduledOrAlreadyCulled(targetCharacter);
            }
            return true;
        }
    }
}
