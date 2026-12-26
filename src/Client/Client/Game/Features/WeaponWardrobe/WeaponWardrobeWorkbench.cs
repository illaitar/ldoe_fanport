// PORTED_CLASS: Client.Game.Features.WeaponWardrobe.WeaponWardrobeWorkbench
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Client.Game.Features.WeaponWardrobe
{
    public class WeaponWardrobeWorkbench : global::Assets.Core.Models.Builder.Workbench.Workbench<global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeWorkbenchDescription>
    {
        private global::Assets.Core.Models.Entity.EntityContext _context;

        // PORTED_RVA: 0x511dfdc
        public WeaponWardrobeWorkbench(string guid, global::Assets.Core.Models.Entity.EntityContext context, global::Client.Game.Features.WeaponWardrobe.WeaponWardrobeWorkbenchDescription description, global::Assets.Core.Models.TsNow.ITsNow tsNow, global::System.Collections.Generic.IDictionary<string, object> initNode)
            : base(guid, context, description, tsNow, initNode)
        {
            _context = context;
        }

        // PORTED_RVA: 0x511e098
        protected override void OnCreationInit()
        {
        }

        // PORTED_RVA: 0x511e09c
        protected override async global::Framework.Legacy.Core.Awaiter.IAwaiter<bool> InnerUpdate(global::Assets.Core.Models.Entity.IEntity player, double elapsedTime)
        {
            return true;
        }

        // PORTED_RVA: 0x511e14c
        protected override void OnAttach()
        {
        }

        // PORTED_RVA: 0x511e150
        protected override void OnDetach()
        {
        }

        // PORTED_RVA: 0x511e154
        public override void Serialize(global::Assets.Core.Any.ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            SerializeWorkbench(writer);
            writer.WriteDictionaryEnd();
        }
    }
}
