// PORTED_CLASS: Assets.Core.Game.Dialogs.Craft.Controllers.DescriptionResourceCostController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using UnityEngine;
using UnityEngine.EventSystems;
using Assets.Core.Manager;
using Assets.Core.Game.Dialogs.Craft.Containers;

namespace Assets.Core.Game.Dialogs.Craft.Controllers
{
    public class DescriptionResourceCostController : ControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        public DescriptionResourceCostContainer Container;
        private const int _maxDisplayedAmountValue = 999;
        private const string _maxDisplayedAmountLabel = "999+";
        private GameManager _manager;
        private string _id;
        private string _name;
        private string _description;

        // PORTED_RVA: 0x521d738
        public void Init(GameManager manager)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x521d740
        public void SetItem(string stackId, int currentAmount, int needAmount)
        {
            var stackView = _manager.References.InventoryStackViews[stackId];
            _id = stackView.Id;
            _name = stackView.Name;
            _description = stackView.Description;
            Container.Image.sprite = _manager.LoadManager.GetSprite(stackView.Sprite);
            Container.Image.SetNativeSize();
            SetAmount(currentAmount, needAmount);
        }

        // PORTED_RVA: 0x521dac8
        public void SetResource(string resourceId, double currentAmount, int needAmount)
        {
            var resourceView = _manager.References.ResourceViewDescriptions[resourceId];
            _id = resourceView.Id;
            _name = resourceView.Name;
            _description = resourceView.Description;
            Container.Image.sprite = _manager.LoadManager.GetSprite(resourceView.Icon);
            Container.Image.SetNativeSize();
            SetAmount(currentAmount, needAmount);
        }

        // PORTED_RVA: 0x521d864
        private void SetAmount(double currentAmount, int needAmount)
        {
            string curPart = string.Format("<size={0}>{1}</size>", Container.CurrentAmountSize, GetClampedAmountLabel(currentAmount));
            string color = currentAmount >= needAmount ? Container.CurrentAmountColor : Container.NotEnoughAmountColor;
            string coloredCur = string.Concat(new[]
            {
                "<color=",
                color,
                ">",
                curPart,
                "</color>"
            });
            Container.NeedAmountLabel.text = string.Format("{0}<size={1}>/{2}</size>", coloredCur, Container.NeedAmountSize, needAmount);
        }

        // PORTED_RVA: 0x521dbf4
        private static string GetClampedAmountLabel(double amount)
        {
            return amount > _maxDisplayedAmountValue ? _maxDisplayedAmountLabel : amount.ToString();
        }

        // PORTED_RVA: 0x521dc5c
        public void OnPointerDown(PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.ShowTooltip(_name, _description, CachedTransform.position, Vector3.zero);
        }

        // PORTED_RVA: 0x521dcc8
        public void OnPointerUp(PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x521dcf4
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x521dcf8
        public DescriptionResourceCostController()
        {
        }
    }
}
