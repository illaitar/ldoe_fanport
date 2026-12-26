// PORTED_CLASS: Assets.Core.Models.QuestsNew.ContinueConditions.ContinueConditionsConverter
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.QuestsNew.View.Logics;
using Extensions;

namespace Assets.Core.Models.QuestsNew.ContinueConditions
{
    public static class ContinueConditionsConverter
    {
        // PORTED_RVA: 0x5c7e3fc
        public static IRequirement GenerateContinueRequirement(IDictionary<string, object> descrNode)
        {
            IDictionary<string, object> reqNode = descrNode.TryGetNode("continue_requirement");
            if (reqNode != null && reqNode.Count > 0)
            {
                return global::Assets.Core.Models.Description.Description.BuildTypedDescription<IRequirement>(reqNode);
            }

            IList<IDictionary<string, object>> conditions = descrNode.GetNodeList("continue_conditions");
            if (conditions != null && conditions.Count != 0)
            {
                List<IDictionary<string, object>> allRequirements = new List<IDictionary<string, object>>();
                foreach (IDictionary<string, object> condition in conditions)
                {
                    allRequirements.AddRange(condition.GetNodeList("requirements"));
                }

                IDictionary<string, object> combined;
                if (allRequirements.Count == 1)
                {
                    combined = allRequirements[0];
                }
                else
                {
                    combined = new Dictionary<string, object>
                    {
                        { "type", "and" },
                        { "requirements", allRequirements }
                    };
                }

                return global::Assets.Core.Models.Description.Description.BuildTypedDescription<IRequirement>(combined);
            }

            return global::Assets.Core.Models.Description.Description.BuildTypedDescription<IRequirement>(Consts.TrueRequirementNode);
        }

        // PORTED_RVA: 0x5c7e9e4
        public static IDictionary<string, IQuestTaskViewLogicDescription> GeneratePauseReasonsLogic(IDictionary<string, object> descrNode)
        {
            IDictionary<string, object> logicsNode = descrNode.TryGetNode("logics");
            Dictionary<string, IQuestTaskViewLogicDescription> result = new Dictionary<string, IQuestTaskViewLogicDescription>(logicsNode.Count);
            foreach (string key in logicsNode.Keys)
            {
                IDictionary<string, object> logicNode = logicsNode.GetNode(key);
                result[key] = global::Assets.Core.Models.Description.Description.BuildTypedDescription<IQuestTaskViewLogicDescription>(logicNode);
            }

            if (!result.ContainsKey("pause_reasons"))
            {
                IList<IDictionary<string, object>> conditions = descrNode.GetNodeList("continue_conditions");
                if (conditions != null && conditions.Count > 0)
                {
                    IDictionary<string, object> pauseReasonsNode = GeneratePauseReasonsNode(conditions);
                    result["pause_reasons"] = global::Assets.Core.Models.Description.Description.BuildTypedDescription<IQuestTaskViewLogicDescription>(pauseReasonsNode);
                }
            }

            return result;
        }

        // PORTED_RVA: 0x5c7ef50
        private static IDictionary<string, object> GeneratePauseReasonsNode(IList<IDictionary<string, object>> continueConditionsNodeList)
        {
            Dictionary<string, object> reasons = new Dictionary<string, object>();
            for (int i = 0; i < continueConditionsNodeList.Count; i++)
            {
                IDictionary<string, object> condition = continueConditionsNodeList[i];
                string description = condition.GetString("description", string.Empty);
                int sortOrder = condition.GetInt("sort_order", 0);
                IList<IDictionary<string, object>> requirements = condition.GetNodeList("requirements");
                IDictionary<string, object> notRequirement = CreateNotRequirementFromRequirementsList(requirements);

                Dictionary<string, object> reasonNode = new Dictionary<string, object>
                {
                    { "type", "simple" },
                    { "requirement", notRequirement },
                    { "description", description },
                    { "sort_order", sortOrder }
                };
                reasons[string.Format("condition_{0}", i)] = reasonNode;
            }

            return new Dictionary<string, object>
            {
                { "type", "pause_reasons" },
                { "reasons", reasons }
            };
        }

        // PORTED_RVA: 0x5c7f33c
        private static IDictionary<string, object> CreateNotRequirementFromRequirementsList(IList<IDictionary<string, object>> requirementsList)
        {
            if (requirementsList.Count == 1)
            {
                return new Dictionary<string, object>
                {
                    { "type", "not" },
                    { "requirement", requirementsList[0] }
                };
            }

            Dictionary<string, object> andNode = new Dictionary<string, object>
            {
                { "type", "and" },
                { "requirements", requirementsList }
            };
            return new Dictionary<string, object>
            {
                { "type", "not" },
                { "requirement", andNode }
            };
        }
    }
}
