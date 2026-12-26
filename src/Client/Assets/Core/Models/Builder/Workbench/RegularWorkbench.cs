// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.RegularWorkbench
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.TsNow;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.Builder.Workbench
{
    public class RegularWorkbench : Workbench<WorkbenchDescription>
    {
        // PORTED_RVA: 0x5e9c9b4
        public RegularWorkbench(
            string guid,
            EntityContext context,
            WorkbenchDescription description,
            ITsNow tsNow,
            IDictionary<string, object> initNode)
            : base(guid, context, description, tsNow, initNode)
        {
        }

        // PORTED_RVA: 0x5e9ca24
        protected override void OnCreationInit()
        {
        }

        // PORTED_RVA: 0x5e9ca28
        protected override async IAwaiter<bool> InnerUpdate(IEntity player, double elapsedTime)
        {
            return CheckAward() ? await MoveProgress(elapsedTime) : await Clear();
        }

        // PORTED_RVA: 0x5e9cb04
        protected override void OnAttach()
        {
        }

        // PORTED_RVA: 0x5e9cb08
        protected override void OnDetach()
        {
        }

        // PORTED_RVA: 0x5e9cb0c
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            SerializeWorkbench(writer);
            writer.WriteDictionaryEnd();
        }
    }
}
