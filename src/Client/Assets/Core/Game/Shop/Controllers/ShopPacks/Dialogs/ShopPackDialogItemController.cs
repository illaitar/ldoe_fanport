// PORTED_CLASS: Assets.Core.Game.Shop.Controllers.ShopPacks.Dialogs.ShopPackDialogItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Shop.Containers.Packs.Dialogs;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.Shop.RewardResultInfo;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Extensions;
using Models.Model.InventoryItem;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Shop.Controllers.ShopPacks.Dialogs
{
    public class ShopPackDialogItemController : ControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        public ShopPackDialogItemContainer Container;
        protected SingleRewardInfo _singleRewardInfo;
        protected GameManager _manager;
        protected TooltipModelView _tooltipModelView;
        private bool _isInited;
        private Vector2? _originPosition;
        private bool _hideTooltip;

        // PORTED_RVA: 0x49ce950
        public virtual void Init(GameManager manager, SingleRewardInfo singleRewardInfo, string itemName = default, bool hideTooltip = false)
        {
            _manager = manager;
            _tooltipModelView = manager.ModelView.TooltipModelView;
            _singleRewardInfo = singleRewardInfo;
            _hideTooltip = hideTooltip;
            _isInited = true;

            Container.Icon.gameObject.SetActive(true);
            Sprite sprite = _manager.LoadManager.GetSprite(singleRewardInfo.SpriteId);
            Container.Icon.gameObject.SetActive(true);
            Container.Icon.sprite = sprite;
            if (Container.IsIconSetNativeSize)
            {
                Container.Icon.SetNativeSize();
            }

            if (Container.CountTransform != null && !_originPosition.HasValue)
            {
                _originPosition = Container.CountTransform.anchoredPosition;
            }

            DrawCount();
            if (Container.OverheadLabel != null)
            {
                Container.OverheadLabel.gameObject.SetActive(false);
            }

            if (Container.Name != null)
            {
                Container.Name.Term = itemName;
            }

            if (!string.IsNullOrEmpty(singleRewardInfo.CatRank))
            {
                Container.SetCatRank(singleRewardInfo.CatRank);
            }
            else
            {
                Container.SetRank(singleRewardInfo.Rank);
                Container.DisableCatRank();
            }

            singleRewardInfo.GetElementalAttackViewDescription(_manager.References).Draw(Container, _manager.LoadManager.GetSprite);
        }

        // PORTED_RVA: 0x49cf148
        public void Init(GameManager manager, SingleRewardResultInfo singleRewardResultInfo)
        {
            SingleRewardInfo singleRewardInfo = new SingleRewardInfo(
                singleRewardResultInfo.Id,
                singleRewardResultInfo.SpriteId,
                singleRewardResultInfo.Amount,
                singleRewardResultInfo.Name,
                singleRewardResultInfo.Description,
                singleRewardResultInfo.Material,
                true);
            Init(manager, singleRewardInfo, null, false);
        }

        // PORTED_RVA: 0x49ced4c
        private void DrawCount()
        {
            if (Container.Count == null)
            {
                return;
            }

            if (!string.IsNullOrEmpty(_singleRewardInfo.WeaponSlotsDots) && !_singleRewardInfo.HideWeaponDots)
            {
                if (Container.CountTransform != null)
                {
                    Vector2? offsetPos = _originPosition.HasValue
                        ? (Vector2?)(_originPosition.Value + Container.WeaponModsOffset)
                        : null;
                    Container.CountTransform.anchoredPosition = offsetPos.Value;
                }

                Container.Count.text = _singleRewardInfo.WeaponSlotsDots;
                Container.Count.gameObject.SetSafeActive(true);
                if (Container.CountGradient != null)
                {
                    Container.CountGradient.gameObject.SetActive(true);
                }

                return;
            }

            if (_singleRewardInfo.ShowAmount && _singleRewardInfo.Amount > 1.0)
            {
                if (Container.CountTransform != null)
                {
                    Container.CountTransform.anchoredPosition = _originPosition.Value;
                }

                Container.Count.text = _singleRewardInfo.GetFormattedAmount();
                Container.Count.gameObject.SetSafeActive(true);
                if (Container.CountGradient != null)
                {
                    Container.CountGradient.gameObject.SetActive(true);
                }
            }
            else
            {
                Container.Count.gameObject.SetSafeActive(false);
                if (Container.CountGradient != null)
                {
                    Container.CountGradient.gameObject.SetActive(false);
                }
            }
        }

        // PORTED_RVA: 0x49cf224
        public void TurnOff()
        {
            if (_isInited)
            {
                OnTurnOff();
            }
        }

        // PORTED_RVA: 0x49cf23c
        protected virtual void OnTurnOff()
        {
            _isInited = false;
            Container.Icon.gameObject.SetActive(false);
            Container.Count.gameObject.SetActive(false);
            if (Container.CountGradient != null)
            {
                Container.CountGradient.gameObject.SetActive(false);
            }

            StopAnimation();
            if (Container.FrameControl != null)
            {
                Container.FrameControl.State = 0;
            }

            HideTooltip();
        }

        // PORTED_RVA: 0x49cf448
        public void OnPointerDown(PointerEventData eventData)
        {
            if (!_isInited || _hideTooltip)
            {
                return;
            }

            OnPointerDown();
        }

        // PORTED_RVA: 0x49c86d8
        protected virtual void OnPointerDown()
        {
            Vector3 position = Container.RootTransform.position;
            Vector3 offset = Vector3.up * (Container.RootTransform.rect.height * 0.5f);
            if (_singleRewardInfo.IsSync)
            {
                IInventoryItemDescription itemDescription = _manager.SyncGameManager.UserEntityContext.References
                    .Get<IInventoryItemDescription>("inventory_items")[_singleRewardInfo.Id];
                _tooltipModelView.ShowItemTooltip(itemDescription, position, offset);
            }
            else
            {
                _manager.ModelView.TooltipModelView.ShowStackOrPlainTooltip(_singleRewardInfo, position, offset);
            }
        }

        // PORTED_RVA: 0x49c8b40
        public virtual void OnPointerUp(PointerEventData eventData)
        {
            if (_isInited)
            {
                HideTooltip();
            }
        }

        // PORTED_RVA: 0x49cf41c
        private void HideTooltip()
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x49cbf1c
        public void Animate()
        {
            if (_isInited)
            {
                Container.Animation.Play();
            }
        }

        // PORTED_RVA: 0x49cf468
        public void Animate(string animationName)
        {
            if (_isInited)
            {
                Container.Animation.Play(animationName);
            }
        }

        // PORTED_RVA: 0x49cf388
        public void StopAnimation()
        {
            if (Container.Animation != null)
            {
                Container.Animation.Stop();
            }
        }

        // PORTED_RVA: 0x49cf49c
        public void SetOverflow(int overhead)
        {
            _hideTooltip = true;
            Container.Icon.gameObject.SetActive(false);
            Container.Count.gameObject.SetActive(false);
            if (Container.CountGradient != null)
            {
                Container.CountGradient.gameObject.SetActive(false);
            }

            if (Container.OverheadLabel != null)
            {
                Container.OverheadLabel.text = string.Format("+{0}", overhead);
                Container.OverheadLabel.gameObject.SetActive(true);
            }
        }

        // PORTED_RVA: 0x49c8b68
        public override void Dispose()
        {
            if (Container.CountTransform != null && _originPosition.HasValue)
            {
                Container.CountTransform.anchoredPosition = _originPosition.Value;
                _originPosition = null;
            }

            TurnOff();
        }

        // PORTED_RVA: 0x49cf654
        public ShopPackDialogItemController()
        {
        }
    }
}
