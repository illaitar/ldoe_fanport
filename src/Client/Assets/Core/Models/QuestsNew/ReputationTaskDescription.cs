// PORTED_CLASS: Assets.Core.Models.QuestsNew.ReputationTaskDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.QuestsNew
{
    public class ReputationTaskDescription : TaskDescription
    {
        // PORTED_RVA: 0x5c5e1fc
        public int EndLevel { get; }

        // PORTED_RVA: 0x5c5e204
        public string ReputationResource { get; }

        // PORTED_RVA: 0x5c5e20c
        public ReputationTaskDescription(string questId, string id, IDictionary<string, object> descrNode)
            : base(questId, id, InjectDefaultValues(descrNode))
        {
            EndLevel = descrNode.GetInt("end_level", 0);
            ReputationResource = descrNode.GetString("reputation_resource", string.Empty);
        }

        // PORTED_RVA: 0x5c5e2ec
        private static IDictionary<string, object> InjectDefaultValues(IDictionary<string, object> descrNode)
        {
            Dictionary<string, object> result = new Dictionary<string, object>(descrNode);
            string reputationResource = result.GetString("reputation_resource", string.Empty);
            int endLevel = result.GetInt("end_level", 0);

            if (!result.ContainsKey("complete_requirement"))
            {
                List<object> requirements = new List<object>
                {
                    new Dictionary<string, object>
                    {
                        { "type", "experience_resource_level" },
                        { "resource", reputationResource },
                        { "level", endLevel }
                    }
                };

                if (result.ContainsKey("extra_complete_requirement"))
                {
                    requirements.Add(result["extra_complete_requirement"]);
                    result.Remove("extra_complete_requirement");
                }
                else
                {
                    result["complete_requirement"] = new Dictionary<string, object>
                    {
                        { "type", "and" },
                        { "requirements", requirements }
                    };
                }
            }

            if (!result.ContainsKey("logics"))
            {
                result["logics"] = new Dictionary<string, object>();
            }

            if (result["logics"] is IDictionary<string, object> logics && !logics.ContainsKey("reputation_task_counter"))
            {
                logics["reputation_task_counter"] = new Dictionary<string, object>
                {
                    { "type", "reputation_task_counter" },
                    { "reputation_resource_id", reputationResource }
                };
            }

            return result;
        }
    }
}
