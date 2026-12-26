// PORTED_CLASS: Assets.Core.Models.QuestsNew.GameEventHandlers.TaskGameEventHandlerDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager.GameEvents;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Users;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.QuestsNew.GameEventHandlers
{
    public abstract class TaskGameEventHandlerDescription : global::Assets.Core.Models.Description.Description, IGameEventHandlerDescription, ITyped
    {
        // PORTED_RVA: 0x5c7de6c
        public string Type { get; }

        // PORTED_RVA: 0x5c7de74
        public string Event { get; }

        // PORTED_RVA: 0x5c7de7c
        public bool CheckPreviousEventOnStart { get; }

        // PORTED_RVA: 0x5c7cc50
        protected TaskGameEventHandlerDescription(IDictionary<string, object> initNode)
            : base(string.Empty, initNode)
        {
            Type = initNode.GetString("type", string.Empty);
            Event = initNode.GetString("event", string.Empty);
            CheckPreviousEventOnStart = initNode.GetBool("check_previous_event_on_start", false);
        }

        public abstract void Execute(TaskModel taskModel, IPlayer player, IArguments arguments);

        public abstract bool CheckParameters(IGameEventData data);

        // PORTED_RVA: 0x5c7de84
        public virtual bool TryExecuteByCurrentState(TaskModel taskModel, IPlayer player, IArguments arguments)
        {
            return false;
        }
    }
}
