// PORTED_CLASS: Assets.Core.Game.Features.InfoView.InfoItemListDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Features.InfoView
{
    public sealed class InfoItemListDialog : ModalDialogController
    {
        [SerializeField]
        private InfoItemListDialogContainer _container;

        private SimpleCancellationToken _animationCancellationToken = new SimpleCancellationToken();
        private string _analyticsCategory;
        private string _analyticsAction;
        private IDictionary<string, object> _innerParams;
        private InfoDialogDescription _infoDialogDescription;
        private string _inventoriesId;

        // PORTED_RVA: 0x48663c4
        protected override void OnShow()
        {
            int delay = GetParam<int>("close_button_interactable_delay", 0) - 1;
            _container.CloseButtonsInteractableState.State = delay < 1 ? 1 : 0;
            if (delay > 0)
            {
                UpdateTimerAmount(delay);
                _animationCancellationToken = new SimpleCancellationToken();
                SetCloseButtonsInteractableWithDelay(delay, _animationCancellationToken);
            }

            _inventoriesId = GetParam<string>("inventories_id", null);
            _infoDialogDescription = GetParam<InfoDialogDescription>("infoDialogDescription", null);
            _innerParams = _infoDialogDescription.Params;
            _container.HeaderCaption.SetText(LocalizationManager.GetTranslation(_infoDialogDescription.HeaderCaptionTerm));
            _container.UpdateSubtitle(string.IsNullOrEmpty(_infoDialogDescription.SubTitleCaptionTerm) ? string.Empty : _infoDialogDescription.SubTitleCaptionTerm);
            _container.UpdateBottomTip(string.IsNullOrEmpty(_infoDialogDescription.BottomCaptionTerm) ? string.Empty : _infoDialogDescription.BottomCaptionTerm);
            _analyticsCategory = _infoDialogDescription.AnalyticsCategory;
            _analyticsAction = _infoDialogDescription.AnalyticsAction;
            InitItems();
            _manager.AnalyticsManager.SendTutorialPageOpen(_analyticsCategory, _analyticsAction, 0, _infoDialogDescription.AnalyticsSublabel);
        }

        // PORTED_RVA: 0x4866b54
        private void InitItems()
        {
            _container.OsaAdapter.SetItems(_manager, GetFilteredItems(), _container.ViewList[0], _container.RowPrefab, _container.ItemsPerRow);
        }

        // PORTED_RVA: 0x4866be4
        private List<SingleRewardInfo> GetFilteredItems()
        {
            List<SingleRewardInfo> result = new List<SingleRewardInfo>();
            var inventoryStacks = _manager.Player.References.InventoryStacks;

            if (_infoDialogDescription.IsManualList)
            {
                List<string> tagList = _innerParams.ContainsKey("tag_list") ? _innerParams.GetStringList("tag_list") : null;
                List<string> blackList = _innerParams.ContainsKey("black_list") ? _innerParams.GetStringList("black_list") : null;

                if (tagList == null || tagList.Count < 1)
                {
                    List<string> whiteList = _innerParams.GetStringList("white_list");
                    if (whiteList != null)
                    {
                        foreach (string id in whiteList)
                        {
                            if (blackList != null && blackList.Contains(id))
                            {
                                continue;
                            }

                            if (inventoryStacks.TryGetValue(id, out InventoryStackDescription stackDesc))
                            {
                                result.Add(GetInfo(stackDesc.Id));
                            }
                        }
                    }
                }
                else
                {
                    foreach (InventoryStackDescription stackDesc in inventoryStacks.Values)
                    {
                        if (blackList != null && blackList.Contains(stackDesc.Id))
                        {
                            continue;
                        }

                        if (stackDesc.Tags != null)
                        {
                            foreach (string tag in stackDesc.Tags)
                            {
                                if (tagList.Contains(tag))
                                {
                                    result.Add(GetInfo(stackDesc.Id));
                                    break;
                                }
                            }
                        }
                    }
                }

                return result;
            }

            List<string> tags = new List<string>();
            var inventories = _manager.Player.References.Inventories;
            if (!inventories.ContainsKey(_inventoriesId))
            {
                return result;
            }

            InventoryDescription inventoryDesc = inventories[_inventoriesId];
            InventoryBlackListDescription blackListDesc = _manager.Player.References.InventoriesBlackList[_infoDialogDescription.BlackListId];

            foreach (KeyValuePair<string, InventoryCellDescription> cellPair in inventoryDesc.Cells)
            {
                InventoryCellDescription cell = cellPair.Value;
                if (cell.Type == "tag" && cell is TagInventoryCellDescription tagCell)
                {
                    if (!tags.Contains(tagCell.Tag))
                    {
                        tags.Add(tagCell.Tag);
                    }
                }
            }

            foreach (InventoryStackDescription stackDesc in inventoryStacks.Values)
            {
                if (blackListDesc != null && blackListDesc.Items.Contains(stackDesc.Id))
                {
                    continue;
                }

                if (stackDesc.Tags != null)
                {
                    foreach (string tag in stackDesc.Tags)
                    {
                        if (tags.Contains(tag))
                        {
                            result.Add(GetInfo(stackDesc.Id));
                            break;
                        }
                    }
                }
            }

            return result;
        }

        // PORTED_RVA: 0x4867b98
        private SingleRewardInfo GetInfo(string id)
        {
            InventoryStackView view = _manager.References.InventoryStackViews[id];
            InventoryStackDescription desc = _manager.References.InventoryStacks[id];
            IInventoryStack stack = FactoryManager.Factory.Build<IInventoryStack>(desc.Type, id, desc, EmptyRaw.Default);
            SingleRewardInfo info = new SingleRewardInfo(view.Id, view.Sprite, 1d, view.Name, view.Description, null, true);
            info.SetInventoryStack(stack);
            return info;
        }

        // PORTED_RVA: 0x4867e70
        protected override void OnHide()
        {
            base.OnHide();
            _animationCancellationToken.Cancel();
            LdoePlayerPrefs.SetInt("info_item_list_dialog_showed", 1);
        }

        // PORTED_RVA: 0x4867f00
        protected override void OnDispose()
        {
            base.OnDispose();
            _animationCancellationToken.Cancel();
        }

        // PORTED_RVA: 0x486697c
        private async void SetCloseButtonsInteractableWithDelay(int delayMilliseconds, SimpleCancellationToken cancellationToken)
        {
            UpdateTimerAmount(delayMilliseconds);
            while (delayMilliseconds > 0)
            {
                await Task.Delay(250);
                if (cancellationToken.IsCancelled)
                {
                    return;
                }

                delayMilliseconds -= 250;
                UpdateTimerAmount(delayMilliseconds);
            }

            if (!cancellationToken.IsCancelled)
            {
                _container.CloseButtonsInteractableState.State = 1;
            }
        }

        // PORTED_RVA: 0x4866710
        private void UpdateTimerAmount(int timeLeftMilliseconds)
        {
            if (_container != null)
            {
                string format = string.Format("{0}{1}", Mathf.CeilToInt(timeLeftMilliseconds * 0.001f), LocalizationManager.GetTranslation("time_seconds"));
                _container.InteractableDelayTimerAmount.text = string.Format(format, string.Empty, string.Empty, string.Empty, string.Empty);
            }
        }

        // PORTED_RVA: 0x4867f28
        protected override void OnNativeReturn()
        {
            CallBackgroundButtonClick();
        }

        // PORTED_RVA: 0x4867f30
        protected override IAwaiter<ValueTuple<bool, object>> GetResult()
        {
            return CompletedAwaiter.Default<ValueTuple<bool, object>>();
        }

        // PORTED_RVA: 0x4867fc4
        public InfoItemListDialog()
        {
        }
    }
}
