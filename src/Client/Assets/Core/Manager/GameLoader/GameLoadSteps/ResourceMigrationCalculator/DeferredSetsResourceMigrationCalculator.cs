namespace Assets.Core.Manager.GameLoader.GameLoadSteps.ResourceMigrationCalculator
{
    public class DeferredSetsResourceMigrationCalculator : global::Assets.Core.Manager.GameLoader.GameLoadSteps.ResourceMigrationCalculator.ResourceMigrationCalculator
    {
        public DeferredSetsResourceMigrationCalculator(global::Assets.Core.Manager.GameManager manager)
            : base(manager)
        {
        }

        public override void Calculate(global::Core.Manager.GameLoader.GameLoadSteps.MigrationPayload payload)
        {
            global::Assets.Core.Manager.TransactionManager transactionManager = _manager.TransactionManager;
            foreach (global::Assets.Core.Manager.GameLoader.GameLoadSteps.ServerResourcesMigration.CorrectionDescription correction in
                _manager.References.ServerResourcesMigrationDescriptions["0"].DeferredSetsCorrectionDescriptions)
            {
                foreach (string transactionId in correction.TransactionsIds)
                {
                    if (!transactionManager.Transactions.UsedTransaction.TryGetValue(
                        transactionId,
                        out global::System.Collections.Generic.List<global::Assets.Core.Models.Transaction.TransactionModel> transactions) ||
                        transactions.Count == 0)
                    {
                        continue;
                    }

                    global::Assets.Core.Models.Shop.ShopDefferedSet.ShopDefferedSetDescription description =
                        _manager.References.ShopDefferedSetDescriptions[correction.ItemId];
                    global::System.Collections.Generic.List<global::Assets.Core.Models.Shop.ShopInboxItem.IShopInboxItem> items =
                        _manager.Player.ShopInbox.GetItems(description.Id);

                    for (int i = 0; i < items.Count; i++)
                    {
                        global::Assets.Core.Models.Shop.ShopInboxItem.ShopInboxDefferedSetItem setItem =
                            (global::Assets.Core.Models.Shop.ShopInboxItem.ShopInboxDefferedSetItem)items[i];
                        int coins = setItem.IsFirstRewardAwarded
                            ? 0
                            : description.RepeatableFirstSyncResourceValue + description.FirstSyncResourceValue;
                        global::System.Collections.Generic.List<int> readyCoins =
                            setItem.GetReadyCoinsCount(description, setItem.StartTs + description.LifeTime);
                        for (int j = 0; j < readyCoins.Count; j++)
                        {
                            coins += readyCoins[j];
                        }

                        payload.Coins -= coins;
                        payload.CoinsLimit += coins;
                    }
                }
            }
        }
    }
}
