// PORTED_CLASS: Assets.Core.Manager.ModelViews.TooltipModelView
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Assets.Core.Game.Battle.Gui.Tooltips;
using Assets.Core.Game.Battle.Gui.Tooltips.Factory;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Game.Dialogs.OverlayDialogs.SkinPreview;
using Assets.Core.Game.Dialogs.OverlayDialogs.SyncGachaPreview;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.Shop.RewardResultInfo;
using Assets.Core.Game.SyncRewardInfo;
using Assets.Core.Models.Content;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Items;
using Assets.Core.Models.Recipe;
using Extensions;
using Framework.Legacy.Core.Collection;
using I2.Loc;
using Models.Model.Gacha;
using Models.Model.InventoryItem;
using Models.Model.Skin;
using Models.Model.SkinGroup;
using Models.Model.Spell;
using Models.Model.StallSkins;
using Models.Model.StatsDescription;
using UnityEngine;

namespace Assets.Core.Manager.ModelViews
{
    public class TooltipModelView
    {
        private TooltipParamsFactory _factory;
        private ChristmasTreeToyRatingDescription _christmasToys;
        private InventoryStackViews _stackViews;
        private readonly GameManager _manager;
        private Coroutine _showTooltipRoutine;
        private Coroutine _hideTooltipRoutine;

        // PORTED_RVA: 0x58512e8
        // PORTED_RVA: 0x5851398
        public event Action<Vector2, ITooltipParams, bool> EventShowTooltip;

        // PORTED_RVA: 0x5851448
        // PORTED_RVA: 0x58514e4
        public event Action EventHideTooltip;

        // PORTED_RVA: 0x5851580
        public TooltipModelView(GameManager manager)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x58515b0
        public void Init()
        {
            _factory = new TooltipParamsFactory(_manager);
            _christmasToys = _manager.References.ChristmasTreeToyRatingDescription;
            _stackViews = _manager.References.InventoryStackViews;
        }

        // PORTED_RVA: 0x5851668
        public void ShowItemTooltip(IInventoryItemDescription itemDescription, Vector3 position, Vector3 offset)
        {
            IStatsDescription stats = itemDescription.Stats;
            ISpellDescription spell = stats.FirstAdditionalSpell ?? stats.SecondAdditionalSpell ?? stats.ThirdAdditionalSpell;
            ITooltipParams tooltipParams = spell != null
                ? (ITooltipParams)_factory.BuildSpellItemParams(itemDescription, spell)
                : _factory.BuildParams(itemDescription);
            CallShowTooltip(tooltipParams);
        }

        // PORTED_RVA: 0x5851a64
        public void ShowGachaTooltip(IGachaDescription gachaDescription, Vector3 position, Vector3 offset, bool isLight = false)
        {
            if (isLight)
            {
                CallShowTooltip(_factory.BuildGachaParams(gachaDescription));
            }
            else
            {
                _manager.ModelView.DialogsModel.OverlayDialogs.Get<SyncGachaPreviewDialog>("sync_gacha_preview").Setup(gachaDescription).Show();
            }
        }

        // PORTED_RVA: 0x5851b44
        public void ShowTooltip(string caption, string description, Vector3 position, Vector3 offset, bool needMoveWhenOverlap = true)
        {
            CallShowTooltip(_factory.BuildSimpleTermParams(
                LocalizationManager.GetTermTranslation(caption, true),
                LocalizationManager.GetTermTranslation(description, true),
                needMoveWhenOverlap));
        }

        // PORTED_RVA: 0x5851c3c
        public void ShowResourceTooltip(string resourceId, Vector3 position, Vector3 offset, bool needMoveWhenOverlap = true)
        {
            ResourceViewDescription view = _manager.References.ResourceViewDescriptions[resourceId];
            ShowTooltip(view.Name, view.Description, position, offset, needMoveWhenOverlap);
        }

