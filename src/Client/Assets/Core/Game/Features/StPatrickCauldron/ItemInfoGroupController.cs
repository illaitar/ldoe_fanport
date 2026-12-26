// PORTED_CLASS: Assets.Core.Game.Features.StPatrickCauldron.ItemInfoGroupController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Features.StPatrickCauldron
{
    public class ItemInfoGroupController : BaseCoreController
    {
        private GameManager _manager;
        private ItemInfoPointsContainer _container;
        private ItemGroupInfo _info;
        private TooltipModelView _tooltipModelView;
        private readonly IInventoryStack _stack;

        // PORTED_RVA: 0x485feac
        public ItemInfoPointsContainer Container => _container;

        // PORTED_RVA: 0x485feb4
        public ItemInfoGroupController(GameManager manager, ItemInfoPointsContainer container, ItemGroupInfo info)
        {
            _manager = manager;
            _container = container;
            _info = info;
            _tooltipModelView = _manager.ModelView.TooltipModelView;

            InventoryStackDescription description = _manager.References.InventoryStacks[_info.Preview];
            _stack = FactoryManager.Factory.Build<IInventoryStack>(description.Type, description.Id, description, EmptyRaw.Default);
        }

        // PORTED_RVA: 0x4860154
        protected override void OnActivate()
        {
            Attach();
            Draw(_info);
        }

        // PORTED_RVA: 0x4860170
        private void Attach()
        {
            _container.Button.Down += ShowTooltip;
            _container.Button.Up += HideTooltip;
        }

        // PORTED_RVA: 0x4860258
        private void Draw(ItemGroupInfo info)
        {
            _container.Icon.sprite = _manager.LoadManager.GetSprite(info.SpriteId);
            _container.Title.text = LocalizationManager.GetTermTranslation(info.Title, true);

            if (info.SimplePoints < 0)
            {
                _container.GoldPointsGo.SetSafeActive(info.GoldPoints > 0);
                _container.GoldPoints.text = string.Format("+{0}", info.GoldPoints);
                _container.SilverPointsGo.SetSafeActive(info.SilverPoints > 0);
                _container.SilverPoints.text = string.Format("+{0}", info.SilverPoints);
                _container.BronzePointsGo.SetSafeActive(info.BronzePoints > 0);
                _container.BronzePoints.text = string.Format("+{0}", info.BronzePoints);
            }
            else
            {
                _container.SimplePointsGo.SetSafeActive(true);
                _container.SimplePoints.text = string.Format("+{0}", info.SimplePoints);
            }
        }

        // PORTED_RVA: 0x48604e4
        private void ShowTooltip()
        {
            Transform iconTransform = _container.Icon.transform;
            Vector3 position = iconTransform.position;
            Rect rect = ((RectTransform)iconTransform).rect;
            Vector3 offset = Vector3.up * rect.height * 0.5f;
            _tooltipModelView.ShowInventoryStackTooltip(_stack, position, offset, false);
        }

        // PORTED_RVA: 0x486064c
        private void HideTooltip()
        {
            _tooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x4860664
        private void Detach()
        {
            _container.Button.Down -= ShowTooltip;
            _container.Button.Up -= HideTooltip;
        }

        // PORTED_RVA: 0x486074c
        protected override void OnDeactivate()
        {
            Detach();
            HideTooltip();
        }
    }
}
