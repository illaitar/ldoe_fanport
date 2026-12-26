// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts.ZombieContractItemBase`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts.ZombieCatchingContracts.Descriptions;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;
using Assets.Core.Models.ZombieContracts;
using Assets.Core.Models.ZombieContracts.Descriptions;
using Extensions;
using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;
using Utils;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts
{
    public abstract class ZombieContractItemBase<T> where T : IZombieContractModel
    {
        private IResource _countResource;
        protected ZombieContractViewDescription _view;
        protected readonly GameManager _manager;
        protected readonly Selection<T> _selection;
        protected readonly ZombieContractItemContainer _container;
        protected readonly ZombieCatchingContractsDialogViewDescription _description;

        // PORTED_RVA: 0x81117f0
        public T Model { get; }

        // PORTED_RVA: 0x81117f8
        protected ZombieContractItemBase(
            GameManager manager,
            ZombieCatchingContractsDialogViewDescription description,
            ZombieContractItemContainer container,
            Selection<T> selection,
            T model)
        {
            Model = model;
            _manager = manager;
            _selection = selection;
            _container = container;
            _description = description;
        }

        // PORTED_RVA: 0x8111888
        public virtual void Init(string countResourceId, bool animate)
        {
            _container.Root.SetSafeActive(true);
            _view = GetViewDescription();
            _countResource = _manager.Player.Resources[countResourceId];
            for (int i = 0; i < _container.Difficulty.Length; i++)
            {
                _container.Difficulty[i].SetAlpha(i <= Model.GetDescription().Difficulty ? 1f : 0.4f);
            }

            _container.Name.text = LocalizationManager.GetTermTranslation(_view.Name, true);
            _container.Reward.text = _view.Points;
            _container.BpReward.text = _view.BattlePassPoints;
            _container.AvatarIcon.sprite = _manager.LoadManager.GetSprite(_view.Avatar);
            int effectIndex = 0;
            for (; effectIndex < _view.Effects.Count; effectIndex++)
            {
                ZombieContractEffectViewDescription effect = _view.Effects[effectIndex];
                _container.Effects[effectIndex].Init(_manager, effect.Icon, effect.Caption, effect.Description);
            }

            for (; effectIndex < _container.Effects.Length; effectIndex++)
            {
                _container.Effects[effectIndex].Dispose();
            }

            _container.BattlePathPointsClickController.AddOnTapAction(OnBattlePathPointsRewardClick);
            _container.ReputationPointsClickController.AddOnTapAction(OnBattleReputationPointsRewardClick);
            _selection.Selected += OnSelected;
            _container.SelectButton.onClick.AddListener(OnSelectButtonClick);
            UpdateContract(Model);
            if (animate)
            {
                _container.Animation.Play();
            }
        }

        protected abstract ZombieContractViewDescription GetViewDescription();

        protected abstract bool CheckCompleted();

        // PORTED_RVA: 0x8111e38
        public virtual void UpdateContract(T contractModel)
        {
            _container.BgState.State = CheckCompleted() ? 1 : 0;
            _container.DefaultGo.SetSafeActive(!CheckCompleted());
            _container.CompletedGo.SetSafeActive(CheckCompleted());
            UpdateCount();
            UpdateTime();
        }

        // PORTED_RVA: 0x8111efc
        private void UpdateCount()
        {
            int count = !Model.Completed && !CheckCompleted()
                ? (Model.Selected ? (int)_countResource.GetAmount() : 0)
                : _view.AmountMax;
            _container.Count.text = string.Format("{0}/{1}", count, _view.AmountMax);
            _container.CountState.State = Model.Selected || CheckCompleted() ? 1 : 0;
        }

        // PORTED_RVA: 0x8112204
        private bool CheckSelect()
        {
            return !Model.Selected && !CheckCompleted();
        }

        // PORTED_RVA: 0x81122d0
        protected void UpdateTime()
        {
            DetachTimer();
            if (Model.Selected && !Model.Completed)
            {
                AttachTimer();
                return;
            }

            _container.Time.text = Model.Completed
                ? "-"
                : TextHelper.ParsTimeWithoutSeconds(Model.GetDescription().Time);
        }

        // PORTED_RVA: 0x8112570
        private void OnSelected(Selection<T> self, T oldItem, T newItem)
        {
            _container.SelectionGo.SetActive(Equals(Model, newItem));
        }

        // PORTED_RVA: 0x8112598
        private void OnSecondsRateTick()
        {
            if (Model.Selected && !Model.Completed)
            {
                _container.Time.text = TextHelper.ParsTimeWithoutSeconds(Model.EndTs - _manager.TsNow.Now);
            }
        }

        // PORTED_RVA: 0x8112808
        private void OnSelectButtonClick()
        {
            _manager.SoundManager.PlaySound("sounds/interface/turn_tab_click");
            if (!Equals(_selection.Item, Model) && CheckSelect())
            {
                _selection.Item = Model;
            }
        }

        // PORTED_RVA: 0x81128b4
        private void OnBattlePathPointsRewardClick(PointerEventData eventData, bool state)
        {
            if (_manager == null)
            {
                return;
            }

            if (state)
            {
                _manager.ModelView.TooltipModelView.ShowTooltip(
                    _description.BattlePathPointsCaption,
                    _description.BattlePathPointsDescription,
                    _container.BattlePathPointsClickController.CachedTransform.position,
                    Vector3.up * 25f);
            }
            else
            {
                _manager.ModelView.TooltipModelView.HideTooltip();
            }
        }

        // PORTED_RVA: 0x8112a4c
        private void OnBattleReputationPointsRewardClick(PointerEventData eventData, bool state)
        {
            if (_manager == null)
            {
                return;
            }

            if (state)
            {
                _manager.ModelView.TooltipModelView.ShowTooltip(
                    _description.ReputationPointsCaption,
                    _description.ReputationPointsDescription,
                    _container.ReputationPointsClickController.CachedTransform.position,
                    Vector3.up * 25f);
            }
            else
            {
                _manager.ModelView.TooltipModelView.HideTooltip();
            }
        }

        // PORTED_RVA: 0x8112be4
        private void AttachTimer()
        {
            _manager.ModelView.SecondsRate.OnTick += OnSecondsRateTick;
            OnSecondsRateTick();
        }

        // PORTED_RVA: 0x8112c7c
        private void DetachTimer()
        {
            if (_manager != null)
            {
                _manager.ModelView.SecondsRate.OnTick -= OnSecondsRateTick;
            }
        }

        // PORTED_RVA: 0x8112d60
        public virtual void Dispose()
        {
            DetachTimer();
            if (_selection != null)
            {
                _selection.Selected -= OnSelected;
            }

            _container.SelectButton.onClick.RemoveListener(OnSelectButtonClick);
            _container.LineAnimation.Stop();
            _container.AlphaAnimation.Stop();
            foreach (ZombieContractsEffect effect in _container.Effects)
            {
                effect.Dispose();
            }

            _container.BattlePathPointsClickController.RemoveOnTapAction(OnBattlePathPointsRewardClick);
            _container.BattlePathPointsClickController.Dispose();
            _container.ReputationPointsClickController.RemoveOnTapAction(OnBattleReputationPointsRewardClick);
            _container.ReputationPointsClickController.Dispose();
        }
    }
}
