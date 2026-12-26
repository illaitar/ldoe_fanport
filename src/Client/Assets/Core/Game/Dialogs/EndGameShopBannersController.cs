// PORTED_CLASS: Assets.Core.Game.Dialogs.EndGameShopBannersController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Shop.Views;
using Assets.Core.Manager;
using Common.ReactCore;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.UIElements.Experimental;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class EndGameShopBannersController : IController
    {
        private const string ClickSoundId = "sounds_interface_main_click";

        private readonly GameManager _manager;
        private readonly EndGameShopDialogModel _model;
        private readonly NewEndGameShopDialogContainer _view;
        private readonly List<EndGameShopCategoryDescription> _categories = new List<EndGameShopCategoryDescription>();
        private readonly List<EndGameShopBannerContainer> _slides = new List<EndGameShopBannerContainer>();
        private readonly List<VisualElement> _dots = new List<VisualElement>();

        private ValueAnimation<float> _slideAnimation;
        private int _shownIndex = -1;
        private int _incomingIndex = -1;
        private Vector2 _pointerDownPosition;
        private int _pointerId = -1;
        private int _loadGeneration;

        // PORTED_RVA: 0x4d5a648
        public EndGameShopBannersController(GameManager manager, EndGameShopDialogModel model, NewEndGameShopDialogContainer view)
        {
            _manager = manager;
            _model = model;
            _view = view;
        }

        // PORTED_RVA: 0x4d5a7cc
        public void Activate()
        {
            if (_view.Banner == null || _view.BannerTrack == null || _view.BannerTemplate == null)
            {
                return;
            }

            _categories.AddRange(_model.ShopDescription.Categories.Values);
            for (int i = 0; i < _categories.Count; i++)
            {
                CreateSlide(_categories[i], i);
            }

            _loadGeneration++;
            LoadBanners(_loadGeneration);

            _model.CategorySelection.Selected += OnCategorySelected;
            _view.Banner.RegisterCallback<PointerDownEvent>(OnPointerDown);
            _view.Banner.RegisterCallback<PointerUpEvent>(OnPointerUp);
        }

        // PORTED_RVA: 0x4d5ad84
        public void Deactivate()
        {
            if (_view.Banner == null || _view.BannerTrack == null || _view.BannerTemplate == null)
            {
                return;
            }

            _model.CategorySelection.Selected -= OnCategorySelected;
            _view.Banner.UnregisterCallback<PointerDownEvent>(OnPointerDown);
            _view.Banner.UnregisterCallback<PointerUpEvent>(OnPointerUp);

            if (_pointerId >= 0)
            {
                _view.Banner.ReleasePointer(_pointerId);
            }

            _pointerId = -1;
            _loadGeneration++;
            StopSlideAnimation();
            _shownIndex = -1;

            foreach (VisualElement element in _slides.Concat(_dots))
            {
                element.RemoveFromHierarchy();
            }

            foreach (EndGameShopBannerContainer slide in _slides)
            {
                slide.style.backgroundImage = new StyleBackground(StyleKeyword.Null);
                _view.BannerStock.Push(slide);
            }

            foreach (string image in _categories.Select(category => category.BannerImage).Where(image => !string.IsNullOrEmpty(image)).Distinct())
            {
                _manager.LoadManager.UnLoadBigImage(image);
            }

            _slides.Clear();
            _dots.Clear();
            _categories.Clear();
        }

        // PORTED_RVA: 0x4d5aac8
        private void CreateSlide(EndGameShopCategoryDescription category, int index)
        {
            EndGameShopBannerContainer slide = GetSlideView();
            UiToolkitViewUtils.SetDisplayed(slide, false);
            if (slide.Text != null)
            {
                slide.Text.Term = category.BannerText;
            }

            _slides.Add(slide);

            if (_view.BannerDots == null)
            {
                return;
            }

            VisualElement dot = new VisualElement();
            dot.pickingMode = PickingMode.Ignore;
            dot.AddToClassList("egs-dialog__banner-dot");
            _view.BannerDots.Add(dot);
            _dots.Add(dot);
        }

        // PORTED_RVA: 0x4d5accc
        private async void LoadBanners(int generation)
        {
            for (int i = 0; i < _categories.Count; i++)
            {
                EndGameShopCategoryDescription category = _categories[i];
                string bannerImage = category.BannerImage;
                Sprite sprite = await _manager.LoadManager.GetSpriteAsync(bannerImage);
                if (generation != _loadGeneration)
                {
                    if (!_categories.Exists(c => c.BannerImage == bannerImage))
                    {
                        _manager.LoadManager.UnLoadBigImage(bannerImage);
                    }

                    return;
                }

                if (sprite != null)
                {
                    _slides[i].style.backgroundImage = Background.FromSprite(sprite);
                }
            }
        }

        // PORTED_RVA: 0x4d5b9e0
        private EndGameShopBannerContainer GetSlideView()
        {
            if (_view.BannerStock.Count < 1)
            {
                EndGameShopBannerContainer slide = UiToolkitViewUtils.Clone<EndGameShopBannerContainer>(_view.BannerTemplate, _view.BannerTrack);
                slide.usageHints |= UsageHints.DynamicTransform;
                return slide;
            }

            EndGameShopBannerContainer pooled = _view.BannerStock.Pop();
            _view.BannerTrack.Add(pooled);
            return pooled;
        }

        // PORTED_RVA: 0x4d5bad8
        private void OnCategorySelected(Selection<EndGameShopCategoryDescription> self, EndGameShopCategoryDescription oldItem, EndGameShopCategoryDescription newItem)
        {
            int index = _categories.IndexOf(newItem);
            if (index < 0)
            {
                return;
            }

            for (int i = 0; i < _dots.Count; i++)
            {
                _dots[i].EnableInClassList("egs-dialog__banner-dot--selected", i == index);
            }

            StopSlideAnimation();
            int prevIndex = _shownIndex;
            if (prevIndex < 0 || index == prevIndex)
            {
                ShowOnly(index);
                return;
            }

            _incomingIndex = index;
            float direction = index > prevIndex ? 1f : -1f;
            EndGameShopBannerContainer fromSlide = _slides[prevIndex];
            EndGameShopBannerContainer toSlide = _slides[index];
            UiToolkitViewUtils.SetDisplayed(toSlide, true);

            _slideAnimation = _view.BannerTrack.experimental.animation
                .Start(0f, 1f, 500, (_, progress) =>
                {
                    fromSlide.style.translate = new Translate(Length.Percent(direction * -100f * progress), 0f);
                    toSlide.style.translate = new Translate(Length.Percent((1f - progress) * direction * 100f), 0f);
                })
                .Ease(Easing.Linear);
            _slideAnimation.onAnimationCompleted = FinishSlide;
        }

        // PORTED_RVA: 0x4d5c0d4
        private void FinishSlide()
        {
            _slideAnimation = null;
            ShowOnly(_incomingIndex);
        }

        // PORTED_RVA: 0x4d5bf0c
        private void ShowOnly(int index)
        {
            _shownIndex = index;
            _incomingIndex = -1;
            for (int i = 0; i < _slides.Count; i++)
            {
                _slides[i].style.translate = new Translate(0f, 0f);
                UiToolkitViewUtils.SetDisplayed(_slides[i], i == index);
            }
        }

        // PORTED_RVA: 0x4d5b964
        private void StopSlideAnimation()
        {
            ValueAnimation<float> animation = _slideAnimation;
            _slideAnimation = null;
            animation?.Stop();

            if (_incomingIndex >= 0)
            {
                ShowOnly(_incomingIndex);
            }
        }

        // PORTED_RVA: 0x4d5c0f8
        private void OnPointerDown(PointerDownEvent evt)
        {
            _pointerId = evt.pointerId;
            _pointerDownPosition = evt.position;
            _view.Banner.CapturePointer(evt.pointerId);
        }

        // PORTED_RVA: 0x4d5c170
        private void OnPointerUp(PointerUpEvent evt)
        {
            if (evt.pointerId != _pointerId)
            {
                return;
            }

            _view.Banner.ReleasePointer(evt.pointerId);
            _pointerId = -1;
            int index = _categories.IndexOf(_model.CategorySelection.Item);
            if (index < 0)
            {
                return;
            }

            if (Math.Abs(evt.position.x - _pointerDownPosition.x) >= 40f)
            {
                return;
            }

            if (_manager.SoundManager != null && _manager.SoundManager.IsInited)
            {
                _manager.SoundManager.PlaySound(ClickSoundId);
            }

            _model.CategorySelection.Item = _categories[index];
        }
    }
}
