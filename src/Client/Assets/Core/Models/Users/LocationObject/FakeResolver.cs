// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.FakeResolver
using System.Diagnostics;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Users.Reasoner;
using Core.Models.Typed;

namespace Assets.Core.Models.Users.LocationObject
{
    public sealed class FakeResolver : ILocationActionResolver, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x60752d8
        public string Id => string.Empty;

        // PORTED_RVA: 0x60752f0
        public string Type => string.Empty;

        // PORTED_RVA: 0x6075308
        public bool Check(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return false;
        }

        // PORTED_RVA: 0x6075310
        public void Resolve(BattleContext context, ILocationObject owner, ILocationObject target)
        {
        }

        // PORTED_RVA: 0x6075314
        [Conditional("LDOE_DEVELOP")]
        private void DebugLogging()
        {
        }

        // PORTED_RVA: 0x6075318
        public FakeResolver()
        {
        }
    }
}
