// PORTED_CLASS: Assets.Core.Models.Recipe.ServerAdapter.ServerRecipeAdapter
using System.Collections.Generic;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Entity;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace Assets.Core.Models.Recipe.ServerAdapter
{
    public class ServerRecipeAdapter : IServerRecipeAdapter
    {
        // PORTED_RVA: 0x5c47580
        public async IAwaiter<IEither<IValue, IValue>> CraftOnServer(EntityContext context, string recipeId)
        {
            Dictionary<string, object> data = new Dictionary<string, object>
            {
                { "server_action_id", recipeId }
            };
            InvokeSimpleServerActionCommand command = new InvokeSimpleServerActionCommand(context.Player, data);
            return (await context.Player.ServerCommandModel.AddAction(command)).Item1;
        }

        // PORTED_RVA: 0x5c47668
        public ServerRecipeAdapter()
        {
        }
    }
}
