// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.ShopCumulativeBoxCurrentStageAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Shop.ShopCumulativeBox;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class ShopCumulativeBoxCurrentStageAmount : Amount
    {
        private readonly string _box;

        // PORTED_RVA: 0x47e6930
        public ShopCumulativeBoxCurrentStageAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _box = descrNode.GetString("box", string.Empty);
        }

        // PORTED_RVA: 0x47e69c0
        public ShopCumulativeBox GetCumulativeBox(IEntity entity)
        {
            return entity.Get<ShopCumulativeBoxes>("shop_cumulative_boxes")[_box];
        }

        // PORTED_RVA: 0x47e6ac0
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return entity.Get<ShopCumulativeBoxes>("shop_cumulative_boxes")[_box].CurrentStage;
        }
    }
}
