// PORTED_CLASS: Assets.Core.Game.Dialogs.RewardNotifyDialogContoller
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using System.Collections.Generic;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Recipe;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs
{
    public class RewardNotifyDialogContoller : ModalDialogController
    {
        public Image Icon;
        private string _recipeId;
        private string _researchId;
        private Coroutine _coroutine;

        // PORTED_RVA: 0x4d2f888
        public override bool BlockingDpad => false;

        // PORTED_RVA: 0x4d2f890
        public override bool IsDecorativeNotification => true;

        // PORTED_RVA: 0x4d2f898
        protected override string AppearAnimation => "RewardNotify_Show";

        // PORTED_RVA: 0x4d2f8d8
        protected override string HideAnimation => "RewardNotify_Hide";

        // PORTED_RVA: 0x4d2f918
        public void SetResearchId(string researchId)
        {
            _researchId = researchId;
        }

        // PORTED_RVA: 0x4d2f920
        protected override void OnShow()
        {
            base.OnShow();
            var references = _manager.References;
            var recipeViewDescriptions = references.RecipesView;
            foreach (KeyValuePair<string, RecipeDescription> pair in references.Recipes)
            {
                if (pair.Value.Research != _researchId)
                {
                    continue;
                }

                _recipeId = pair.Value.Id;
                var recipeViewDescription = recipeViewDescriptions[pair.Key];
                var inventoryStackView = references.InventoryStackViews[recipeViewDescription.ItemDescription.Id];
                Icon.sprite = _manager.LoadManager.GetSprite(inventoryStackView.Sprite);
                Icon.SetNativeSize();
                break;
            }
            _coroutine = StartCoroutine(HideProcess());
        }

        // PORTED_RVA: 0x4d2fc84
        protected override void OnConfirmButtonClick()
        {
            base.OnConfirmButtonClick();
            var dict = new Dictionary<string, object>();
            dict.Add("recipe_id", _recipeId);
            _manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("craft", dict));
        }

        // PORTED_RVA: 0x4d2fc18
        private IEnumerator HideProcess()
        {
            yield return new WaitForSeconds(3f);
            Hide();
        }

        // PORTED_RVA: 0x4d2fe08
        protected override void OnHide()
        {
            DisposeCoroutine();
        }

        // PORTED_RVA: 0x4d2fe24
        private void DisposeCoroutine()
        {
            if (_coroutine != null)
            {
                StopCoroutine(_coroutine);
                _coroutine = null;
            }
        }

        // PORTED_RVA: 0x4d2fe68
        protected override void OnNativeReturn()
        {
        }

        // PORTED_RVA: 0x4d2fe6c
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4d2ff00
        public RewardNotifyDialogContoller()
        {
        }
    }
}
