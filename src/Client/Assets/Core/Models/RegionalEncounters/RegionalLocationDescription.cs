// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.RegionalLocationDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Client.Models.Randoms;
using Extensions;
using Framework.Legacy.Core.Either;
using Models.Unit;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class RegionalLocationDescription : Description.Description, IWeighted
    {
        // PORTED_RVA: 0x5e03994
        public string EventId { get; }

        // PORTED_RVA: 0x5e0399c
        public IAmount Weight { get; }

        // PORTED_RVA: 0x5e039a4
        public Descriptions<RegionalEncounterDescription> EncountersPool { get; }

        // PORTED_RVA: 0x5e039ac
        public IEither<Unit, string> OptionalEventId { get; }

        // PORTED_RVA: 0x5e039b4
        public string VisitTimerId { get; }

        // PORTED_RVA: 0x5e002e8
        // PORTED_RVA: 0x5e03b64
        public RegionalLocationDescription(string id, IDictionary<string, object> descrNode, string regionId)
            : base(id, descrNode)
        {
            EventId = descrNode.GetString("event_id", string.Empty);
            Weight = BuildTypedDescription<IAmount>(descrNode.GetValue("weight", 1f));
            EncountersPool = CreateDescriptions(descrNode.GetNode("encounters_pool"), (key, node) => new RegionalEncounterDescription(key, node, id));
            OptionalEventId = EventId.AsOptional();
            VisitTimerId = $"{regionId}_{id}_visit_timer";
        }

        // PORTED_RVA: 0x5e039c4
        public bool TryGetEncounterByLevel(int level, out RegionalEncounterDescription encounter)
        {
            foreach (RegionalEncounterDescription item in EncountersPool.Values)
            {
                if (item.LevelFrom <= level && level <= item.LevelTo)
                {
                    encounter = item;
                    return true;
                }
            }

            encounter = null;
            return false;
        }
    }
}
