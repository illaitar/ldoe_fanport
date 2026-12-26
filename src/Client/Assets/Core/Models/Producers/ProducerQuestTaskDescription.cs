// PORTED_CLASS: Assets.Core.Models.Producers.ProducerQuestTaskDescription
using System.Collections.Generic;
using Assets.Core.Game.Battle.Gui.TaskTip;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.QuestsNew.View.Logics;
using Extensions;
using LocalPackages.Producer.Common.TaskDescriptions;

namespace Assets.Core.Models.Producers
{
    public sealed class ProducerQuestTaskDescription : ITaskViewDescription, IIdentified
    {
        private const string TaskCounterLogic = "task_counter";

        // PORTED_RVA: 0x5c853f8
        public string Id => Objective.Id;

        // PORTED_RVA: 0x5c8b5b0
        public ObjectiveTaskDescription Objective { get; }

        // PORTED_RVA: 0x5c8b5b8
        public bool HasTitle => true;

        // PORTED_RVA: 0x5c8b5c0
        public bool AutoLaunchTip => Objective.AutoLaunchTip;

        // PORTED_RVA: 0x5c8b5d8
        public string Title => Objective.Title;

        // PORTED_RVA: 0x5c8b5f0
        public int SortOrder => Objective.SortOrder;

        // PORTED_RVA: 0x5c8b608
        public int Target { get; }

        // PORTED_RVA: 0x5c8b610
        public HashSet<string> Locations { get; }

        // PORTED_RVA: 0x5c8b618
        public IntPrivate CompleteAmount { get; }

        // PORTED_RVA: 0x5c8b620
        public IDictionary<string, IQuestTaskViewLogicDescription> Logics { get; }

        // PORTED_RVA: 0x5c8b628
        public ITaskTipDescription Tip { get; }

        // PORTED_RVA: 0x5c8b630
        public IDictionary<string, object> ContinueRequirement { get; }

        // PORTED_RVA: 0x5c897dc
        public ProducerQuestTaskDescription(ObjectiveTaskDescription objective, int target, ITaskTipDescription tip)
            : this(objective, target, tip, BuildLocations(objective), BuildLogics(objective, target), BuildContinueRequirement(objective))
        {
        }

        // PORTED_RVA: 0x5c8bf1c
        private ProducerQuestTaskDescription(ObjectiveTaskDescription objective, int target, ITaskTipDescription tip, HashSet<string> locations, IDictionary<string, IQuestTaskViewLogicDescription> logics, IDictionary<string, object> continueRequirement)
        {
            Objective = objective;
            Target = target;
            Tip = tip;
            Locations = locations;
            Logics = logics;
            ContinueRequirement = continueRequirement;
            CompleteAmount = new IntPrivate(target);
        }

        // PORTED_RVA: 0x5c8a36c
        public ProducerQuestTaskDescription WithTip(ITaskTipDescription tip)
        {
            return new ProducerQuestTaskDescription(Objective, Target, tip, Locations, Logics, ContinueRequirement);
        }

        // PORTED_RVA: 0x5c8c010
        public IEnumerable<string> GetCheckedLocations(IEntity entity, IArguments arguments)
        {
            return Locations;
        }

        // PORTED_RVA: 0x5c8c018
        private static IDictionary<string, object> OnLocationRequirement(IReadOnlyList<string> locations)
        {
            List<object> locationReqs = new List<object>();
            foreach (string location in locations)
            {
                locationReqs.Add(new Dictionary<string, object>
                {
                    ["type"] = "current_location",
                    ["location"] = location,
                });
            }

            List<object> andReqs = new List<object>
            {
                new Dictionary<string, object>
                {
                    ["type"] = "inside_location",
                },
                new Dictionary<string, object>
                {
                    ["type"] = "or",
                    ["requirements"] = locationReqs,
                },
            };
            return And(andReqs);
        }

        // PORTED_RVA: 0x5c8b638
        private static HashSet<string> BuildLocations(ObjectiveTaskDescription objective)
        {
            return new HashSet<string>(objective.Locations);
        }

        // PORTED_RVA: 0x5c8b6b4
        private static IDictionary<string, IQuestTaskViewLogicDescription> BuildLogics(ObjectiveTaskDescription objective, int target)
        {
            Dictionary<string, IQuestTaskViewLogicDescription> logics = new Dictionary<string, IQuestTaskViewLogicDescription>();
            if (target > 1 && objective.ShowCounter)
            {
                Dictionary<string, object> counterNode = new Dictionary<string, object>
                {
                    ["type"] = TaskCounterLogic,
                    ["max_counter_value"] = target,
                };
                logics[TaskCounterLogic] = Logic(counterNode);
            }

            Dictionary<string, object> reasons = new Dictionary<string, object>();
            if (objective.HasLocation && !string.IsNullOrWhiteSpace(objective.WrongLocationText))
            {
                reasons["wrong_location"] = PauseReason(OnLocationRequirement(objective.Locations), objective.WrongLocationText, 0);
            }

            for (int i = 0; i < objective.Conditions.Count; i++)
            {
                ObjectiveTaskDescription.Condition condition = objective.Conditions[i];
                if (!string.IsNullOrWhiteSpace(condition.PauseText))
                {
                    string key = string.Format("condition_{0}", i + 1);
                    reasons[key] = PauseReason(And(condition.RequirementsRaw), condition.PauseText, i + 1);
                }
            }

            if (reasons.Count > 0)
            {
                Dictionary<string, object> pauseNode = new Dictionary<string, object>
                {
                    ["type"] = "pause_reasons",
                    ["reasons"] = reasons,
                };
                logics["pause_reasons"] = Logic(pauseNode);
            }

            return logics;
        }

        // PORTED_RVA: 0x5c8bb3c
        private static IDictionary<string, object> BuildContinueRequirement(ObjectiveTaskDescription objective)
        {
            List<object> reqs = new List<object>();
            if (objective.HasLocation)
            {
                reqs.Add(OnLocationRequirement(objective.Locations));
            }

            foreach (ObjectiveTaskDescription.Condition condition in objective.Conditions)
            {
                reqs.AddRange(condition.RequirementsRaw);
            }

            return reqs.Count > 0 ? And(reqs) : null;
        }

        // PORTED_RVA: 0x5c8c724
        private static IDictionary<string, object> PauseReason(IDictionary<string, object> continueRequirement, string text, int sortOrder)
        {
            return new Dictionary<string, object>
            {
                ["type"] = "simple",
                ["requirement"] = new Dictionary<string, object>
                {
                    ["type"] = "not",
                    ["requirement"] = continueRequirement,
                },
                ["description"] = text,
                ["sort_order"] = sortOrder,
            };
        }

        // PORTED_RVA: 0x5c8c5e8
        private static IDictionary<string, object> And(IList<object> requirements)
        {
            return new Dictionary<string, object>
            {
                ["type"] = "and",
                ["requirements"] = requirements,
            };
        }

        // PORTED_RVA: 0x5c8c6dc
        private static IQuestTaskViewLogicDescription Logic(IDictionary<string, object> node)
        {
            return Description.Description.BuildTypedDescription<IQuestTaskViewLogicDescription>(node);
        }
    }
}
