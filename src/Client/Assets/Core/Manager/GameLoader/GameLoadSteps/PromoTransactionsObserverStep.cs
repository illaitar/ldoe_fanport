using global::Extensions;

namespace Assets.Core.Manager.GameLoader.GameLoadSteps
{
    public class PromoTransactionsObserverStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        private global::System.Collections.Generic.HashSet<string> _promoTransactionIds = new global::System.Collections.Generic.HashSet<string>();

        public override string StepId => "promo_transactions_observer";
        public override string StepDescription => "Вероятно старый степ, нужно исследовать что за promo_transactions (если есть транзакции из списка - показывает окно с покупками)";

        public PromoTransactionsObserverStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            _manager.PaymentsManagerSupervisor.Context.Model.OnTransactionPurchased += OnTransactionPurchased;
            _promoTransactionIds = _manager.References.ContentViews["promo_transactions"].ParamsNode.GetHashSetString("transactions");
            CallCompleted();
        }

        private void OnTransactionPurchased(string transactionId)
        {
            if (!_promoTransactionIds.Contains(transactionId))
            {
                return;
            }

            _manager.SoundManager.PlaySound("sounds_interface_buy_ding");
            global::Assets.Core.Game.Shop.Controllers.ShopResultDialogController dialog =
                _manager.ModelView.DialogsModel.OverlayDialogs.Get<global::Assets.Core.Game.Shop.Controllers.ShopResultDialogController>("shop_result");
            dialog.SetText("ui_store_result_header", "ui_store_result_description");
            dialog.Show();
        }
    }
}