        // PORTED_RVA: 0x5851cc8
        public void ShowTooltipWithAdditionalDescription(string caption, string description, string additionalDescription, Vector3 position, Vector3 offset, bool needMoveWhenOverlap = true)
        {
            CallShowTooltip(_factory.BuildParamsWithAdditionalDescription(caption, description, additionalDescription, needMoveWhenOverlap));
        }

        // PORTED_RVA: 0x5851cfc
        public void ShowStackOrPlainTooltip(SingleRewardInfo rewardInfo, Vector3 position, Vector3 offset)
        {
            if (rewardInfo.InventoryStack != null)
            {
                ShowInventoryStackTooltip(rewardInfo.InventoryStack, position, offset);
            }
            else if (_manager.References.InventoryStacks.ContainsKey(rewardInfo.Id))
            {
                ShowStackTooltipByTag(rewardInfo.Id, position, offset);
            }
            else
            {
                ShowTooltip(rewardInfo.Name, rewardInfo.Description, position, offset);
            }
        }

        // PORTED_RVA: 0x585206c
        public void ShowTranslatedTooltip(string caption, string description, Vector3 position, Vector3 offset, string expiringText = null, double expiringTs = 0d)
        {
            ITooltipParams tooltipParams = expiringTs > 0.0 && !string.IsNullOrEmpty(expiringText)
                ? _factory.BuildExpiringParams(caption, description, expiringText, expiringTs)
                : _factory.BuildSimpleParams(caption, description);
            CallShowTooltip(tooltipParams);
        }

        // PORTED_RVA: 0x585210c
        public void ShowTabTooltip(string description, Vector3 position, ITooltipConfig config = null)
        {
            CallShowTooltip(_factory.BuildTabParams(description, position, config));
        }

        // PORTED_RVA: 0x585213c
        public void ShowColoredTooltip(string caption, string description, Color color)
        {
            CallShowTooltip(_factory.BuildColoredParams(caption, description, color));
        }

        // PORTED_RVA: 0x5851e28
        public void ShowInventoryStackTooltip(IInventoryStack stack, Vector3 position, Vector3 offset, bool immediate = false)
        {
            string id = stack.GetDescription().Id;
            if (!_stackViews[id].ShowTooltip)
            {
                return;
            }

            if (stack is WeaponInventoryStack weaponStack)
            {
                CallShowTooltip(_factory.BuildWeaponParams(weaponStack), immediate);
            }
            else if (_christmasToys.ContainStack(id))
            {
                CallShowTooltip(_factory.BuildChristmasToyStackParams(stack), immediate);
            }
            else
            {
                ShowSimpleStackTooltip(id, position, offset, immediate);
            }
        }

        // PORTED_RVA: 0x5852210
        public void ShowWeaponStackTooltipWithRewardInfo(Vector3 position, Vector3 offset, SingleRewardInfo singleRewardInfo)
        {
            CallShowTooltip(_factory.BuildWeaponParamsWithRewardInfo(singleRewardInfo));
        }

        // PORTED_RVA: 0x5852240
        public void ShowChristmasToyStackTooltipWithRewardInfo(Vector3 position, Vector3 offset, SingleRewardInfo singleRewardInfo, double ratingPoints)
        {
            CallShowTooltip(_factory.BuildChristmasToyParamsWithRewardInfo(singleRewardInfo, ratingPoints));
        }

        // PORTED_RVA: 0x585216c
        public void ShowSimpleStackTooltip(string stackId, Vector3 position, Vector3 offset, bool immediate = false)
        {
            if (!_stackViews[stackId].ShowTooltip)
            {
                return;
            }

            CallShowTooltip(_factory.BuildStackParams(stackId), immediate);
        }

        // PORTED_RVA: 0x5852274
        private IEnumerator ShowTooltipRoutine(float delay, Action onElapsed)
        {
            yield return new WaitForSeconds(delay);
            onElapsed();
            _showTooltipRoutine = null;
        }

