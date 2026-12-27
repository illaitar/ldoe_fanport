// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionResourceSlotController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Common.ReactCore;
using I2.Loc;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs.Companions
{
    internal sealed class CompanionResourceSlotController : IController
    {
        private readonly GameManager _manager;
        private readonly CompanionResourceSlotContainer _view;
        private readonly CompanionTooltipController _tooltip;
        private CompanionPriceItem _item;

        // PORTED_RVA: 0x5308758
        public CompanionResourceSlotController(GameManager manager, CompanionResourceSlotContainer view)
        {
            _manager = manager;
            _view = view;
            _tooltip = new CompanionTooltipController(manager, view, GetText);
        }

        // PORTED_RVA: 0x530e440
        public void Activate()
        {
            _tooltip.Activate();
        }

        // PORTED_RVA: 0x530e454
        public void Deactivate()
        {
            _tooltip.Deactivate();
            _view.RemoveFromHierarchy();
        }

        // PORTED_RVA: 0x53084dc
        public void Draw(CompanionPriceItem item)
        {
            if (_item.Icon != item.Icon)
            {
                _view.Icon.style.backgroundImage = new StyleBackground(Background.FromSprite(_manager.LoadManager.GetSprite(item.Icon)));
            }

            _item = item;
            UiToolkitViewUtils.SetText(_view.Count, item.FormatAmount());
        }

        // PORTED_RVA: 0x530e480
        private (string, string) GetText()
        {
            return (
                LocalizationManager.GetTermTranslation(_item.Name, true),
                LocalizationManager.GetTermTranslation(_item.Description, true)
            );
        }
    }
}
