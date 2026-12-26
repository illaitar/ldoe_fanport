namespace Assets.Core.Manager.GameLoader.GameLoadSteps.ResourceMigrationCalculator
{
    public class CumulativeBoxesResourceMigrationCalculator : global::Assets.Core.Manager.GameLoader.GameLoadSteps.ResourceMigrationCalculator.ResourceMigrationCalculator
    {
        public CumulativeBoxesResourceMigrationCalculator(global::Assets.Core.Manager.GameManager manager)
            : base(manager)
        {
        }

        public override void Calculate(global::Core.Manager.GameLoader.GameLoadSteps.MigrationPayload payload)
        {
            global::Assets.Core.Manager.TransactionManager transactionManager = _manager.TransactionManager;
            foreach (global::Assets.Core.Manager.GameLoader.GameLoadSteps.ServerResourcesMigration.CorrectionDescription correction in
                _manager.References.ServerResourcesMigrationDescriptions["0"].CumulativeBoxesCorrectionDescriptions)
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

                    global::Assets.Core.Models.Shop.ShopInboxItem.IShopInboxItem item = _manager.Player.ShopInbox.GetItem(correction.ItemId);
                    if (item == null)
                    {
                        continue;
                    }

                    global::Assets.Core.Models.Shop.ShopCumulativeBox.ShopCumulativeBox cumulativeBox =
                        _manager.Player.Get<global::Assets.Core.Models.Shop.ShopCumulativeBox.ShopCumulativeBoxes>("shop_cumulative_boxes")[correction.ItemId];
                    global::Assets.Core.Models.Shop.ShopInboxItem.ShopInboxCumulativeBoxItem boxItem =
                        (global::Assets.Core.Models.Shop.ShopInboxItem.ShopInboxCumulativeBoxItem)item;

                    foreach (global::System.Collections.Generic.KeyValuePair<string, global::System.Collections.Generic.List<int>> rewardEntry in boxItem.BoxRewardsIds)
                    {
                        global::Assets.Core.Models.Shop.ShopCumulativeBox.CoinsStageDescription coinsStage =
                            cumulativeBox.Description.GetCoinsStageDescription(rewardEntry.Key);
                        if (coinsStage != null)
                        {
                            payload.Coins -= coinsStage.Amount;
                            payload.CoinsLimit += coinsStage.Amount;
                        }
                    }
                }
            }
        }
    }
}
