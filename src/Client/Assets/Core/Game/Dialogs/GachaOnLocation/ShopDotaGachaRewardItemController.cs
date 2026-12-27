// PORTED_CLASS: Assets.Core.Game.Dialogs.GachaOnLocation.ShopDotaGachaRewardItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Gui.Tooltip.TooltipProviders;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Extensions;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.GachaOnLocation
{
    public class ShopDotaGachaRewardItemController : ControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        [SerializeField]
        private ShopDotaGachaRewardItemContainer _container;

        private ITooltipProvider _tooltip;
        private bool _isInited;
        private Coroutine _animationCoroutine;
        private WaitForSeconds _animationLength;
        private GameManager _manager;

        // PORTED_RVA: 0x4dab34c
        // PORTED_RVA: 0x4dab354
        public SingleRewardInfo Info { get; private set; }

        // PORTED_RVA: 0x4dab35c
        public void Init(GameManager manager, SingleRewardInfo singleRewardInfo, ITooltipProvider tooltip, int animationState)
        {
            _manager = manager;
            Info = singleRewardInfo;
            _tooltip = tooltip;
            _isInited = true;
            _container.Icon.SetAlpha(1f);
            _container.SetElementalModifierIconAlpha(0.7f);
            _container.StateAnimation.State = animationState;
            _container.Icon.enabled = true;
            _container.Icon.sprite = manager.LoadManager.GetSprite(singleRewardInfo.SpriteId);
            _container.Icon.SetNativeSize();
            SetRarityState(0);
            if (_container.Perk != null)
            {
                _container.Perk.enabled = singleRewardInfo.HasPerk;
                _container.Perk.alpha = 1f;
            }

            ShowCounter();
            SetElementalModifier(singleRewardInfo);
        }

        // PORTED_RVA: 0x4dab8d8
        public void MarkAsGotten()
        {
            _container.Icon.SetAlpha(0.2f);
            _container.SetElementalModifierIconAlpha(0.2f);
            _container.Count.alpha = 0.2f;
            _container.Perk.alpha = 0.2f;
            if (_container.CatRank != null)
            {
                _container.CatRank.alpha = 0.2f;
            }
        }

        // PORTED_RVA: 0x4dab9e4
        public void MarkAdditionalRewardAsGotten()
        {
            _container.StateAnimation.State = 10;
        }

        // PORTED_RVA: 0x4dab540
        public void SetRarityState(int state)
        {
            if (_container.RarityStateGroupController != null)
            {
                _container.RarityStateGroupController.State = state;
            }
        }

        // PORTED_RVA: 0x4daba10
        public void SetRank(SingleRewardInfo info)
        {
            if (_container.RankStateGroupController != null)
            {
                _container.RankStateGroupController.State = info.Rank;
            }

            if (_container.CatRank == null)
            {
                return;
            }

            bool hasCatRank = !string.IsNullOrEmpty(info.CatRank);
            _container.CatRank.gameObject.SetSafeActive(hasCatRank);
            if (hasCatRank)
            {
                _container.CatRank.text = info.CatRank;
                _container.CatRank.alpha = 1f;
            }
        }

        // PORTED_RVA: 0x4dabb68
        public void SetRewardProbabilityText(string text, int colorState)
        {
            _container.SetRewardProbabilityText(text, colorState);
        }

        // PORTED_RVA: 0x4dabb7c
        public void SetCornerState(int state)
        {
            if (_container.CornerStateGroupController != null)
            {
                _container.CornerStateGroupController.State = state;
            }
        }

        // PORTED_RVA: 0x4dabc1c
        public void DisableFrameGameObject()
        {
            _container.FrameGo.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4dabc44
        public void Animate(int state, float length, bool isAchieved)
        {
            StopAnimationCoroutine();
            _tooltip.HideTooltip();
            _animationLength = new WaitForSeconds(length);
            _animationCoroutine = StartCoroutine(StartAnimation(state, isAchieved));
        }

        // PORTED_RVA: 0x4dabe44
        public void PlayEndFrameAnimation(int state)
        {
            _container.StateAnimation.PlayEndFrameState(state);
        }

        // PORTED_RVA: 0x4dabe68
        public void OnPointerDown(PointerEventData eventData)
        {
            if (!_isInited)
            {
                return;
            }

            _tooltip.ShowTooltip(
                Info,
                _container.RootTransform.position,
                Vector3.up * _container.RootTransform.rect.height * 0.5f);
        }

        // PORTED_RVA: 0x4dac010
        public void OnPointerUp(PointerEventData eventData)
        {
            if (_isInited)
            {
                _tooltip.HideTooltip();
            }
        }

        // PORTED_RVA: 0x4dabd78
        private void StopAnimationCoroutine()
        {
            if (_animationCoroutine != null)
            {
                StopCoroutine(_animationCoroutine);
                _animationCoroutine = null;
            }
        }

        // PORTED_RVA: 0x4dabdbc
        private IEnumerator StartAnimation(int state, bool isAchieved)
        {
            _container.FrameGo.SetActive(true);
            _container.StateAnimation.State = state;
            yield return _animationLength;

            if (isAchieved)
            {
                Info.MakeViewAction();
            }
            else
            {
                _container.Count.gameObject.SetActive(false);
                _container.SetElementalModifierActive(false);
                _container.Perk.enabled = false;
                if (_container.RankStateGroupController != null)
                {
                    _container.RankStateGroupController.State = 0;
                }

                if (_container.CatRank != null)
                {
                    _container.CatRank.gameObject.SetSafeActive(false);
                }

                _isInited = false;
            }

            _animationCoroutine = null;
        }

        // PORTED_RVA: 0x4dab5e0
        private void ShowCounter()
        {
            _container.Count.alpha = 1f;
            if (Info.ShowAmount && _container.Count != null)
            {
                _container.Count.gameObject.SetSafeActive(Info.Amount > 1.0);
                _container.Count.text = Info.Amount.ToString();
                return;
            }

            if (_container.Count == null)
            {
                return;
            }

            bool hasStats = !string.IsNullOrEmpty(Info.Stats);
            if (hasStats)
            {
                _container.Count.text = Info.Stats;
            }

            _container.Count.gameObject.SetSafeActive(hasStats);
        }

        // PORTED_RVA: 0x4dab7a8
        private void SetElementalModifier(SingleRewardInfo singleRewardInfo)
        {
            singleRewardInfo.GetElementalAttackViewDescription(_manager.References).Draw(_container, _manager.LoadManager.GetSprite);
        }

        // PORTED_RVA: 0x4dac0f0
        public override void Dispose()
        {
            if (!_isInited)
            {
                return;
            }

            _isInited = false;
            _tooltip?.HideTooltip();
            StopAnimationCoroutine();
        }

        // PORTED_RVA: 0x4dac1b0
        public ShopDotaGachaRewardItemController()
        {
        }
    }
}
