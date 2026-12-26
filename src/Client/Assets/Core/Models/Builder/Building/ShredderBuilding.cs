// PORTED_CLASS: Assets.Core.Models.Builder.Building.ShredderBuilding
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Entity;
using Assets.Core.Models.TsNow;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public class ShredderBuilding : FurnitureBuilding<ShredderBuildingDescription>
    {
        private readonly TotemWorkbench _workbench;

        // PORTED_RVA: 0x5ef41ac
        public TotemWorkbench Workbench => _workbench;

        // PORTED_RVA: 0x5ef41b4
        public ShredderBuilding(string id, EntityContext context, ShredderBuildingDescription description, ITsNow tsNow, IDictionary<string, object> initNode)
            : base(id, context, description, initNode)
        {
            FuelWorkbenchDescription workbenchDescr = References.Instance.Workbenches.Get<FuelWorkbenchDescription>(description.Workbench);
            _workbench = new TotemWorkbench(description.Workbench, context, workbenchDescr, context.TsNow, initNode.TryGetNode("workbench"));
            _properties.Add("workbench", _workbench);
        }

        // PORTED_RVA: 0x5ef4350
        public override void Attach()
        {
            base.Attach();
            _workbench.Attach();
            _workbench.Changed += OnWorkbenchChanged;
            _workbench.Started += OnWorkbenchStarted;
            _workbench.Stopped += OnWorkbenchStopped;
        }

        // PORTED_RVA: 0x5ef44f0
        private void OnWorkbenchStopped(IWorkbench workbench)
        {
            _innerDescription.StopWorkbenchReward.Award(this, Context.Arguments);
        }

        // PORTED_RVA: 0x5ef45b8
        private void OnWorkbenchStarted(IWorkbench workbench)
        {
            _innerDescription.StartWorkbenchReward.Award(this, Context.Arguments);
        }

        // PORTED_RVA: 0x5ef4680
        private void OnWorkbenchChanged(IWorkbench workbench)
        {
            Arguments.Arguments args = new Arguments.Arguments();
            args.AddEntity("player", Context.Player);
            args.AddDouble("ts", _workbench.GetFuelMaxTs());
            _innerDescription.Reward.Award(this, args);
        }

        // PORTED_RVA: 0x5ef47d8
        public override void Detach()
        {
            _workbench.Detach();
            _workbench.Changed -= OnWorkbenchChanged;
            _workbench.Started -= OnWorkbenchStarted;
            _workbench.Stopped -= OnWorkbenchStopped;
            base.Detach();
        }

        // PORTED_RVA: 0x5ef4978
        public override void CreationInit()
        {
            _workbench.CreationInit();
        }

        // PORTED_RVA: 0x5ef49c8
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            SerializeRotation(writer);
            writer.NextValue();
            SerializeCoords(writer);
            writer.NextValue();
            writer.WriteKeyValue("workbench", _workbench);
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5ef4c50
        public override bool CheckNothingInside()
        {
            if (!_workbench.IsEmpty())
            {
                return false;
            }
            return _innerDescription.CanRemoveInWorkingState || !_workbench.Working;
        }
    }
}
