// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.RewardCell
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Game.Shop.Controllers.RewardWithChoice;
using Assets.Core.Game.SyncRewardInfo;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Client.Manager.ModelViews;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Shop.RewardInfo
{
    [RequireComponent(typeof(RewardCellContainer))]
    public class RewardCell : ControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        [SerializeField]
        protected RewardCellContainer _container;
        protected GameManager _manager;
        protected SingleRewardInfo _info;
        private bool _isTooltipEnabled = true;
        private bool _isDrawing;
        private float _tooltipZOffset;

        // PORTED_RVA: 0x48f2474
        // PORTED_RVA: 0x48f2524
        public event Action<RewardCell> OnClick;

        // PORTED_RVA: 0x48f25d4
        protected virtual bool ShowCountGradient => false;

        // PORTED_RVA: 0x48f25dc
        public void Init(GameManager manager, SingleRewardInfo info)
        {
            if (!InitedController)
            {
                CallInited();
                _manager = manager;
                _info = info;
                OnInit();
            }
        }

        // PORTED_RVA: 0x48f263c
        public void SetRewardInfo(SingleRewardInfo info)
        {
            _info = info;
        }

        // PORTED_RVA: 0x48f2644
        public SingleRewardInfo GetInfo() => _info;

        // PORTED_RVA: 0x48f264c
        public void Draw()
        {
            if (!InitedController)
            {
                return;
            }

            _container.SetActive(true);
            _container.SetIcon(_manager.LoadManager.GetSprite(_info.SpriteId));
            _container.SetAmount(_info.Amount, ShowCountGradient);
            _container.SetRarity(_info.Rarity);
            _container.SetGlow(_info.IsGlow);
            _container.SetType(_info.RewardType);
            _container.SetPetRank(_info.Rank > 0, _info.Rank);
            _container.SetCatRank(_info.CatRank);
            _container.SetDropChance(_info.DropChance, _info.Rarity);
            _container.SetMercenaryState(_info.MercenaryRewardType == MercenaryRewardType.Mercenary);

            bool hasSlots = !string.IsNullOrEmpty(_info.WeaponSlotsDots);
            _container.SetActiveWeaponSlots(hasSlots);
            if (hasSlots)
            {
                _container.SetWeaponSlots(_info.WeaponSlotsDots);
            }

            _info.GetElementalAttackViewDescription(_manager.References).Draw(_container, _manager.LoadManager.GetSprite);
            SetStatus(_info.ClaimAvailable, _info.Claimed);
            OnDraw();
        }

        // PORTED_RVA: 0x48f3294
        public void SetStatus(bool claimAvailable, bool claimed)
        {
            RewardClaimStatus status;
            if (claimed)
            {
                status = RewardClaimStatus.Taken;
            }
            else
            {
                switch (_info.RewardLockType)
                {
                    case RewardLockType.Unlock:
                        status = claimAvailable ? RewardClaimStatus.AvailableForClaim : RewardClaimStatus.Available;
                        break;
                    case RewardLockType.Common:
                        status = RewardClaimStatus.LockedCommon;
                        break;
                    case RewardLockType.Premium:
                        status = RewardClaimStatus.LockedPremium;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            _container.SetClaimStatus(status);
        }

        // PORTED_RVA: 0x48f3434
        public void Hide()
        {
            _container.SetActive(false);
            OnHide();
        }

        // PORTED_RVA: 0x48f346c
        public void SetTooltipEnableState(bool isEnabled)
        {
            _isTooltipEnabled = isEnabled;
        }

        // PORTED_RVA: 0x48f3474
        public void SetTooltipZOffset(float offset)
        {
            _tooltipZOffset = offset;
        }

        // PORTED_RVA: 0x48f347c
        private void TryToShowTooltip()
        {
            if (_info != null && _isTooltipEnabled)
            {
                ShowTooltip(_info);
            }
        }

        // PORTED_RVA: 0x48f349c
        protected virtual void ShowTooltip(SingleRewardInfo info)
        {
            ShowBaseTooltip(info);
        }

        // PORTED_RVA: 0x48f34a0
        protected void ShowBaseTooltip(SingleRewardInfo info)
        {
            Vector3 position = _container.Icon.rectTransform.position;
            Vector3 offset = Vector3.up * _container.Icon.rectTransform.rect.height * 0.5f;
            offset.z = -_tooltipZOffset;
            _manager.ModelView.TooltipModelView.ShowRewardTooltip(info, position, offset);
        }

        // PORTED_RVA: 0x48f35e4
        private void HideTooltip()
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x48f3610
        public void OnPointerDown(PointerEventData eventData)
        {
            if (!InitedController)
            {
                return;
            }

            if (TryGetRewardWithChoice(out RewardWithChoiceReward reward))
            {
                OpenRewardWithChoiceDialog(reward);
                return;
            }

            TryToShowTooltip();
            OnClick?.Invoke(this);
        }

        // PORTED_RVA: 0x48f3760
        public void OnPointerUp(PointerEventData eventData)
        {
            if (InitedController)
            {
                HideTooltip();
            }
        }

        // PORTED_RVA: 0x48f3694
        protected bool TryGetRewardWithChoice(out RewardWithChoiceReward reward)
        {
            return RewardWithChoiceRewardInfo.TryGetRewardWithChoice(_info, out reward);
        }

        // PORTED_RVA: 0x48f36a0
        protected async void OpenRewardWithChoiceDialog(RewardWithChoiceReward reward)
        {
            if (_manager == null || reward == null)
            {
                return;
            }

            if (_manager.ModelView.DialogsModel.IsDialogOpen(RewardWithChoiceRewardInfo.RewardWithChoiceDialogId))
            {
                return;
            }

            if (!reward.TryGetTemplate(_manager.References, out _))
            {
                return;
            }

            Dictionary<string, object> param = new Dictionary<string, object>
            {
                { RewardWithChoiceRewardInfo.RewardWithChoiceRewardKey, reward }
            };

            (bool opened, IShowDialogIntention intention) = _manager.ModelView.DialogsModel.ShowOverlayDialog(
                new DialogParams(RewardWithChoiceRewardInfo.RewardWithChoiceDialogId, param));
            if (!opened || intention == null)
            {
                return;
            }

            (bool accepted, RewardWithChoiceDialogResult result) = await intention.GetResult<RewardWithChoiceDialogResult>();
            if (accepted && result.rewardInfo != null)
            {
                _info = result.rewardInfo;
                Draw();
            }
        }

        // PORTED_RVA: 0x48f3770
        protected virtual void OnInit()
        {
        }

        // PORTED_RVA: 0x48f3774
        protected virtual void OnDraw()
        {
        }

        // PORTED_RVA: 0x48f3778
        protected virtual void OnHide()
        {
        }

        // PORTED_RVA: 0x48f377c
        public override void Dispose()
        {
            Hide();
            if (InitedController)
            {
                HideTooltip();
                CallDisposed();
            }
        }

        // PORTED_RVA: 0x48f37b0
        public RewardCell()
        {
        }
    }
}
