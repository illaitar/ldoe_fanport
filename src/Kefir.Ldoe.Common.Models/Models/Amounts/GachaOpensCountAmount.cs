// PORTED_CLASS: Models.Amounts.GachaOpensCountAmount
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Ecs.Collection;
using Models.Model.Gacha;
using Models.Rewards;

namespace Models.Amounts
{
    public class GachaOpensCountAmount : SyncAmount
    {
        private readonly string _gachaId;

        // PORTED_RVA: 0x8b075d8
        public GachaOpensCountAmount(IDescriptionReader reader)
            : base(reader)
        {
            _gachaId = reader.GetNode("gacha").AsString();
        }

        // PORTED_RVA: 0x8b07720
        public override float Get(IEntityContext context)
        {
            if (context.Entity.Get<ICollectionModel<IGacha>>("gachas").TryGetValue(_gachaId, out IGacha gacha))
            {
                return gacha.OpensCount;
            }
            return 0f;
        }
    }
}
