// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.ResetEnergyDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class ResetEnergyDialog : global::Assets.Core.Game.Dialogs.Inventory.ConfirmResetDialog
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.AdsButtonContainer _adsButtonContainer;
        private global::Assets.Core.Models.Users.Player _player;
        private global::UnityEngine.Coroutine _coroutine;
        private global::Assets.Core.Game.Dialogs.AdsButtonController _adsButtonController;
        private readonly global::UnityEngine.WaitForSeconds _updateTime;
        private readonly string _rewardedVideoAdId;

        // PORTED_RVA: 0x5071c34
        protected override void OnInit()
        {
            _player = _manager.Player;
            _adsButtonController = new global::Assets.Core.Game.Dialogs.AdsButtonController(_manager, _adsButtonContainer, _rewardedVideoAdId);
            _adsButtonController.Activate();
            _adsButtonController.Clicked += CallAds;
            var view = _manager.References.ContentViews["reset_energy_dialog"];
            _adsButtonController.SetIconLabelAmount(global::Extensions.RawNodeExtension.GetInt(view.ParamsNode, "ads_reward", 0));
            base.OnInit();
            if (_coroutine != null)
            {
                StopCoroutine(_coroutine);
                _coroutine = null;
            }
            _coroutine = StartCoroutine(CheckAdsStatus());
        }

        // PORTED_RVA: 0x5071e30
        private global::System.Collections.IEnumerator CheckAdsStatus()
        {
            while (true)
            {
                yield return _updateTime;
                UpdateButton();
            }
        }

        // PORTED_RVA: 0x5071ec4
        protected override void OnShow()
        {
            base.OnShow();
            UpdateButton();
        }

        // PORTED_RVA: 0x5071ee0
        private void UpdateButton()
        {
            var isSync = _manager.Player.Character.States["is_sync"].Activated;
            var interactable = _manager.ModelView.AdsModelView.CheckAvailable(_manager.EntityContext, _rewardedVideoAdId) && CheckRefillAction("ads_reward");
            _adsButtonController.SetVisibility(!isSync);
            _adsButtonController.SetInteractable(interactable);
        }

        // PORTED_RVA: 0x50720cc
        private bool CheckRefillAction(string actionId)
        {
            return _manager.References.Actions[actionId].Check(_manager.Player);
        }

        // PORTED_RVA: 0x50721d0
        private async void CallAds()
        {
            if (!IsShow)
            {
                return;
            }
            CallCancel();
            var args = new global::System.Collections.Generic.Dictionary<string, object>();
            args.Add("converter_id", "refill_energy_by_ads");
            var context = new global::Assets.Core.Manager.ServerCommands.HybridActionContext(global::Models.HybridActions.ServerHybridActionsIds.ConvertResourceAndSpendAdImpression, global::Extensions.EmptyRaw.Default, args, "", "");
            var serverCommand = new global::Assets.Core.Manager.ServerCommands.InvokeServerHybridActionCommand(_player, context);
            var clientCommand = new global::Assets.Core.Manager.LocalCommands.ClientLocalCommand(_player, serverCommand);
            var adsContext = new global::Assets.Core.Manager.ModelViews.Ads.RewardedAdsContext(_manager.EntityContext, _rewardedVideoAdId, serverCommand, "ads_reward", "reset_energy_fail", null);
            await _manager.EntityContext.LocalCommandController.TryExecuteAction<global::Assets.Core.Manager.ModelViews.Ads.IAdsContext>(clientCommand, _player.Context.ModelView.AdsModelView.ShowAds, adsContext);
        }

        // PORTED_RVA: 0x5072278
        public override void Dispose()
        {
            _adsButtonController.Clicked -= CallAds;
            _adsButtonController.Deactivate();
            if (_coroutine != null)
            {
                StopCoroutine(_coroutine);
                _coroutine = null;
            }
            base.Dispose();
        }

        // PORTED_RVA: 0x5072348
        public ResetEnergyDialog()
        {
            _updateTime = new global::UnityEngine.WaitForSeconds(1f);
            _rewardedVideoAdId = "reset_energy";
        }
    }
}
