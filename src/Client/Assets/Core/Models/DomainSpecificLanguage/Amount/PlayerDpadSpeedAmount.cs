// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.PlayerDpadSpeedAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class PlayerDpadSpeedAmount : Amount
    {
        // PORTED_RVA: 0x47deab0
        public PlayerDpadSpeedAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47deab8
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return entity.Context.Player.Character.CurrentDpadSpeed;
        }
    }
}
