// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CatHouse.KittenFeedGroupController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Extensions;
using I2.Loc;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs.Inventory.CatHouse
{
    public class KittenFeedGroupController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly KittenFeedGroupContainer _container;
        private readonly string _stackId;
        private readonly IAmount _amount;
        private readonly TooltipModelView _tooltipModelView;
        private readonly IInventoryStack _stack;

        // PORTED_RVA: 0x5166bac
        public KittenFeedGroupController(GameManager manager, KittenFeedGroupContainer container, string stackId, IAmount amount)
        {
            _manager = manager;
            _container = container;
            _stackId = stackId;
            _amount = amount;
            _tooltipModelView = _manager.ModelView.TooltipModelView;

            InventoryStackDescription description = _manager.References.InventoryStacks[_stackId];
            _stack = FactoryManager.Factory.Build<IInventoryStack>(description.Type, description.Id, description, EmptyRaw.Default);
        }

        // PORTED_RVA: 0x5166e58
        protected override void OnActivate()
        {
            Attach();
            Draw();
        }

        // PORTED_RVA: 0x5166e70
        private void Attach()
        {
            _container.Button.Down += ShowTooltip;
            _container.Button.Up += HideTooltip;
        }

        // PORTED_RVA: 0x5166f58
        private void Draw()
        {
            InventoryStackView view = _manager.References.InventoryStackViews[_stackId];
            _container.Icon.sprite = _manager.LoadManager.GetSprite(view.Sprite);
            _container.Title.text = LocalizationManager.GetTermTranslation(view.Name, true, 0, true, false, null, null, true);
            double seconds = _amount.Generate(_manager.Player);
            _container.TimeText.SetText("+" + TextHelper.ParsTime(seconds, false));
        }

        // PORTED_RVA: 0x5167194
        private void ShowTooltip()
        {
            Transform iconTransform = _container.Icon.transform;
            Vector3 position = iconTransform.position;
            Rect rect = ((RectTransform)iconTransform).rect;
            Vector3 offset = Vector3.up * rect.height * 0.5f;
            _tooltipModelView.ShowInventoryStackTooltip(_stack, position, offset, false);
        }

        // PORTED_RVA: 0x51672fc
        private void HideTooltip()
        {
            _tooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x5167314
        private void Detach()
        {
            _container.Button.Down -= ShowTooltip;
            _container.Button.Up -= HideTooltip;
        }

        // PORTED_RVA: 0x51673fc
        protected override void OnDeactivate()
        {
            Detach();
            _tooltipModelView.HideTooltip();
        }
    }
}
