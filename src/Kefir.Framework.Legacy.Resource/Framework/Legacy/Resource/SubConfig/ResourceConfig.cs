// PORTED_CLASS: Framework.Legacy.Resource.SubConfig.ResourceConfig
using Framework.Legacy.Core.Factory;
using Framework.Legacy.Ecs.Factory;
using Framework.Legacy.Ecs.Resource;
using Framework.Legacy.Resource.Expiring;
using Framework.Legacy.Resource.Limited;
using Framework.Legacy.Resource.Renewable;
using Framework.Legacy.Resource.Static;

namespace Framework.Legacy.Resource.SubConfig
{
    public class ResourceConfig : Ecs.SubConfig.SubConfig
    {
        // PORTED_RVA: 0x8903878
        // PORTED_RVA: 0x8903880
        // PORTED_RVA: 0x89038e8
        public ResourceConfig()
        {
        }

        // PORTED_RVA: 0x8902fb0
        // PORTED_RVA: 0x89038f0
        // PORTED_RVA: 0x8903abc
        // PORTED_RVA: 0x8903d8c
        // PORTED_RVA: 0x890423c
        public override void ResourceDescription(ITypedDescriptionFactory<IResourceDescription> factory)
        {
            factory.Register("static", reader => new StaticResourceDescription(
                reader.Id,
                reader.GetNode("type").AsString()));
            factory.Register("limited", reader => new LimitedResourceDescription(
                reader.Id,
                reader.GetNode("type").AsString(),
                reader.GetNode("maximum").AsLong()));
            factory.Register("renewable", reader => new RenewableResourceDescription(
                reader.Id,
                reader.GetNode("type").AsString(),
                reader.GetNode("recovery_time").AsLong(),
                reader.GetNode("recovery_step").AsLong(),
                reader.GetNode("maximum").AsLong()));
            factory.Register("expiring", reader => new ExpiringResourceDescription(
                reader.Id,
                reader.GetNode("type").AsString(),
                reader.GetNode("maximum").AsLong(),
                reader.GetNode("begin").AsLong(),
                reader.GetNode("period").AsLong()));
        }

        // PORTED_RVA: 0x8903414
        // PORTED_RVA: 0x89046ec
        // PORTED_RVA: 0x8904838
        // PORTED_RVA: 0x8904984
        // PORTED_RVA: 0x8904b80
        public override void Resource(ITypedModelFactory<IResource> factory)
        {
            factory.Register("static", args => new StaticResource(
                args.Item1,
                args.Item2,
                (IStaticResourceDescription)args.Item3));
            factory.Register("limited", args => new LimitedResource(
                args.Item1,
                args.Item2,
                (ILimitedResourceDescription)args.Item3));
            factory.Register("renewable", args => new RenewableResource(
                args.Item1,
                args.Item2,
                (IRenewableResourceDescription)args.Item3));
            factory.Register("expiring", args => new ExpiringResource(
                args.Item1,
                args.Item2,
                (IExpiringResourceDescription)args.Item3));
        }
    }
}
