// PORTED_CLASS: Assets.Core.Models.NewMercenaries.MercenariesSender
using System.Collections.Generic;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.HybridActions;

namespace Assets.Core.Models.NewMercenaries
{
    public class MercenariesSender
    {
        // PORTED_RVA: 0x5cc2cd0
        public static async IAwaiter<IEither<IValue, IValue>> GetStartMercenaries(Player player)
        {
            HybridActionContext context = new HybridActionContext(ServerHybridActionsIds.GetStartMercenaries, EmptyRaw.Default, EmptyRaw.Default, "", "");
            (IEither<IValue, IValue> result, bool _) = await player.ServerCommandModel.AddAction(new InvokeServerHybridActionCommand(player, context));
            return result.IsLeft ? (IEither<IValue, IValue>)new Left<IValue, IValue>(result.AsLeft) : new Right<IValue, IValue>(result.AsRight);
        }

        // PORTED_RVA: 0x5cc2d98
        public static async IAwaiter<IEither<IValue, IValue>> UpgradeTransport(Player player, string transportId)
        {
            Dictionary<string, object> args = new Dictionary<string, object>
            {
                { "transport_id", transportId },
            };
            HybridActionContext context = new HybridActionContext(ServerHybridActionsIds.GradeUpBattlerTransport, EmptyRaw.Default, args, "", "");
            (IEither<IValue, IValue> result, bool _) = await player.ServerCommandModel.AddAction(new InvokeServerHybridActionCommand(player, context));
            return result.IsLeft ? (IEither<IValue, IValue>)new Left<IValue, IValue>(result.AsLeft) : new Right<IValue, IValue>(result.AsRight);
        }

        // PORTED_RVA: 0x5cc2e80
        public static async IAwaiter<IEither<IValue, IValue>> ClaimRegularRewards(Player player)
        {
            HybridActionContext context = new HybridActionContext(ServerHybridActionsIds.BattlerRegularAward, EmptyRaw.Default, EmptyRaw.Default, "", "");
            (IEither<IValue, IValue> result, bool _) = await player.ServerCommandModel.AddAction(new InvokeServerHybridActionCommand(player, context));
            return result.IsLeft ? (IEither<IValue, IValue>)new Left<IValue, IValue>(result.AsLeft) : new Right<IValue, IValue>(result.AsRight);
        }

        // PORTED_RVA: 0x5cc2f48
        public static async IAwaiter<IEither<IValue, IValue>> UseContract(Player player, string contractId)
        {
            Dictionary<string, object> args = new Dictionary<string, object>
            {
                { "contract", contractId },
            };
            HybridActionContext context = new HybridActionContext(ServerHybridActionsIds.ApplyMercenaryContract, EmptyRaw.Default, args, "", "");
            (IEither<IValue, IValue> result, bool _) = await player.ServerCommandModel.AddAction(new InvokeServerHybridActionCommand(player, context));
            return result.IsLeft ? (IEither<IValue, IValue>)new Left<IValue, IValue>(result.AsLeft) : new Right<IValue, IValue>(result.AsRight);
        }

        // PORTED_RVA: 0x5cc3030
        public static async IAwaiter<IEither<IValue, IValue>> ApplyTokens(Player player, string tokenId, int tokensAmount, string mercenaryId)
        {
            Dictionary<string, object> args = new Dictionary<string, object>
            {
                { "token", tokenId },
                { "mercenary", mercenaryId },
                { "amount", tokensAmount },
            };
            HybridActionContext context = new HybridActionContext(ServerHybridActionsIds.ApplyMercenaryTokens, EmptyRaw.Default, args, "", "");
            (IEither<IValue, IValue> result, bool _) = await player.ServerCommandModel.AddAction(new InvokeServerHybridActionCommand(player, context));
            return result.IsLeft ? (IEither<IValue, IValue>)new Left<IValue, IValue>(result.AsLeft) : new Right<IValue, IValue>(result.AsRight);
        }