        // PORTED_RVA: 0x5852334
        public void ShowTransportSkinTooltip(string paintId, string caption)
        {
            ShowDelayedTooltip(0.2f, () =>
            {
                TransportSkinPreviewDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<TransportSkinPreviewDialog>("bike_preview");
                if (!dialog.CanBeUsed)
                {
                    dialog.Blocked = false;
                    return;
                }

                dialog.Setup(paintId, caption);
                dialog.Show();
            });
        }

        // PORTED_RVA: 0x5852434
        private void ShowDelayedTooltip(float showDelay, Action showAction)
        {
            StopShowingTooltipRoutine();
            _showTooltipRoutine = _manager.StartCoroutine(ShowTooltipRoutine(showDelay, showAction));
        }

        // PORTED_RVA: 0x58524d0
        public void ShowBodypartSkinTooltip(string skinId)
        {
            ShowDelayedTooltip(0.2f, () =>
            {
                SkinPreviewDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<SkinPreviewDialog>("skin_preview");
                if (!dialog.CanBeUsed)
                {
                    dialog.Blocked = false;
                    return;
                }

                dialog.Setup(_manager.Player.Character, skinId);
                dialog.Show();
            });
        }

        // PORTED_RVA: 0x58525b4
        public void ShowRewardResultTooltip(SingleRewardResultInfo resultInfo, Vector3 position, Vector3 offset)
        {
            if (resultInfo.MercenaryRewardType == MercenaryRewardType.Mercenary)
            {
                ShowMercenaryPreview(resultInfo.Id);
            }
            else
            {
                ShowTooltip(resultInfo.Name, resultInfo.Description, position, offset);
            }
        }

        // PORTED_RVA: 0x58525e4
        public void ShowMercenaryPreview(string mercenaryId)
        {
            ShowDelayedTooltip(0.2f, () =>
            {
                NewMercenaryPreviewDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<NewMercenaryPreviewDialog>("mercenary_preview");
                if (!dialog.CanBeUsed)
                {
                    dialog.Blocked = false;
                    return;
                }

                dialog.Setup(mercenaryId);
                dialog.Show();
            });
        }

        // PORTED_RVA: 0x58526c8
        public void ShowFurnitureTooltip(string stackId)
        {
            ShowDelayedTooltip(0.2f, () =>
            {
                FurniturePreviewDialog dialog = GameManager.Instance.ModelView.DialogsModel.OverlayDialogs.Get<FurniturePreviewDialog>("furniture_preview");
                if (!dialog.CanBeUsed)
                {
                    dialog.Blocked = false;
                    return;
                }

                dialog.Setup(stackId);
                dialog.Show();
            });
        }

        // PORTED_RVA: 0x5851fd8
        public void ShowStackTooltipByTag(string stackId, Vector3 position, Vector3 offset)
        {
            IInventoryStack stack = _manager.References.GetInventoryStack(stackId, 1);
            ShowStackTooltipByTag(stack, position, offset);
        }

        // PORTED_RVA: 0x5852498
        private void StopShowingTooltipRoutine()
        {
            if (_showTooltipRoutine != null)
            {
                _manager.StopCoroutine(_showTooltipRoutine);
            }

            _showTooltipRoutine = null;
        }

        // PORTED_RVA: 0x585279c
        public void ShowStackTooltipByTag(IInventoryStack stack, Vector3 position, Vector3 offset)
        {
            bool isPaintPattern = stack.GetDescription().Tags.Contains("paint_pattern");
            bool isBodypartSkin = stack.GetDescription().Tags.Contains("bodypart_skin");
            bool isFurniturePreview = stack.GetDescription().Tags.Contains("furniture_preview");
            if (isPaintPattern)
            {
                ShowTransportSkinTooltip(stack.Id, _manager.References.InventoryStackViews[stack.Id].Name);
            }
            else if (isBodypartSkin)
            {
                ShowBodypartSkinTooltip(stack.Id);
            }
            else if (isFurniturePreview)
            {
                ShowFurnitureTooltip(stack.Id);
            }
            else
            {
                ShowInventoryStackTooltip(stack, position, offset);
            }
        }

