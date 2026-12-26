// PORTED_CLASS: Assets.Core.Manager.ModelViews.UseDefecateCriticalButtonModelState
using System;
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Manager.ModelViews
{
    public class UseDefecateCriticalButtonModelState : CharacterUseButtonModelStateBase
    {
        // PORTED_RVA: 0x585543c
        public string Icon { get; }

        // PORTED_RVA: 0x5855444
        public UseDefecateCriticalButtonModelState(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            Icon = descrNode.GetString("icon", "");
        }

        // PORTED_RVA: 0x58554e4
        public override bool Check(BattleContext context, CharacterModel character)
        {
            ConsumableResource consumableResource = character.Stats.Get<ConsumableResource>("defecate");
            if (Math.Abs(consumableResource.GetAmount() - (double)consumableResource.Maximum) < 0.001)
            {
                return !character.States["drag_box"].Activated;
            }
            return false;
        }

        // PORTED_RVA: 0x5855754
        protected override ILocationObject GetTarget(ILocationObject owner)
        {
            return null;
        }
    }
}
