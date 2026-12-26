// PORTED_CLASS: Models.Amounts.GachaOverallOpensCountAmount
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Ecs.Collection;
using Models.Model.Gacha;
using Models.Rewards;

namespace Models.Amounts
{
    public class GachaOverallOpensCountAmount : SyncAmount
    {
        private readonly string _gachaId;

        // PORTED_RVA: 0x8b07230
        public GachaOverallOpensCountAmount(IDescriptionReader reader)
            : base(reader)
        {
            _gachaId = reader.GetNode("gacha").AsString();
        }

        // PORTED_RVA: 0x8b07378
        public override float Get(IEntityContext context)
        {
            if (context.Entity.Get<ICollectionModel<IGacha>>("gachas").TryGetValue(_gachaId, out IGacha gacha))
            {
                return gacha.OverallOpensCount;
            }
            return 0f;
        }
    }
}
