// PORTED_CLASS: Assets.Core.Game.Dialogs.EndGameShopBlockController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Game.Shop.Payment;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.Shop.Views;
using Assets.Core.Manager;
using Assets.Core.Models.Users;
using UIToolkit.Library.Tweens;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class EndGameShopBlockController : IVirtualListItem, IDisposable
    {
        private readonly EndGameShopDialogModel _model;
        private readonly EndGameShopSlotPayments _payments;
        private readonly LocalizedLabel _title;
        private readonly List<EndGameShopSlotController> _slots = new List<EndGameShopSlotController>();
        private readonly List<TweenGroup> _appearGroups = new List<TweenGroup>();
        private int _boundCount;

        // PORTED_RVA: 0x4d5d1d4
        public VisualElement Element { get; }

        // PORTED_RVA: 0x4d5d1dc
        public bool IsAppearing => _appearGroups.FindIndex(group => group.IsPlaying) != -1;

        // PORTED_RVA: 0x4d5cd20
        public EndGameShopBlockController(GameManager manager, EndGameShopDialogModel model, VisualElement view, VisualElement viewport, UiToolkitPreviewRigPool rigPool, EndGameShopSlotPayments payments)
        {
            _model = model;
            _payments = payments;
            Element = view;
            view.usageHints |= UsageHints.DynamicTransform;

            foreach (EndGameShopSlotContainer slotView in view.Query<EndGameShopSlotContainer>().ToList())
            {
                UiToolkitViewUtils.SetDisplayed(slotView, false);
                _slots.Add(new EndGameShopSlotController(manager, model, slotView, viewport, rigPool));
            }

            _title = view.Q<LocalizedLabel>(EndGameShopViewNames.CategoryTitleClass);
            if (_title == null)
            {
                _title = new LocalizedLabel();
                _title.IsUppercase = true;
                _title.pickingMode = PickingMode.Ignore;
                _title.AddToClassList(EndGameShopViewNames.CategoryTitleClass);
                view.Add(_title);
            }
        }

        // PORTED_RVA: 0x4d5d2e0
        public void Bind(EndGameShopBlockDescription block, EndGameShopCategoryDescription titleCategory, float marginLeft)
        {
            Element.style.marginLeft = marginLeft;
            UiToolkitViewUtils.SetDisplayed(_title, titleCategory != null);
            if (titleCategory != null)
            {
                _title.Term = titleCategory.Caption;
            }

            foreach (string slotId in block.Slots.Keys)
            {
                if (_boundCount >= _slots.Count)
                {
                    break;
                }

                EndGameShopItem slot = _model.Shop.GetSlot(slotId);
                (IPayment payment, SingleRewardInfo rewardInfo) = _payments.Get(slot);
                _slots[_boundCount].Bind(slot, payment, rewardInfo);
                _boundCount++;
            }
        }

        // PORTED_RVA: 0x4d5d604
        public void Unbind()
        {
            StopAppear();
            for (int i = 0; i < _boundCount; i++)
            {
                _slots[i].Unbind();
            }

            _boundCount = 0;
        }

        // PORTED_RVA: 0x4d5d81c
        public void PlayAppear(float delayMs)
        {
            StopAppear();
            AddAppearGroup(Element);
            for (int i = 0; i < _boundCount; i++)
            {
                AddAppearGroup(_slots[i].AppearingPreview);
            }

            foreach (TweenGroup group in _appearGroups)
            {
                foreach (VisualElementTween tween in group.Tweens)
                {
                    tween.Delay = delayMs / 1000f;
                }

                group.Play(false);
            }
        }

        // PORTED_RVA: 0x4d5db18
        private void AddAppearGroup(VisualElement element)
        {
            if (element is TweenAnimationElement tweenElement &&
                tweenElement.TryGetGroup(EndGameShopViewNames.AppearGroupId, out TweenGroup group))
            {
                _appearGroups.Add(group);
            }
        }

        // PORTED_RVA: 0x4d5d694
        private void StopAppear()
        {
            foreach (TweenGroup group in _appearGroups)
            {
                group.Stop();
                group.SetCurrentTime(group.Duration);
            }

            _appearGroups.Clear();
        }

        // PORTED_RVA: 0x4d5dc20
        public void Dispose()
        {
            Unbind();
        }
    }
}