        // PORTED_RVA: 0x5cc3140
        public static async IAwaiter<IEither<IValue, IValue>> CompleteBattlerMission(Player player, string missionId)
        {
            Dictionary<string, object> args = new Dictionary<string, object>
            {
                { "mission", missionId },
            };
            HybridActionContext context = new HybridActionContext(ServerHybridActionsIds.CompleteBattlerMission, EmptyRaw.Default, args, "", "");
            (IEither<IValue, IValue> result, bool _) = await player.ServerCommandModel.AddAction(new InvokeServerHybridActionCommand(player, context));
            return result.IsLeft ? (IEither<IValue, IValue>)new Left<IValue, IValue>(result.AsLeft) : new Right<IValue, IValue>(result.AsRight);
        }

        // PORTED_RVA: 0x5cc3228
        public static async IAwaiter<IEither<IValue, IValue>> StartBattlerMission(Player player, string missionId, string transportId, Dictionary<string, object> slots)
        {
            Dictionary<string, object> args = new Dictionary<string, object>
            {
                { "mission", missionId },
                { "transport", transportId },
                { "slots", slots },
            };
            HybridActionContext context = new HybridActionContext(ServerHybridActionsIds.StartBattlerMission, EmptyRaw.Default, args, "", "");
            (IEither<IValue, IValue> result, bool _) = await player.ServerCommandModel.AddAction(new InvokeServerHybridActionCommand(player, context));
            return result.IsLeft ? (IEither<IValue, IValue>)new Left<IValue, IValue>(result.AsLeft) : new Right<IValue, IValue>(result.AsRight);
        }

        // PORTED_RVA: 0x5cc3344
        public static async IAwaiter<IEither<IValue, IValue>> CheatAddContract(Player player, string contractId, int amount = 1)
        {
            Dictionary<string, object> args = new Dictionary<string, object>
            {
                { "contract", contractId },
                { "amount", amount },
            };
            HybridActionContext context = new HybridActionContext(ServerHybridActionsIds.CheatAddContracts, EmptyRaw.Default, args, "", "");
            (IEither<IValue, IValue> result, bool _) = await player.ServerCommandModel.AddAction(new InvokeServerHybridActionCommand(player, context));
            return result.IsLeft ? (IEither<IValue, IValue>)new Left<IValue, IValue>(result.AsLeft) : new Right<IValue, IValue>(result.AsRight);
        }

        // PORTED_RVA: 0x5cc3434
        public static async IAwaiter<IEither<IValue, IValue>> CheatAddToken(Player player, string tokenId, int tokensAmount)
        {
            Dictionary<string, object> args = new Dictionary<string, object>
            {
                { "token", tokenId },
                { "amount", tokensAmount },
            };
            HybridActionContext context = new HybridActionContext(ServerHybridActionsIds.CheatAddTokens, EmptyRaw.Default, args, "", "");
            (IEither<IValue, IValue> result, bool _) = await player.ServerCommandModel.AddAction(new InvokeServerHybridActionCommand(player, context));
            return result.IsLeft ? (IEither<IValue, IValue>)new Left<IValue, IValue>(result.AsLeft) : new Right<IValue, IValue>(result.AsRight);
        }

        // PORTED_RVA: 0x5cc3524
        public static async IAwaiter<IEither<IValue, IValue>> CheatSetTransportLevel(Player player, string transport, int levelAmount)
        {
            Dictionary<string, object> args = new Dictionary<string, object>
            {
                { "transport", transport },
                { "amount", levelAmount },
            };
            HybridActionContext context = new HybridActionContext(ServerHybridActionsIds.CheatTransportSetLevel, EmptyRaw.Default, args, "", "");
            (IEither<IValue, IValue> result, bool _) = await player.ServerCommandModel.AddAction(new InvokeServerHybridActionCommand(player, context));
            return result.IsLeft ? (IEither<IValue, IValue>)new Left<IValue, IValue>(result.AsLeft) : new Right<IValue, IValue>(result.AsRight);
        }

        // PORTED_RVA: 0x5cc3614
        public MercenariesSender()
        {
        }
    }
}
