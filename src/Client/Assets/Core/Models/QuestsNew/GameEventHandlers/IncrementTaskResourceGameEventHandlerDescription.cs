// PORTED_CLASS: Assets.Core.Models.QuestsNew.GameEventHandlers.IncrementTaskResourceGameEventHandlerDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager.GameEvents;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.QuestsNew.GameEventHandlers
{
    public sealed class IncrementTaskResourceGameEventHandlerDescription : TaskGameEventHandlerDescription
    {
        private readonly IAmount _incrementAmount;

        // PORTED_RVA: 0x5c7cd88
        public IncrementTaskResourceGameEventHandlerDescription(IDictionary<string, object> initNode)
            : base(initNode)
        {
            _incrementAmount = BuildTypedDescription<IAmount>(initNode.GetValue("increment_amount", 0));
        }

        // PORTED_RVA: 0x5c7ceb4
        public override void Execute(TaskModel taskModel, IPlayer player, IArguments arguments)
        {
            double value = _incrementAmount.Generate(player, arguments);
            taskModel.IncrementTaskCounter((int)value, taskModel.Description.ForceIncrement);
        }

        // PORTED_RVA: 0x5c7d020
        public override bool CheckParameters(IGameEventData data)
        {
            return true;
        }
    }
}