        // PORTED_RVA: 0x5852c44
        public void ShowSyncSkinTooltip(ISkinGroupDescription skinGroup, ISkinDescription skin)
        {
            if (skinGroup.Id == "bike")
            {
                SyncBikeSkinPreviewDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<SyncBikeSkinPreviewDialog>("sync_bike_skin_preview");
                dialog.Setup(skinGroup, skin);
                dialog.Show();
            }
            else
            {
                SyncSkinPreviewDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<SyncSkinPreviewDialog>("sync_skin_preview");
                dialog.Setup(skinGroup, skin);
                dialog.Show();
            }
        }

        // PORTED_RVA: 0x5852df8
        public void ShowStallSkinTooltip(IStallSkinDescription skin)
        {
            SyncStallSkinPreviewDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<SyncStallSkinPreviewDialog>("sync_stall_skin_preview");
            dialog.Setup(skin);
            dialog.Show();
        }

        // PORTED_RVA: 0x5852e9c
        public void ShowSyncTooltip(SingleRewardInfo rewardInfo, Vector3 position, Vector3 offset)
        {
            if (rewardInfo.SkinGroup != null)
            {
                ISkinGroupDescription skinGroup = _manager.SyncGameManager.UserEntityContext.References.Get<ISkinGroupDescription>("skins")[rewardInfo.SkinGroup];
                ISkinDescription skin = skinGroup.Skins[rewardInfo.Id];
                ShowSyncSkinTooltip(skinGroup, skin);
                return;
            }

            IDictionaryCollection<IStallSkinDescription> stallSkins = _manager.SyncGameManager.UserEntityContext.References.Get<IStallSkinDescription>("stall_skins");
            if (stallSkins.Keys.Contains(rewardInfo.Id))
            {
                ShowStallSkinTooltip(stallSkins[rewardInfo.Id]);
                return;
            }

            IInventoryItemDescription itemDescription = _manager.SyncGameManager.UserEntityContext.References.Get<IInventoryItemDescription>("inventory_items")[rewardInfo.Id];
            ShowItemTooltip(itemDescription, position, offset);
        }

        // PORTED_RVA: 0x5853594
        public void ShowRewardTooltip(SingleRewardInfo rewardInfo, Vector3 position, Vector3 offset)
        {
            if (rewardInfo.IsSync)
            {
                IInventoryItemDescription itemDescription = _manager.SyncGameManager.UserEntityContext.References.Get<IInventoryItemDescription>("inventory_items")[rewardInfo.Id];
                ShowItemTooltip(itemDescription, position, offset);
                return;
            }

            if (rewardInfo.RewardType == RewardType.RewardsBundle)
            {
                ShowRewardsBundleTooltip(rewardInfo);
                return;
            }

            if (rewardInfo.RewardType == RewardType.BluePrintBundle)
            {
                ShowBlueprintBundleTooltip(rewardInfo, position, offset);
                return;
            }

            if (rewardInfo.InventoryStack != null)
            {
                if (rewardInfo.InventoryStack is WeaponInventoryStack)
                {
                    ShowWeaponStackTooltipWithRewardInfo(position, offset, rewardInfo);
                    return;
                }

                if (_manager.References.ChristmasTreeToyRatingDescription.ContainStack(rewardInfo.Id))
                {
                    double ratingPoints = _manager.References.ChristmasTreeToyRatingDescription.GetRatingPoints(_manager.Player, rewardInfo.InventoryStack);
                    ShowChristmasToyStackTooltipWithRewardInfo(position, offset, rewardInfo, ratingPoints);
                    return;
                }

                ShowSimpleStackTooltip(rewardInfo.InventoryStack.Id, position, offset);
                return;
            }

            if (_manager.References.InventoryStacks.ContainsKey(rewardInfo.Id))
            {
                ShowStackTooltipByTag(rewardInfo.Id, position, offset);
                return;
            }

            if (rewardInfo.MercenaryRewardType == MercenaryRewardType.Mercenary || rewardInfo.MercenaryRewardType == MercenaryRewardType.Contract)
            {
                ShowMercenaryPreview(rewardInfo.Id);
                return;
            }

            if (rewardInfo.AdditionalData.ContainsKey("additional_description"))
            {
                ShowTooltipWithAdditionalDescription(
                    rewardInfo.Name,
                    rewardInfo.Description,
                    rewardInfo.AdditionalData.GetString("additional_description", ""),
                    position,
                    offset);
                return;
            }

            ShowTooltip(rewardInfo.Name, rewardInfo.Description, position, offset);
        }

