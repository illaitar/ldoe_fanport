// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CatHouse.FishGroupController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.CatHouse
{
    public class FishGroupController : BaseCoreController
    {
        private GameManager _manager;
        private FishGroupContainer _container;
        private FishGroupInfo _info;
        private TooltipModelView _tooltipModelView;
        private readonly IInventoryStack _stack;

        // PORTED_RVA: 0x51654b8
        public FishGroupController(GameManager manager, FishGroupContainer container, FishGroupInfo info)
        {
            _manager = manager;
            _container = container;
            _info = info;
            _tooltipModelView = _manager.ModelView.TooltipModelView;

            InventoryStackDescription description = _manager.References.InventoryStacks[_info.FishPreview];
            _stack = FactoryManager.Factory.Build<IInventoryStack>(description.Type, description.Id, description, EmptyRaw.Default);
        }

        // PORTED_RVA: 0x5165758
        protected override void OnActivate()
        {
            Attach();
            Draw(_info);
        }

        // PORTED_RVA: 0x5165774
        private void Attach()
        {
            _container.Button.Down += ShowTooltip;
            _container.Button.Up += HideTooltip;
        }

        // PORTED_RVA: 0x516585c
        private void Draw(FishGroupInfo info)
        {
            _container.Icon.sprite = _manager.LoadManager.GetSprite(info.SpriteId);
            _container.Title.text = LocalizationManager.GetTermTranslation(info.Title, true, 0, true, false, null, null, true);

            _container.GoldPointsGo.SetSafeActive(info.GoldPoints > 0);
            _container.GoldPoints.text = string.Format("+{0}", info.GoldPoints);

            _container.SilverPointsGo.SetSafeActive(info.SilverPoints > 0);
            _container.SilverPoints.text = string.Format("+{0}", info.SilverPoints);

            _container.BronzePointsGo.SetSafeActive(info.BronzePoints > 0);
            _container.BronzePoints.text = string.Format("+{0}", info.BronzePoints);
        }

        // PORTED_RVA: 0x5165aa4
        private void ShowTooltip()
        {
            Transform iconTransform = _container.Icon.transform;
            Vector3 position = iconTransform.position;
            Rect rect = ((RectTransform)iconTransform).rect;
            Vector3 offset = Vector3.up * rect.height * 0.5f;
            _tooltipModelView.ShowInventoryStackTooltip(_stack, position, offset, false);
        }

        // PORTED_RVA: 0x5165c0c
        private void HideTooltip()
        {
            _tooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x5165c24
        private void Detach()
        {
            _container.Button.Down -= ShowTooltip;
            _container.Button.Up -= HideTooltip;
        }

        // PORTED_RVA: 0x5165d0c
        protected override void OnDeactivate()
        {
            Detach();
            _tooltipModelView.HideTooltip();
        }
    }
}
