// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ExtractorStartLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class ExtractorStartLocationActionDescription : ActionStacksPayLocationActionDescription
    {
        public string ProducerId
        {
            // PORTED_RVA: 0x45dc14c
            get;
        }

        public int WorkTime
        {
            // PORTED_RVA: 0x45dc154
            get;
        }

        public int ExtractorDifficulty
        {
            // PORTED_RVA: 0x45dc15c
            get;
        }

        // PORTED_RVA: 0x45dc164
        public ExtractorStartLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ProducerId = descrNode.GetString("producer_id", string.Empty);
            WorkTime = descrNode.GetInt("work_time");
            ExtractorDifficulty = descrNode.GetInt("extractor_difficulty");
        }
    }
}
