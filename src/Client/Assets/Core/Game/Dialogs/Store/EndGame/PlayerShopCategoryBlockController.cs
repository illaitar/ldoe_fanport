// PORTED_CLASS: Assets.Core.Game.Dialogs.Store.EndGame.PlayerShopCategoryBlockController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Shop.Views;
using Assets.Core.Manager;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Store.EndGame
{
    public class PlayerShopCategoryBlockController : ShowHideBaseCoreController
    {
        private readonly GameManager _manager;
        private readonly EndGameShop _model;
        private readonly EndGameShopBlockDescription _description;
        private readonly PlayerShopCategoryBlockContainer _container;
        private readonly ScrollRect _scrollRect;
        private readonly List<EndGameShopItemController> _slots;
        private readonly float _animationDelay;
        private EndGameShopNewItemsTracker _newTracker;

        // PORTED_RVA: 0x4e17fe0
        public PlayerShopCategoryBlockController(
            GameManager manager,
            EndGameShop model,
            EndGameShopBlockDescription description,
            PlayerShopCategoryBlockContainer container,
            float rootWidth,
            int counter,
            ScrollRect scrollRect,
            float appearDialogAnimationDelay)
        {
            _slots = new List<EndGameShopItemController>();
            _manager = manager;
            _model = model;
            _description = description;
            _container = container;
            _scrollRect = scrollRect;
            _animationDelay = _container.AnimationBlockDelay * counter + appearDialogAnimationDelay;
            ((RectTransform)_container.transform).anchoredPosition = new Vector2(rootWidth, 0f);
            _container.AlphaAnimation.Delay = _animationDelay;
            _container.LineAnimation.Delay = _animationDelay;
            _container.LineAnimation.From = new Vector3(_container.LineAnimationOffset + rootWidth, 0f, 0f);
            _container.LineAnimation.To = new Vector3(rootWidth, 0f, 0f);
        }

        // PORTED_RVA: 0x4e20c84
        public void SetNewTracker(EndGameShopNewItemsTracker newTracker)
        {
            _newTracker = newTracker;
        }

        // PORTED_RVA: 0x4e20c8c
        public IEnumerable<EndGameShopItemController> EnumerateItems()
        {
            for (int i = 0; i < _slots.Count; i++)
            {
                yield return _slots[i];
            }
        }

        // PORTED_RVA: 0x4e20d40
        protected override void OnActivate()
        {
            int index = 0;
            foreach (string slotId in _description.Slots.Keys)
            {
                if (index >= _container.ItemContainers.Count)
                {
                    break;
                }

                EndGameShopItemController controller = new EndGameShopItemController(
                    _manager,
                    _model.GetSlot(slotId),
                    _container.ItemContainers[index],
                    _animationDelay);
                controller.SetNewTracker(_newTracker);
                controller.Activate();
                _slots.Add(controller);
                index++;
            }
        }

        // PORTED_RVA: 0x4e21054
        protected override void OnShow()
        {
            _scrollRect.horizontalNormalizedPosition = 0f;
            _container.Root.SetSafeActive(true);
            foreach (EndGameShopItemController slot in _slots)
            {
                slot.Show();
            }
            _container.AlphaAnimation.StopAndReset();
            _container.AlphaAnimation.Play();
            _container.LineAnimation.StopAndReset();
            _container.LineAnimation.Play();
        }

        // PORTED_RVA: 0x4e21238
        protected override void OnHide()
        {
            _container.Root.SetSafeActive(false);
            _container.AlphaAnimation.Stop();
            _container.LineAnimation.Stop();
            foreach (EndGameShopItemController slot in _slots)
            {
                slot.Hide();
            }
        }

        // PORTED_RVA: 0x4e213b0
        protected override void OnDeactivate()
        {
            foreach (EndGameShopItemController slot in _slots)
            {
                slot.Deactivate();
            }
        }
    }
}
