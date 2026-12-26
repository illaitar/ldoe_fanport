// PORTED_CLASS: Assets.Core.Models.PlayerDrone.DroneSender
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.HybridActions;

namespace Assets.Core.Models.PlayerDrone
{
    public class DroneSender
    {
        // PORTED_RVA: 0x5ca3a7c
        public static async IAwaiter<IEither<IValue, IValue>> SetModules(Player player, Dictionary<string, object> slotsToModuleIdsMap)
        {
            Dictionary<string, object> args = new Dictionary<string, object>
            {
                { "slots", slotsToModuleIdsMap },
            };
            HybridActionContext context = new HybridActionContext(ServerHybridActionsIds.SetDroneModules, EmptyRaw.Default, args, string.Empty, string.Empty);
            (IEither<IValue, IValue> result, _) = await player.ServerCommandModel.AddAction(new InvokeServerHybridActionCommand(player, context));
            return result;
        }

        // PORTED_RVA: 0x5ca3b64
        public static async IAwaiter<IEither<IValue, IValue>> CreateModule(Player player, string moduleRecipeId)
        {
            Dictionary<string, object> args = new Dictionary<string, object>
            {
                { "server_action_id", moduleRecipeId },
            };
            InvokeSimpleServerActionCommand command = new InvokeSimpleServerActionCommand(player, args);
            (IEither<IValue, IValue> result, _) = await player.ServerCommandModel.AddAction(command);
            return result;
        }

        // PORTED_RVA: 0x5ca3c4c
        public static async IAwaiter<IEither<IValue, IValue>> CheatAddDrone(Player player)
        {
            HybridActionContext context = new HybridActionContext(ServerHybridActionsIds.CheatAddDrone, EmptyRaw.Default, EmptyRaw.Default, string.Empty, string.Empty);
            (IEither<IValue, IValue> result, _) = await player.ServerCommandModel.AddAction(new InvokeServerHybridActionCommand(player, context));
            return result.IsLeft
                ? (IEither<IValue, IValue>)new Left<IValue, IValue>(result.AsLeft)
                : new Right<IValue, IValue>(result.AsRight);
        }

        // PORTED_RVA: 0x5ca3d14
        public static async IAwaiter<IEither<IValue, IValue>> CheatAddModule(Player player, string moduleId)
        {
            Dictionary<string, object> args = new Dictionary<string, object>
            {
                { "module_id", moduleId },
            };
            HybridActionContext context = new HybridActionContext(ServerHybridActionsIds.CheatAddDroneModule, EmptyRaw.Default, args, string.Empty, string.Empty);
            (IEither<IValue, IValue> result, _) = await player.ServerCommandModel.AddAction(new InvokeServerHybridActionCommand(player, context));
            return result.IsLeft
                ? (IEither<IValue, IValue>)new Left<IValue, IValue>(result.AsLeft)
                : new Right<IValue, IValue>(result.AsRight);
        }

        // PORTED_RVA: 0x5ca3dfc
        public DroneSender()
        {
        }
    }
}
