// PORTED_CLASS: Framework.Legacy.Ecs.SubConfig.BaseEcsConfig
using Framework.Legacy.Core.Decoder;
using Framework.Legacy.Core.Encoder;
using Framework.Legacy.Core.Factories;
using Framework.Legacy.Core.Factory;
using Framework.Legacy.Core.Format;
using Framework.Legacy.Ecs.Factory;
using Framework.Legacy.Ecs.Random;
using Framework.Legacy.Ecs.Seed;
using Framework.Legacy.Ecs.Strategy;
using Framework.Legacy.Ecs.String;

namespace Framework.Legacy.Ecs.SubConfig
{
    public class BaseEcsConfig : SubConfig
    {
        // PORTED_RVA: 0x88f4a58
        public BaseEcsConfig()
        {
        }

        // PORTED_RVA: 0x88f3c74
        // PORTED_RVA: 0x88f4a68
        // PORTED_RVA: 0x88f4ad0
        // PORTED_RVA: 0x88f4ad8
        // PORTED_RVA: 0x88f4dd8
        // PORTED_RVA: 0x88f4fc4
        // PORTED_RVA: 0x88f5140
        public override void Factory(IRegisterFactories factories)
        {
            factories.Register(new DescriptionFactory<IFormat>(reader => new Format(reader.Id, reader.GetNode("decoder").Build<IDecoder>(), reader.GetNode("encoder").Build<IEncoder>())));
            factories.Register(new DescriptionFactory<IStringDescription>(reader => new StringDescription(reader.Id, reader.GetNode("max_len").AsInt())));
            factories.Register(new DescribedModelFactory<IRandom>(args => new Random.Random(args.Item1, args.Item2, (IRandomDescription)args.Item3)));
            factories.Register(new DescribedModelFactory<IString>(args => new String.String(args.Item1, args.Item2, (IStringDescription)args.Item3)));
        }

        // PORTED_RVA: 0x88f4228
        // PORTED_RVA: 0x88f5334
        // PORTED_RVA: 0x88f5390
        // PORTED_RVA: 0x88f53e4
        // PORTED_RVA: 0x88f5440
        // PORTED_RVA: 0x88f5628
        public override void Strategy(ITypedDescriptionFactory<IStrategy> factory)
        {
            factory.Register("", reader => new EmptyStrategy());
            factory.Register("empty", reader => new EmptyStrategy());
            factory.Register("all", reader => new AllKeysStrategy());
            factory.Register("keys", reader => new KeysStrategy(reader.GetNode("keys").AsStringList()));
            factory.Register("definition", reader => new DefinitionStrategy(reader.TryGetNode("definitions").BuildDictionary<IStrategy>()));
        }

        // PORTED_RVA: 0x88f4788
        // PORTED_RVA: 0x88f57e8
        public override void Seed(ITypedDescriptionFactory<ISeed> factory)
        {
            factory.Register("random", reader => new RandomSeed(reader.GetNode("min").AsInt(), reader.GetNode("max").AsInt()));
        }

        // PORTED_RVA: 0x88f48f0
        // PORTED_RVA: 0x88f5ab0
        public override void RandomDescription(ITypedDescriptionFactory<IRandomDescription> factory)
        {
            factory.Register("sin", reader => new SinRandomDescription(reader.Id, reader.GetNode("type").AsString(), reader.GetNode("seed").AsItem<ISeed>("seeds")));
        }
    }
}
