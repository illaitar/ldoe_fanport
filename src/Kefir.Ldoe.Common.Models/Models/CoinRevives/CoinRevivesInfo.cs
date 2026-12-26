// PORTED_CLASS: Models.CoinRevives.CoinRevivesInfo
using Framework.Legacy.Core.Property;

namespace Models.CoinRevives
{
    public class CoinRevivesInfo : StringProperty
    {
        // PORTED_RVA: 0x8c3d64c
        public CoinRevivesInfo(string id)
            : base(id)
        {
        }

        // PORTED_RVA: 0x8c484c0
        public bool ContainsCompletedRevive(string guid)
        {
            return Value == guid;
        }
    }
}
