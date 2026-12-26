// PORTED_CLASS: Assets.Core.Models.QuestsNew.GameEventHandlers.FailTaskGameEventHandlerDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager.GameEvents;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.QuestsNew.GameEventHandlers
{
    public sealed class FailTaskGameEventHandlerDescription : TaskGameEventHandlerDescription
    {
        // PORTED_RVA: 0x5c7cc4c
        public FailTaskGameEventHandlerDescription(IDictionary<string, object> initNode)
            : base(initNode)
        {
        }

        // PORTED_RVA: 0x5c7cd68
        public override void Execute(TaskModel taskModel, IPlayer player, IArguments arguments)
        {
            taskModel.Fail();
        }

        // PORTED_RVA: 0x5c7cd80
        public override bool CheckParameters(IGameEventData data)
        {
            return true;
        }
    }
}
