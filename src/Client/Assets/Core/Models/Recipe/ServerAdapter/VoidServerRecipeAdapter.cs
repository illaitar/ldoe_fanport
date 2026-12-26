// PORTED_CLASS: Assets.Core.Models.Recipe.ServerAdapter.VoidServerRecipeAdapter
using Assets.Core.Models.Entity;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace Assets.Core.Models.Recipe.ServerAdapter
{
    public class VoidServerRecipeAdapter : IServerRecipeAdapter
    {
        // PORTED_RVA: 0x5c47ba0
        public static VoidServerRecipeAdapter Instance { get; } = new VoidServerRecipeAdapter();

        // PORTED_RVA: 0x5c47bf8
#pragma warning disable CS1998
        public async IAwaiter<IEither<IValue, IValue>> CraftOnServer(EntityContext context, string recipeId)
        {
            return new Right<IValue, IValue>(new StringValue("ok"));
        }
#pragma warning restore CS1998

        // PORTED_RVA: 0x5c47ca8
        public VoidServerRecipeAdapter()
        {
        }
    }
}
