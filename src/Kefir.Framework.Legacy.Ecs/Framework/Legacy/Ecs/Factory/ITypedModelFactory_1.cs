// PORTED_CLASS: Framework.Legacy.Ecs.Factory.ITypedModelFactory`1
namespace Framework.Legacy.Ecs.Factory
{
    public interface ITypedModelFactory<TResult> : global::Framework.Legacy.Core.Factory.IRegisterFactory<TResult, global::System.Tuple<string, global::Framework.Legacy.Ecs.Entity.IEntity, global::Framework.Legacy.Core.Identified.IIdentified>>, global::Framework.Legacy.Core.Factory.IFactory<TResult, global::System.Tuple<string, global::Framework.Legacy.Ecs.Entity.IEntity, global::Framework.Legacy.Core.Identified.IIdentified>> where TResult : class, global::Framework.Legacy.Ecs.Model.IModel
    {
    }
}
