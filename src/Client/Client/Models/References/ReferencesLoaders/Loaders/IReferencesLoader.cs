// PORTED_CLASS: Client.Models.References.ReferencesLoaders.Loaders.IReferencesLoader
namespace Client.Models.References.ReferencesLoaders.Loaders
{
    public interface IReferencesLoader
    {
        global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<string, global::System.ValueTuple<global::System.Collections.Generic.IDictionary<string, object>, global::Client.Models.References.ReferencesAssetsContainer, int>>> Load();
        global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Client.Models.References.References> CreateReferences(global::Framework.Legacy.Core.References.IReferences syncReferences, global::Assets.Core.Manager.IGameManagerContext context, global::System.Collections.Generic.IDictionary<string, object> repositories, global::Client.Models.References.ReferencesAssetsContainer container);
    }
}
