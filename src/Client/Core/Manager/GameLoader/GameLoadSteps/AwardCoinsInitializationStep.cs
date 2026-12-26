namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class AwardCoinsInitializationStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        private const int _attemptsCount = 3;
        private readonly global::Assets.Core.Manager.GameLoader.GameLoadSteps.ResourceMigrationCalculator.AbonementsResourceMigrationCalculator _abonementsCalculator;
        private readonly global::Assets.Core.Manager.GameLoader.GameLoadSteps.ResourceMigrationCalculator.CumulativeBoxesResourceMigrationCalculator _cumulativeBoxesCalculator;
        private readonly global::Assets.Core.Manager.GameLoader.GameLoadSteps.ResourceMigrationCalculator.DeferredSetsResourceMigrationCalculator _deferredSetsCalculator;
        private long _coinsToSend;
        private long _energyDrinksToSend;
        private global::Core.Manager.GameLoader.GameLoadSteps.MigrationPayload _payload;
        private int _currentAttempt;

        public override string StepId => "award_coins_initialization";
        public override string StepDescription => "Начисляем монеты по определенным правилам resources_migration_rules";

        public AwardCoinsInitializationStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
            _abonementsCalculator = new global::Assets.Core.Manager.GameLoader.GameLoadSteps.ResourceMigrationCalculator.AbonementsResourceMigrationCalculator(manager);
            _cumulativeBoxesCalculator = new global::Assets.Core.Manager.GameLoader.GameLoadSteps.ResourceMigrationCalculator.CumulativeBoxesResourceMigrationCalculator(manager);
            _deferredSetsCalculator = new global::Assets.Core.Manager.GameLoader.GameLoadSteps.ResourceMigrationCalculator.DeferredSetsResourceMigrationCalculator(manager);
        }

        protected override void OnLoad()
        {
            if (_manager.Player.Context.SyncModels.UserModel.IsResourcesMigrated)
            {
                CallCompleted();
                return;
            }

            global::Framework.Legacy.Core.Collection.IReadOnlyCollection<global::Models.Model.CoinsAwardRules.IResourceIncrementMigrationRuleDescription> migrationRules =
                _manager.SyncGameManager.UserEntityContext.References.Get<global::Models.Model.CoinsAwardRules.IResourceIncrementMigrationRuleDescription>("resources_migration_rules");
            _payload = GetPayload(migrationRules, _manager.TransactionManager);

            long tempCoins = (long)_manager.Player.Resources["temp_coins"].GetAmount();
            if (tempCoins < 0L || tempCoins > _payload.Coins)
            {
                _manager.Player.SetClamp(tempCoins);
            }

            _coinsToSend = global::System.Math.Min(_payload.Coins, tempCoins);

            long energyDrinksClamp = migrationRules.Get<global::Models.Model.CoinsAwardRules.ConstantResourceIncrementMigrationDescription>("energy_drinks_clamp").ConstantAmount;
            long tempEnergyDrinks = (long)_manager.Player.Resources["temp_energy_drinks"].GetAmount();
            if (tempEnergyDrinks > energyDrinksClamp || tempEnergyDrinks < 0L)
            {
                _manager.Player.SetClamp(tempCoins);
            }

            _energyDrinksToSend = global::System.Math.Min(energyDrinksClamp, tempEnergyDrinks);
            _coinsToSend = global::System.Math.Max(0L, _coinsToSend);
            _energyDrinksToSend = global::System.Math.Max(0L, _energyDrinksToSend);
            _payload.CoinsLimit = global::System.Math.Max(0L, _payload.CoinsLimit);
            _payload.EnergyDrinksLimit = global::System.Math.Max(0L, _payload.EnergyDrinksLimit);

            global::Models.Message.ResourcesMigrationMessage message = new global::Models.Message.ResourcesMigrationMessage(
                _coinsToSend,
                _energyDrinksToSend,
                _payload.CoinsLimit,
                _payload.EnergyDrinksLimit);
            _manager.RequestManager.BtlConnection.UdpHost.SendMessage(
                message,
                new global::LdoeClient.Callbacks.SimpleCallbacks(Ack, Fail));
        }

        private global::Core.Manager.GameLoader.GameLoadSteps.MigrationPayload GetPayload(
            global::Framework.Legacy.Core.Collection.IReadOnlyCollection<global::Models.Model.CoinsAwardRules.IResourceIncrementMigrationRuleDescription> migrationRules,
            global::Assets.Core.Manager.TransactionManager transactionManager)
        {
            global::Core.Manager.GameLoader.GameLoadSteps.MigrationPayload payload = new global::Core.Manager.GameLoader.GameLoadSteps.MigrationPayload();
            payload.Coins = GetCoinsFromTransactions(migrationRules, transactionManager);
            payload.EnergyDrinksLimit = GetEnergyDrinksLimitFromTransactions(migrationRules, transactionManager);
            payload.Coins += GetCoinsFromDotaGachas(migrationRules, transactionManager);
            _abonementsCalculator.Calculate(payload);
            _cumulativeBoxesCalculator.Calculate(payload);
            _deferredSetsCalculator.Calculate(payload);
            return payload;
        }

        private int GetCoinsFromDotaGachas(
            global::Framework.Legacy.Core.Collection.IReadOnlyCollection<global::Models.Model.CoinsAwardRules.IResourceIncrementMigrationRuleDescription> migrationRules,
            global::Assets.Core.Manager.TransactionManager transactionManager)
        {
            global::Models.Model.CoinsAwardRules.DotaGachaResourceIncrementMigrationDescription rule =
                migrationRules.Get<global::Models.Model.CoinsAwardRules.DotaGachaResourceIncrementMigrationDescription>("coins_dota_gachas");
            int total = 0;
            foreach (global::Models.Model.CoinsAwardRules.IDotaGachaTransactionDescription tx in rule.Transactions)
            {
                if (transactionManager.Transactions.UsedTransaction.TryGetValue(tx.Id, out global::System.Collections.Generic.List<global::Assets.Core.Models.Transaction.TransactionModel> list)
                    && list.Count != 0)
                {
                    int multiplied = tx.Multiplier * list.Count;
                    if (tx.RewardsCount > 0)
                    {
                        double ratio = (double)multiplied / tx.RewardsCount;
                        if (multiplied % tx.RewardsCount != 0)
                        {
                            ratio = global::System.Math.Ceiling(ratio);
                        }

                        total += tx.Amount * (int)ratio;
                    }

                    total += tx.AdditionalAmount * multiplied;
                }
            }

            return total;
        }

        private long GetCoinsFromTransactions(
            global::Framework.Legacy.Core.Collection.IReadOnlyCollection<global::Models.Model.CoinsAwardRules.IResourceIncrementMigrationRuleDescription> migrationRules,
            global::Assets.Core.Manager.TransactionManager transactionManager)
        {
            long total = migrationRules.Get<global::Models.Model.CoinsAwardRules.ConstantResourceIncrementMigrationDescription>("coins_constant").ConstantAmount;
            global::Models.Model.CoinsAwardRules.TransactionsResourceIncrementMigrationDescription rule =
                migrationRules.Get<global::Models.Model.CoinsAwardRules.TransactionsResourceIncrementMigrationDescription>("coins_transactions");
            foreach (global::System.Collections.Generic.KeyValuePair<string, long> pair in rule.Transactions)
            {
                if (transactionManager.Transactions.UsedTransaction.TryGetValue(pair.Key, out global::System.Collections.Generic.List<global::Assets.Core.Models.Transaction.TransactionModel> list))
                {
                    total += pair.Value * list.Count;
                }
            }

            return total;
        }

        private long GetEnergyDrinksLimitFromTransactions(
            global::Framework.Legacy.Core.Collection.IReadOnlyCollection<global::Models.Model.CoinsAwardRules.IResourceIncrementMigrationRuleDescription> migrationRules,
            global::Assets.Core.Manager.TransactionManager transactionManager)
        {
            long total = migrationRules.Get<global::Models.Model.CoinsAwardRules.ConstantResourceIncrementMigrationDescription>("energy_drinks_limit_constant").ConstantAmount;
            global::Models.Model.CoinsAwardRules.TransactionsResourceIncrementMigrationDescription rule =
                migrationRules.Get<global::Models.Model.CoinsAwardRules.TransactionsResourceIncrementMigrationDescription>("energy_drinks_limit_transactions");
            foreach (global::System.Collections.Generic.KeyValuePair<string, long> pair in rule.Transactions)
            {
                if (transactionManager.Transactions.UsedTransaction.TryGetValue(pair.Key, out global::System.Collections.Generic.List<global::Assets.Core.Models.Transaction.TransactionModel> list))
                {
                    total += pair.Value * list.Count;
                }
            }

            return total;
        }

        private void Ack(global::Framework.Legacy.Core.Value.IValue value)
        {
            _manager.Player.Context.SyncModels.UserModel.Inited -= OnWhole;
            CallCompleted();
        }

        private void Fail(global::Framework.Legacy.Core.Value.IValue value)
        {
            if (value.AsString() == "validation_error")
            {
                string uidSocket = _manager.GameSessionManager.UidSocket;
                _manager.ModalDialogsManager.SystemNotificationDialog.ShowTermFormat(
                    "coins_migration_error_description",
                    15f,
                    global::Assets.Core.Game.Dialogs.NotifyType.Message,
                    uidSocket);
                return;
            }

            if (value.AsString() == "disconnected")
            {
                if (_currentAttempt > _attemptsCount)
                {
                    _manager.ModalDialogsManager.UpdateGameDialogController.Show();
                }
                else
                {
                    _manager.Player.Context.SyncModels.UserModel.Inited += OnWhole;
                }
            }
        }

        private void OnWhole(bool isFirst)
        {
            _manager.Player.Context.SyncModels.UserModel.Inited -= OnWhole;
            if (_manager.Player.Context.SyncModels.UserModel.IsResourcesMigrated)
            {
                CallCompleted();
                return;
            }

            _currentAttempt++;
            global::Models.Message.ResourcesMigrationMessage message = new global::Models.Message.ResourcesMigrationMessage(
                _coinsToSend,
                _energyDrinksToSend,
                _payload.CoinsLimit,
                _payload.EnergyDrinksLimit);
            _manager.RequestManager.BtlConnection.UdpHost.SendMessage(
                message,
                new global::LdoeClient.Callbacks.SimpleCallbacks(Ack, Fail));
        }
    }
}
