// PORTED_CLASS: Framework.Legacy.Ecs.Factory.TypedModelFactory`1
using System;
using Framework.Legacy.Core.Factory;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Typed;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;

namespace Framework.Legacy.Ecs.Factory
{
    public class TypedModelFactory<TResult> : RegisterFactory<TResult, Tuple<string, IEntity, IIdentified>>, ITypedModelFactory<TResult>, IRegisterFactory<TResult, Tuple<string, IEntity, IIdentified>>, IFactory<TResult, Tuple<string, IEntity, IIdentified>> where TResult : class, IModel
    {
        // PORTED_RVA: 0x7cb3904
        protected override string GetType(Tuple<string, IEntity, IIdentified> argument)
        {
            return ((ITyped)argument.Item3).Type;
        }

        // PORTED_RVA: 0x7cb39f8
        public TypedModelFactory()
        {
        }
    }
}
