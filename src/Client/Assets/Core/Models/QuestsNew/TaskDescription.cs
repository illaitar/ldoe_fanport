// PORTED_CLASS: Assets.Core.Models.QuestsNew.TaskDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Gui.TaskTip;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.QuestsNew.ContinueConditions;
using Assets.Core.Models.QuestsNew.GameEventHandlers;
using Assets.Core.Models.QuestsNew.View.Logics;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.QuestsNew
{
    public class TaskDescription : Description.Description, ITaskDescription, ITypedDescription, IDescription, IIdentified, ITyped, ITaskViewDescription
    {
        private readonly IDictionary<string, IRequirement> _globalMapFocusRequirements;

        // PORTED_RVA: 0x5c5ee38
        public string Type { get; }

        // PORTED_RVA: 0x5c5ee40
        public ILabel Location { get; }

        // PORTED_RVA: 0x5c5ee48
        public IRequirement CompleteRequirement { get; }

        // PORTED_RVA: 0x5c5ee50
        public Dictionary<string, IGameEventHandlerDescription> EventsHandlers { get; }

        // PORTED_RVA: 0x5c5ee58
        public IRequirement ContinueRequirement { get; }

        // PORTED_RVA: 0x5c5ee60
        public IReward ContinueReward { get; }

        // PORTED_RVA: 0x5c5ee68
        public IReward CompleteReward { get; }

        // PORTED_RVA: 0x5c5ee70
        public bool ForceIncrement { get; }

        // PORTED_RVA: 0x5c5ee78
        public bool HasTitle { get; }

        // PORTED_RVA: 0x5c5ee80
        public bool AutoLaunchTip { get; }

        // PORTED_RVA: 0x5c5ee88
        public string Title { get; }

        // PORTED_RVA: 0x5c5ee90
        public int SortOrder { get; }

        // PORTED_RVA: 0x5c5ee98
        public HashSet<string> Locations { get; }

        // PORTED_RVA: 0x5c5eea0
        public IntPrivate CompleteAmount { get; }

        // PORTED_RVA: 0x5c5eea8
        public IDictionary<string, IQuestTaskViewLogicDescription> Logics { get; }

        // PORTED_RVA: 0x5c5eeb0
        public ITaskTipDescription Tip { get; }

        // PORTED_RVA: 0x5c5e920
        public TaskDescription(string questId, string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Type = descrNode.GetString("type", "default");
            Location = BuildTypedDescription<ILabel>(descrNode.GetValue<object>("location"));
            CompleteRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("complete_requirement"));
            EventsHandlers = CreateEventHandlers(questId, id, descrNode.GetNodeList("events_handlers"));
            ContinueRequirement = ContinueConditionsConverter.GenerateContinueRequirement(descrNode);
            ContinueReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("continue_reward"));
            CompleteReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("complete_reward"));
            ForceIncrement = descrNode.GetBool("force_increment", false);
            HasTitle = descrNode.GetBool("has_title", true);
            AutoLaunchTip = descrNode.GetBool("auto_launch_tip", false);
            Title = descrNode.GetString("title", string.Empty);
            SortOrder = descrNode.GetInt("sort_order", 0);
            Locations = descrNode.GetHashSetString("locations");
            CompleteAmount = new IntPrivate(descrNode.GetInt("complete_amount", 0));
            Logics = ContinueConditionsConverter.GeneratePauseReasonsLogic(descrNode);
            Tip = BuildTypedDescription<ITaskTipDescription>(descrNode.TryGetNode("tip"));
            _globalMapFocusRequirements = CreateGlobalMapFocusRequirements(Locations, descrNode.TryGetNode("global_map_focus_requirements"));
        }

        // PORTED_RVA: 0x5c5eeb8
        private static Dictionary<string, IGameEventHandlerDescription> CreateEventHandlers(string questId, string taskId, IList<IDictionary<string, object>> descrNode)
        {
            Dictionary<string, IGameEventHandlerDescription> result = new Dictionary<string, IGameEventHandlerDescription>(descrNode.Count);
            foreach (IDictionary<string, object> node in descrNode)
            {
                IGameEventHandlerDescription handler = FactoryManager.Factory.Build<IGameEventHandlerDescription>(node.GetString("type", string.Empty), node);
                result.Add(handler.Event, handler);
            }
            return result;
        }

        // PORTED_RVA: 0x5c5f3f0
        private static IDictionary<string, IRequirement> CreateGlobalMapFocusRequirements(HashSet<string> locations, IDictionary<string, object> node)
        {
            Dictionary<string, IRequirement> result = new Dictionary<string, IRequirement>(locations.Count);
            foreach (string location in locations)
            {
                result.Add(location, BuildTypedDescription<IRequirement>(node.TryGetNode(location)));
            }
            return result;
        }

        // PORTED_RVA: 0x5c5f5e4
        public IEnumerable<string> GetCheckedLocations(IEntity entity, IArguments arguments)
        {
            return Locations.Where(location => _globalMapFocusRequirements[location].Check(entity, arguments));
        }
    }
}
