// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.TotemWorkbench
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.TsNow;
using Extensions;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.Builder.Workbench
{
    public class TotemWorkbench : FuelWorkbench
    {
        private double _workingTime;

        // PORTED_RVA: 0x5ea48a0
        public double WorkingTime => _workingTime;

        // PORTED_RVA: 0x5ea4500
        public TotemWorkbench(
            string id,
            EntityContext context,
            FuelWorkbenchDescription description,
            ITsNow tsNow,
            IDictionary<string, object> initNode)
            : base(id, context, description, tsNow, initNode)
        {
            _workingTime = initNode.GetDouble("working_time");
        }

        // PORTED_RVA: 0x5ea45a4
        protected override async IAwaiter<bool> InnerUpdate(IEntity player, double elapsedTime)
        {
            if (Working)
            {
                _workingTime += elapsedTime;
            }

            return await base.InnerUpdate(player, elapsedTime);
        }

        // PORTED_RVA: 0x5ea469c
        public override double GetStopTs()
        {
            return GetFuelTs() + LastUpdateTs + _fuelProgress;
        }

        // PORTED_RVA: 0x5ea46a4
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            SerializeFuelWorkbench(writer);
            writer.NextValue();
            writer.Write("working_time", _workingTime);
            writer.WriteDictionaryEnd();
        }
    }
}