        // PORTED_RVA: 0x5853af4
        private void ShowBlueprintBundleTooltip(SingleRewardInfo rewardInfo, Vector3 position, Vector3 offset)
        {
            ContentView contentView = _manager.References.ContentViews["recipe_bundles_tooltip_description"];
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(LocalizationManager.GetTermTranslation(contentView.Description, true));
            List<string> recipes = rewardInfo.AdditionalData.GetStringList("recipes");
            for (int i = 0; i < recipes.Count; i++)
            {
                string recipeId = recipes[i];
                RecipeViewDescription recipeView = _manager.References.RecipesView[recipeId];
                sb.AppendLine(LocalizationManager.GetTermTranslation(recipeView.StackViewDescription.Name, true));
            }

            CallShowTooltip(_factory.BuildSimpleTermParams(
                LocalizationManager.GetTermTranslation(contentView.Name, true),
                sb.ToString()));
        }

        // PORTED_RVA: 0x5853dc8
        private void ShowRewardsBundleTooltip(SingleRewardInfo rewardInfo)
        {
            string tooltipDataKey = rewardInfo.AdditionalData.GetString("tooltip_data", "");
            if (!_manager.References.ContentViews.TryGetValue(tooltipDataKey, out ContentView contentView))
            {
                return;
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine(LocalizationManager.GetTermTranslation(contentView.Description, true));
            foreach (string rewardName in rewardInfo.AdditionalData.GetStringList("reward_names"))
            {
                sb.AppendLine(LocalizationManager.GetTermTranslation(rewardName, true));
            }

            CallShowTooltip(_factory.BuildSimpleTermParams(
                LocalizationManager.GetTermTranslation(contentView.Name, true),
                sb.ToString()));
        }

        // PORTED_RVA: 0x5854110
        public void HideTooltip()
        {
            StopHidingTooltipRoutine();
            StopShowingTooltipRoutine();
            EventHideTooltip?.Invoke();
        }

        // PORTED_RVA: 0x5851898
        private void CallShowTooltip(ITooltipParams tooltipParams, bool immediate = false)
        {
            StopHidingTooltipRoutine();
            Vector2 position = tooltipParams.Position == Vector2.zero
                ? _manager.InputController.GetCurrentPointerPosition()
                : tooltipParams.Position;
            EventShowTooltip?.Invoke(position, tooltipParams, immediate);
        }

        // PORTED_RVA: 0x5854180
        public void CloseAfter(float time)
        {
            StopHidingTooltipRoutine();
            _hideTooltipRoutine = _manager.StartCoroutine(HideToolTipRoutine(time));
        }

        // PORTED_RVA: 0x58541dc
        private IEnumerator HideToolTipRoutine(float time)
        {
            yield return new WaitForSeconds(time);
            HideTooltip();
        }

        // PORTED_RVA: 0x5854148
        private void StopHidingTooltipRoutine()
        {
            if (_hideTooltipRoutine != null)
            {
                _manager.StopCoroutine(_hideTooltipRoutine);
            }

            _hideTooltipRoutine = null;
        }

        // PORTED_RVA: 0x5854280
        public void Dispose()
        {
            StopShowingTooltipRoutine();
        }
    }
}
