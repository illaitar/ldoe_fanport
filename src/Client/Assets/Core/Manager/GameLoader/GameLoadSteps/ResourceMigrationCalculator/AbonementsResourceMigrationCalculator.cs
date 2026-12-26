namespace Assets.Core.Manager.GameLoader.GameLoadSteps.ResourceMigrationCalculator
{
    public class AbonementsResourceMigrationCalculator : global::Assets.Core.Manager.GameLoader.GameLoadSteps.ResourceMigrationCalculator.ResourceMigrationCalculator
    {
        public AbonementsResourceMigrationCalculator(global::Assets.Core.Manager.GameManager gameManager)
            : base(gameManager)
        {
        }

        public override void Calculate(global::Core.Manager.GameLoader.GameLoadSteps.MigrationPayload payload)
        {
            RecountPremiumCategory(payload, _manager.TransactionManager);
            RecountFreeCategory(payload);
        }

        private void RecountPremiumCategory(global::Core.Manager.GameLoader.GameLoadSteps.MigrationPayload payload, global::Assets.Core.Manager.TransactionManager transactionManager)
        {
            foreach (global::Assets.Core.Manager.GameLoader.GameLoadSteps.ServerResourcesMigration.CorrectionDescription correction in
                _manager.References.ServerResourcesMigrationDescriptions["0"].AbonementsCorrectionDescriptions)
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

                    global::Assets.Core.Models.Shop.ShopAbonement.IShopAbonementDescription abonement =
                        _manager.References.ShopAbonementsDescriptions[correction.ItemId];
                    int claimedCount = abonement.GetClaimedRewardsCount(
                        _manager.Player,
                        global::Assets.Core.Models.Shop.ShopAbonement.Circuit.BattlePass,
                        "premium");
                    for (int i = 0; i < abonement.GetLevelsCount(global::Assets.Core.Models.Shop.ShopAbonement.Circuit.BattlePass); i++)
                    {
                        global::Assets.Core.Models.Shop.ShopAbonement.ShopAbonementServerResourceLevelDescription resourceDescription =
                            abonement.GetServerResourceLevelDescription(
                                i.ToString(),
                                global::Assets.Core.Models.Shop.ShopAbonement.Circuit.BattlePass,
                                "premium");
                        if (resourceDescription != null)
                        {
                            FillPayloadByPremiumResourceData(payload, resourceDescription, i >= claimedCount);
                        }
                    }
                }
            }
        }

        private void RecountFreeCategory(global::Core.Manager.GameLoader.GameLoadSteps.MigrationPayload payload)
        {
            foreach (global::Assets.Core.Models.Shop.ShopAbonement.IShopAbonementDescription abonement in
                _manager.References.ShopAbonementsDescriptions.Values)
            {
                if (!abonement.IsCountByServerResourcesMigration)
                {
                    continue;
                }

                int claimedCount = abonement.GetClaimedRewardsCount(
                    _manager.Player,
                    global::Assets.Core.Models.Shop.ShopAbonement.Circuit.BattlePass,
                    "free");
                for (int i = 0; i < abonement.GetLevelsCount(global::Assets.Core.Models.Shop.ShopAbonement.Circuit.BattlePass); i++)
                {
                    global::Assets.Core.Models.Shop.ShopAbonement.ShopAbonementServerResourceLevelDescription resourceDescription =
                        abonement.GetServerResourceLevelDescription(
                            i.ToString(),
                            global::Assets.Core.Models.Shop.ShopAbonement.Circuit.BattlePass,
                            "free");
                    if (resourceDescription != null)
                    {
                        FillPayloadByFreeResourceData(payload, resourceDescription, i >= claimedCount);
                    }
                }
            }
        }

        private void FillPayloadByFreeResourceData(
            global::Core.Manager.GameLoader.GameLoadSteps.MigrationPayload payload,
            global::Assets.Core.Models.Shop.ShopAbonement.ShopAbonementServerResourceLevelDescription resourceDescription,
            bool isLevelGreaterClaimedCount)
        {
            if (resourceDescription == null)
            {
                return;
            }

            if (resourceDescription.ResourceId == "coins" && isLevelGreaterClaimedCount)
            {
                payload.CoinsLimit += resourceDescription.Amount;
            }

            if (resourceDescription.ResourceId == "energy_drinks" && !isLevelGreaterClaimedCount)
            {
                payload.EnergyDrinksLimit -= resourceDescription.Amount;
            }
        }

        private void FillPayloadByPremiumResourceData(
            global::Core.Manager.GameLoader.GameLoadSteps.MigrationPayload payload,
            global::Assets.Core.Models.Shop.ShopAbonement.ShopAbonementServerResourceLevelDescription resourceDescription,
            bool isLevelGreaterClaimedCount)
        {
            if (resourceDescription == null)
            {
                return;
            }

            if (resourceDescription.ResourceId == "coins" && isLevelGreaterClaimedCount)
            {
                payload.Coins -= resourceDescription.Amount;
                payload.CoinsLimit += resourceDescription.Amount;
            }

            if (resourceDescription.ResourceId == "energy_drinks" && !isLevelGreaterClaimedCount)
            {
                payload.EnergyDrinksLimit -= resourceDescription.Amount;
            }
        }
    }
}
