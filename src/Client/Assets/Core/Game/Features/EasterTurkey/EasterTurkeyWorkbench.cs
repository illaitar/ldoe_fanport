// PORTED_CLASS: Assets.Core.Game.Features.EasterTurkey.EasterTurkeyWorkbench
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Features.AnimalFarm;
using Assets.Core.Models.Entity;
using Assets.Core.Models.TsNow;

namespace Assets.Core.Game.Features.EasterTurkey
{
    public sealed class EasterTurkeyWorkbench : AnimalFarmWorkbench
    {
        // PORTED_RVA: 0x4869ca0
        public new EasterTurkeyWorkbenchDescription Description => (EasterTurkeyWorkbenchDescription)_description;

        // PORTED_RVA: 0x4869e98
        public EasterTurkeyWorkbench(string guid, EntityContext context, EasterTurkeyWorkbenchDescription description, ITsNow tsNow, IDictionary<string, object> initNode)
            : base(guid, context, description, tsNow, initNode)
        {
        }
    }
}
