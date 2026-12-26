// PORTED_CLASS: Framework.Legacy.Ecs.String.StringDescription
using Framework.Legacy.Core.Identified;

namespace Framework.Legacy.Ecs.String
{
    public class StringDescription : Identified, IStringDescription, IIdentified
    {
        // PORTED_RVA: 0x88f6114
        public static readonly StringDescription Default = new StringDescription("default", 256);
        public static readonly StringDescription Huge = new StringDescription("huge", 10000);

        private readonly int _maxLen;

        // PORTED_RVA: 0x88f610c
        public int MaxLen => _maxLen;

        // PORTED_RVA: 0x88f4f9c
        public StringDescription(string id, int maxLen)
            : base(id)
        {
            _maxLen = maxLen;
        }
    }
}
