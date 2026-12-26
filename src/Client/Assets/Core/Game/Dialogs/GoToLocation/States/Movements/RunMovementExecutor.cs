// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.States.Movements.RunMovementExecutor
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;

namespace Assets.Core.Game.Dialogs.GoToLocation.States.Movements
{
    public sealed class RunMovementExecutor
    {
        private readonly GameManager _manager;
        private readonly ISyncPrice _refillPrice;

        // PORTED_RVA: 0x5019574
        public RunMovementExecutor(GameManager manager)
        {
            _manager = manager;
            _refillPrice = _manager.References.SyncPrices["refill_energy"];
        }

        // PORTED_RVA: 0x5019c8c
        public IAwaiter<Unit> TryExecuteThroughEnergyRefill(IClientCommand runCommand)
        {
            if (!_refillPrice.Check(_manager.Player))
            {
                string packId = _manager.References.ContentViews["auto_tokens_shop_pack"].Name;
                _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog(
                    "shop",
                    new Dictionary<string, object>
                    {
                        { "pack_id", packId },
                    });
                return CompletedAwaiter.Default<Unit>();
            }
            _manager.SoundManager.PlaySound("sounds/other/coin");
            int amount = (int)_refillPrice.GetAmount(_manager.Player);
            _manager.AnalyticsManager.ActionRefill(_refillPrice.Id, amount);
            return new EnergyRefillByAutoTokensExecutor(_manager, runCommand).Execute();
        }
    }
}
