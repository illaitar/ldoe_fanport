// PORTED_CLASS: LocalPackages.Producer.Tasks.RunLocationActionTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Tasks
{
    public class RunLocationActionTask : ProducerTask<RunLocationActionTaskDescription>
    {
        private readonly List<ILocationAction> _started;

        // PORTED_RVA: 0x48d5b48
        public override bool IsInstant => !Description.WaitForEnd;

        // PORTED_RVA: 0x48d5ba8
        public override bool NeedsTick => Description.WaitForEnd;

        // PORTED_RVA: 0x48d5a94
        public RunLocationActionTask(RunLocationActionTaskDescription description, IProducerContext context)
            : base(description, context)
        {
            _started = new List<ILocationAction>();
        }

        // PORTED_RVA: 0x48d5c00
        protected override void OnStart()
        {
            _started.Clear();

            string actionId = Values.Read("action_id", Description.ActionId);
            if (string.IsNullOrEmpty(actionId))
            {
                Fail();
                return;
            }

            LocationModel location = Context.Location;
            if (location == null)
            {
                Fail();
                return;
            }

            var references = Context.EntityContext?.References;
            if (references?.LocationActions == null
                || !references.LocationActions.TryGetValue(actionId, out LocationActionDescriptionBase actionDescription)
                || !TryResolveActionTarget(location, out ILocationObject actionTarget))
            {
                Fail();
                return;
            }

            if (Description.Target == LocationActionTarget.Target)
            {
                RunForTracked(actionDescription, actionTarget);
            }
            else if (Description.Target == LocationActionTarget.PlayerToTracked)
            {
                RunFromPlayerToTracked(actionDescription);
            }
            else
            {
                RunForPlayer(actionDescription, actionTarget);
            }

            if (!_started.Exists(HasStarted))
            {
                Fail();
                return;
            }

            if (!Description.WaitForEnd)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x48d66c8
        protected override bool CanComplete()
        {
            return !_started.Exists(ProducerAvatars.IsRunning);
        }

        // PORTED_RVA: 0x48d6778
        protected override void OnStop()
        {
            CancelRunningActions();
            _started.Clear();
        }

        // PORTED_RVA: 0x48d6afc
        protected override void OnComplete()
        {
            _started.Clear();
        }

        // PORTED_RVA: 0x48d6b6c
        protected override void OnReset()
        {
            CancelRunningActions();
            _started.Clear();
        }

        // PORTED_RVA: 0x48d6bdc
        public override string GetRuntimeDisplayValue()
        {
            return TaskState == ProducerTaskState.Running ? "Ждёт конца действия" : null;
        }

        // PORTED_RVA: 0x48d5fb4
        private void Fail()
        {
            Complete(Description.FailedOutput
                ? RunLocationActionTaskDescription.FailedFlowPort
                : FlowPort.Default);
        }

        // PORTED_RVA: 0x48d6c2c
        private static bool HasStarted(ILocationAction action)
        {
            return action.CurrentStatus != LocationActionStatus.None;
        }

        // PORTED_RVA: 0x48d67f0
        private void CancelRunningActions()
        {
            CharacterModel player = Context.EntityContext?.Player?.Character;
            foreach (ILocationAction action in _started)
            {
                if (!ProducerAvatars.IsRunning(action))
                {
                    continue;
                }

                if (action.Owner is CharacterModel owner && owner != player)
                {
                    ProducerAvatars.CancelActions(owner, Context);
                }
            }
        }

        // PORTED_RVA: 0x48d6064
        private bool TryResolveActionTarget(LocationModel location, out ILocationObject actionTarget)
        {
            actionTarget = null;
            string targetId = Description.ActionTarget.Read(Values);
            if (string.IsNullOrEmpty(targetId))
            {
                return true;
            }

            ILocationObject resolved = (ILocationObject)location.LocationObjects.GetItem(targetId)
                ?? (ILocationObject)location.LootObjects.GetItem(targetId)
                ?? location.Characters.GetItem(targetId);
            actionTarget = resolved;
            if (actionTarget == null)
            {
                return false;
            }

            return (actionTarget is LocationObjectModel locObj && !locObj.IsDead)
                || (actionTarget is CharacterModel ch && !ch.IsDead);
        }

        // PORTED_RVA: 0x48d6684
        private void RunForPlayer(LocationActionDescriptionBase actionDescription, ILocationObject actionTarget)
        {
            CharacterModel player = ResolvePlayer();
            if (player == null)
            {
                return;
            }

            RunAction(actionDescription, player, actionTarget);
        }

        // PORTED_RVA: 0x48d626c
        private void RunForTracked(LocationActionDescriptionBase actionDescription, ILocationObject actionTarget)
        {
            HashSet<string> ids = ResolveTracked(out _);
            if (ids == null)
            {
                return;
            }

            foreach (string id in ids)
            {
                CharacterModel character = Context.Location.Characters.GetItem(id);
                if (character != null && !character.IsDead)
                {
                    RunAction(actionDescription, character, actionTarget);
                }
            }

            _ = LogsTrace;
        }

        // PORTED_RVA: 0x48d64f0
        private void RunFromPlayerToTracked(LocationActionDescriptionBase actionDescription)
        {
            CharacterModel player = ResolvePlayer();
            if (player == null)
            {
                return;
            }

            HashSet<string> ids = ResolveTracked(out _);
            if (ids == null)
            {
                return;
            }

            foreach (string id in ids)
            {
                ILocationObject target = ResolveTrackedTarget(id);
                if (target != null)
                {
                    RunAction(actionDescription, player, target);
                }
            }

            _ = LogsTrace;
        }

        // PORTED_RVA: 0x48d6cd4
        private CharacterModel ResolvePlayer()
        {
            CharacterModel player = Context.EntityContext?.Player?.Character;
            if (player != null)
            {
                return player;
            }

            return Context.Entity?.TryGet<CharacterModel>("character");
        }

        // PORTED_RVA: 0x48d7250
        private HashSet<string> ResolveTracked(out string trackingKey)
        {
            trackingKey = Values.Read("tracking_key", Description.TrackingKey);
            if (string.IsNullOrEmpty(trackingKey))
            {
                return null;
            }

            HashSet<string> ids = Context.EntityTracker.GetAll(trackingKey);
            return ids != null && ids.Count != 0 ? ids : null;
        }

        // PORTED_RVA: 0x48d73cc
        private ILocationObject ResolveTrackedTarget(string index)
        {
            LocationModel location = Context.Location;
            ILocationObject target = location.LocationObjects.GetItem(index);
            if (target != null)
            {
                return target;
            }

            CharacterModel character = location.Characters.GetItem(index);
            if (character != null && !character.IsDead)
            {
                return character;
            }

            return null;
        }

        // PORTED_RVA: 0x48d6f10
        private void RunAction(LocationActionDescriptionBase actionDescription, ILocationObject owner, ILocationObject target)
        {
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(
                actionDescription.Type,
                new object[] { actionDescription, Context.Location.BattleContext, owner, target });
            Context.Location.Actions.AddAction(action);
            _started.Add(action);
        }
    }
}
