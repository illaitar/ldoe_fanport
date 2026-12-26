// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.LocationEntityActions
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Manager.GameEvents.Data;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class LocationEntityActions : IModel, ISerializableObject, IEnumerable<ILocationAction>, IEnumerable
    {
        private readonly List<ILocationAction> _actions;
        private readonly List<ILocationAction> _removeActions;
        private LocationEntityActionsState _currentState;

        // PORTED_RVA: 0x456eaf4
        public event LocationActionHandler OnAddAction;

        // PORTED_RVA: 0x456ec2c
        public event LocationActionHandler OnRemoveAction;

        // PORTED_RVA: 0x456ed64
        public event Action<LocationEntityActionsState> OnChanged;

        public bool IsSerializable
        {
            // PORTED_RVA: 0x456eec4
            get => true;
        }

        public bool IsRunning
        {
            // PORTED_RVA: 0x456eecc
            get => _currentState == LocationEntityActionsState.Run;
        }

        // PORTED_RVA: 0x4570224
        public LocationEntityActions()
        {
            _actions = new List<ILocationAction>();
            _removeActions = new List<ILocationAction>();
            _currentState = LocationEntityActionsState.None;
        }

        // PORTED_RVA: 0x456eedc
        public void AddAction(ILocationAction action)
        {
            if (_currentState != LocationEntityActionsState.Run)
            {
                return;
            }

            action.Init();
            _actions.Add(action);
            if (action.Owner is CharacterModel ownerCharacter)
            {
                ownerCharacter.AddLocationActionToHistory(action);
            }
            else if (action.Target is CharacterModel targetCharacter)
            {
                targetCharacter.AddLocationActionToHistory(action);
            }

            CallAddAction(action);
            action.Start();
            TriggerPlayerActionStarted(action);
        }

        // PORTED_RVA: 0x456f1b0
        private static void TriggerPlayerActionStarted(ILocationAction action)
        {
            BattleContext context = action.Context;
            if (context != null && context.Player != null && action.Owner == context.Player.Character && context.ManagerModelView != null)
            {
                GameEventsManager gameEvents = context.ManagerModelView.GameEventsManager;
                if (gameEvents != null && gameEvents.HasSubscribers(LocationActionStartedEventData.Id, typeof(LocationActionStartedEventData)))
                {
                    LocationActionDescriptionBase description = action.GetDescription();
                    string actionId = description != null ? description.Id : null;
                    string targetId = action.Target != null ? action.Target.LocationObjectId : null;
                    gameEvents.TriggerEvent(new LocationActionStartedEventData(actionId, targetId));
                }
            }
        }

        // PORTED_RVA: 0x456f4f8
        public void Start()
        {
            _currentState = LocationEntityActionsState.Run;
            CallStateChanged();
        }

        // PORTED_RVA: 0x456f53c
        public void Stop()
        {
            _currentState = LocationEntityActionsState.Stopping;
            CallStateChanged();
        }

        // PORTED_RVA: 0x456f564
        public void Update(double deltaTime)
        {
            if (_currentState == LocationEntityActionsState.Stopping)
            {
                StopActions();
            }
            else if (_currentState == LocationEntityActionsState.Run)
            {
                for (int i = 0; i < _actions.Count; i++)
                {
                    ILocationAction action = _actions[i];
                    if (action.CurrentStatus == LocationActionStatus.Complete)
                    {
                        _removeActions.Add(action);
                    }
                    else
                    {
                        action.Update(deltaTime);
                    }
                }

                DisposeRemoveActions();
            }
        }

        // PORTED_RVA: 0x456f7a0
        private void StopActions()
        {
            DisposeActions();
            CallStateChanged();
        }

        // PORTED_RVA: 0x456f960
        public void DisposeActions()
        {
            _currentState = LocationEntityActionsState.Stopped;
            for (int i = 0; i < _actions.Count; i++)
            {
                _actions[i].Dispose();
            }

            _actions.Clear();
        }

        // PORTED_RVA: 0x456faa4
        public void DisposeActionsByType(Predicate<string> actionTypeFilter)
        {
            foreach (ILocationAction action in _actions.Where(action => actionTypeFilter(action.Type)))
            {
                action.Dispose();
            }
        }

        // PORTED_RVA: 0x456fe84
        public void ForceDisposeActionsByOwnerTarget(ILocationObject ownerTarget)
        {
            for (int i = 0; i < _actions.Count; i++)
            {
                ILocationAction action = _actions[i];
                if (action.Owner == ownerTarget || action.Target == ownerTarget)
                {
                    _removeActions.Add(action);
                }
            }

            DisposeRemoveActions();
        }

        // PORTED_RVA: 0x456f7d4
        private void DisposeRemoveActions()
        {
            for (int i = 0; i < _removeActions.Count; i++)
            {
                ILocationAction action = _removeActions[i];
                action.Dispose();
                _actions.Remove(action);
                CallRemoveAction(action);
            }

            _removeActions.Clear();
        }

        // PORTED_RVA: 0x456f194
        private void CallAddAction(ILocationAction action)
        {
            OnAddAction?.Invoke(action);
        }

        // PORTED_RVA: 0x4570078
        private void CallRemoveAction(ILocationAction action)
        {
            OnRemoveAction?.Invoke(action);
        }

        // PORTED_RVA: 0x456f51c
        private void CallStateChanged()
        {
            OnChanged?.Invoke(_currentState);
        }

        // PORTED_RVA: 0x4570094
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x4570190
        public IEnumerator<ILocationAction> GetEnumerator()
        {
            return _actions.GetEnumerator();
        }

        // PORTED_RVA: 0x4570220
        IEnumerator IEnumerable.GetEnumerator()
        {
            return _actions.GetEnumerator();
        }
    }
}
