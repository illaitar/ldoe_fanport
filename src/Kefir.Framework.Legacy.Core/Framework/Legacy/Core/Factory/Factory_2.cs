// PORTED_CLASS: Framework.Legacy.Core.Factory.Factory`2
namespace Framework.Legacy.Core.Factory
{
    public abstract class Factory<TResult, TArgument> : IFactory<TResult, TArgument>
    {
        public abstract TResult Build(TArgument argument);
        public abstract bool TryBuild(TArgument argument, out TResult result);

        // PORTED_RVA: 0x6b75980
        protected Factory()
        {
        }
    }
}
