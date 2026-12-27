// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Models.TrophyRoadSender
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace Assets.Core.Game.Dialogs.TrophyRoad.Models
{
    public class TrophyRoadSender
    {
        // PORTED_RVA: 0x4e0d094
        public static async IAwaiter<IEither<IValue, IValue>> ClaimReward(Player player, string actionId)
        {
            Dictionary<string, object> args = new Dictionary<string, object>
            {
                { "server_action_id", actionId },
            };
            InvokeSimpleServerActionCommand command = new InvokeSimpleServerActionCommand(player, args);
            (IEither<IValue, IValue> result, bool _) = await player.ServerCommandModel.AddAction(command);
            return result.IsLeft
                ? (IEither<IValue, IValue>)new Left<IValue, IValue>(result.AsLeft)
                : new Right<IValue, IValue>(result.AsRight);
        }

        // PORTED_RVA: 0x4e0d17c
        public TrophyRoadSender()
        {
        }
    }
}
