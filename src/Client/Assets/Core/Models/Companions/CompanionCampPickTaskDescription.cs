// PORTED_CLASS: Assets.Core.Models.Companions.CompanionCampPickTaskDescription
using System.Collections.Generic;
using System.Linq;
using Extensions;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionCampPickTaskDescription : ProducerTaskDescription
    {
        public const string TypeId = "companion_camp_pick";
        public const string ActivitiesKey = "activities";
        public const string OutPort = "out";

        private readonly Dictionary<string, CompanionCampActivityDescription> _byId = new Dictionary<string, CompanionCampActivityDescription>();

        // PORTED_RVA: 0x44ff18c
        public ProducerInput<string> TrackingKey { get; }

        // PORTED_RVA: 0x44ff198
        public ProducerInput<float> Radius { get; }

        // PORTED_RVA: 0x44ff1a4
        public List<CompanionCampActivityDescription> Activities { get; }

        // PORTED_RVA: 0x44ff1ac
        public CompanionCampPickTaskDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            TrackingKey = StringInput(descrNode, "tracking_key", "owner");
            Radius = FloatInput(descrNode, "radius", 15f);
            Activities = new List<CompanionCampActivityDescription>();
            foreach (object obj in descrNode.GetObjectList(ActivitiesKey))
            {
                if (obj is IDictionary<string, object> activityNode)
                {
                    CompanionCampActivityDescription activity = new CompanionCampActivityDescription(activityNode);
                    Activities.Add(activity);
                    if (!string.IsNullOrEmpty(activity.Id))
                    {
                        _byId.TryAdd(activity.Id, activity);
                    }
                }
                else
                {
                    AddParseDiagnostic(ActivitiesKey, "Занятие должно быть объектом");
                }
            }
        }

        // PORTED_RVA: 0x44fba08
        public bool TryGetActivity(string id, out CompanionCampActivityDescription activity)
        {
            activity = null;
            if (string.IsNullOrEmpty(id))
            {
                return false;
            }
            return _byId.TryGetValue(id, out activity);
        }

        // PORTED_RVA: 0x44fbbbc
        public static void ValidateIsInGraph(IProducerNodeValidationContext context, string nodeName)
        {
            if (context.Producer?.Tasks?.Any(task => task is CompanionCampPickTaskDescription) != true)
            {
                context.Error("camp-activities", nodeName + " берёт занятия у Camp Pick Activity, а её в графе нет");
            }
        }

        // PORTED_RVA: 0x44ff760
        public override bool TryGetIsInstantForValidation(out bool isInstant)
        {
            isInstant = true;
            return true;
        }

        // PORTED_RVA: 0x44ff770
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(TrackingKey.FallbackValue) && !context.HasRootInputBinding("tracking_key"))
            {
                context.ErrorAt("camp-pick-tracking-key", "tracking_key", "Camp Pick Activity нужен Tracking Key компаньона: от него проверяется, дойдёт ли он до мебели");
            }
            ProducerTrackingKeys.ValidateRead(context, "tracking_key", TrackingKey.FallbackValue, true);

            if (Radius.FallbackValue <= 0f && !context.HasRootInputBinding("radius"))
            {
                context.ErrorAt("camp-pick-radius", "radius", "Радиус поиска мебели должен быть больше нуля");
            }

            if (!context.IsBlackboardDeclared(CompanionBlackboard.CampActivityKey))
            {
                context.Error("camp-pick-activity-key", "Camp Pick Activity пишет выбранное занятие в 'activity': объяви эту переменную в blackboard");
            }
            if (!context.IsBlackboardDeclared(CompanionBlackboard.CampCenterKey))
            {
                context.Error("camp-pick-center-key", "Camp Pick Activity ищет мебель от 'camp_center': объяви эту переменную в blackboard");
            }

            if (Activities.Count == 0)
            {
                context.ErrorAt("camp-pick-empty", ActivitiesKey, "Добавь занятия для выбора");
                return;
            }

            HashSet<string> ids = new HashSet<string>();
            for (int i = 0; i < Activities.Count; i++)
            {
                CompanionCampActivityDescription activity = Activities[i];
                string path = string.Format("{0}[{1}]", ActivitiesKey, i);
                activity.Validate(context, path);
                if (!string.IsNullOrWhiteSpace(activity.Id) && !ids.Add(activity.Id))
                {
                    context.ErrorAt("camp-activity-id", path, "Id занятия '" + activity.Id + "' повторяется");
                }
            }

            ValidateGraph(context);
        }

        // PORTED_RVA: 0x44fffbc
        private void ValidateGraph(IProducerNodeValidationContext context)
        {
            IList<IProducerTaskDescription> tasks = context.Producer?.Tasks;
            if (tasks == null)
            {
                return;
            }

            HashSet<string> cased = new HashSet<string>();
            bool hasInteract = false;
            bool hasReader = false;
            foreach (IProducerTaskDescription task in tasks)
            {
                if (task is CompanionCampPickTaskDescription && task.Id != Id)
                {
                    context.Error("camp-pick-single", "В графе вторая нода Camp Pick Activity '" + task.Id + "': обе пишут activity, оставь одну");
                }
                if (task is CompanionCampInteractTaskDescription)
                {
                    hasInteract = true;
                }
                if (task is CompanionCampActivityTaskDescription)
                {
                    hasReader = true;
                }
                if (task is SelectorTaskDescription selector)
                {
                    foreach (SelectorCase selectorCase in selector.cases)
                    {
                        if (selectorCase.Key == CompanionBlackboard.CampActivityKey && selectorCase.Value is string value && !string.IsNullOrEmpty(value))
                        {
                            cased.Add(value);
                        }
                    }
                }
            }

            for (int i = 0; i < Activities.Count; i++)
            {
                CompanionCampActivityDescription activity = Activities[i];
                string path = string.Format("{0}[{1}]", ActivitiesKey, i);
                if (activity.NeedsTarget)
                {
                    if (cased.Contains(activity.Id))
                    {
                        context.ErrorAt("camp-activity-case", path, "У занятия '" + activity.Id + "' есть мебель, а граф ведёт его своим кейсом activity = " + activity.Id + ": Camp Interact его не получит");
                    }
                }
                else
                {
                    if (!cased.Contains(activity.Id))
                    {
                        context.ErrorAt("camp-activity-case", path, "Занятие '" + activity.Id + "' без мебели, а в графе нет кейса activity = " + activity.Id + ": без своей ветки компаньон выберет его и сразу бросит");
                    }
                }
            }

            if (!hasInteract && Activities.Any(activity => activity.NeedsTarget))
            {
                context.Error("camp-pick-interact", "Есть занятия с мебелью, а Camp Interact в графе нет: такие занятия никто не исполняет");
            }
            if (!hasReader && Activities.Any(activity => !activity.NeedsTarget))
            {
                context.Error("camp-pick-reader", "Ветки занятий без мебели берут длительность и анимацию из Current Camp Activity, а её в графе нет");
            }
            if (!Activities.Any(activity => !activity.NeedsTarget && activity.Weight > 0f))
            {
                context.ErrorAt("camp-pick-fallback", ActivitiesKey, "Нет занятия без мебели с весом больше нуля: на базе без нужной мебели компаньону будет нечего выбрать");
            }
        }
    }
}
