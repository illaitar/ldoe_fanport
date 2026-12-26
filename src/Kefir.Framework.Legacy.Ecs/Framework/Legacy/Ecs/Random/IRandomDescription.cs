// PORTED_CLASS: Framework.Legacy.Ecs.Random.IRandomDescription
namespace Framework.Legacy.Ecs.Random
{
    public interface IRandomDescription : global::Framework.Legacy.Core.Typed.ITyped, global::Framework.Legacy.Core.Identified.IIdentified
    {
        global::Framework.Legacy.Ecs.Seed.ISeed Seed { get; }
        double GetNext(uint shift);
    }
}
