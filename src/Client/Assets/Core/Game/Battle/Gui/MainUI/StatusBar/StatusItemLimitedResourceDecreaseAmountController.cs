// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.StatusBar.StatusItemLimitedResourceDecreaseAmountController
using Assets.Core.Any.SpeechHud;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.StatusBar
{
    public class StatusItemLimitedResourceDecreaseAmountController : StatusItemController<LimitedResource>
    {
        // PORTED_RVA: 0x4ccf998
        public StatusItemLimitedResourceDecreaseAmountController(
            EntityContext context,
            StatusItemContainer container,
            Transform targetTransform,
            LimitedResource resource,
            IAmount criticalAmount,
            IAmount damageAmount,
            SpeechController speechController,
            string criticalStr,
            string damageStr)
            : base(context, container, targetTransform, resource, criticalAmount, damageAmount, speechController, criticalStr, damageStr)
        {
        }

        // PORTED_RVA: 0x4ccfa5c
        protected override float GetAmount()
        {
            return (float)Resource.DecreaseAmount;
        }
    }
}
