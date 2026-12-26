// PORTED_CLASS: Assets.Core.Manager.ModelViews.UseDefecateNormalButtonModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Manager.ModelViews
{
    public class UseDefecateNormalButtonModelState : CharacterUseButtonModelStateBase
    {
        // PORTED_RVA: 0x58558d0
        public string Icon { get; private set; }

        // PORTED_RVA: 0x58558e0
        public UseDefecateNormalButtonModelState(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            Icon = descrNode.GetString("icon", "");
        }

        // PORTED_RVA: 0x5855980
        public override bool Check(BattleContext context, CharacterModel character)
        {
            ConsumableResource consumableResource = character.Stats.Get<ConsumableResource>("defecate");
            IAmount amount = character.AvatarDescription.StatCriticals["defecate"];
            if (consumableResource.GetAmount() >= amount.Generate(context.Player, context.Player.Context.Arguments))
            {
                return !character.States["drag_box"].Activated;
            }
            return false;
        }
    }
}
