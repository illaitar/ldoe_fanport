// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.ObjectiveTaskDescription
using System;
using System.Collections.Generic;
using System.ComponentModel;
using Assets.Core.Game.Battle.Gui.TaskTip;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [GraphKinds(ProducerGraphKind.Quest)]
    [NodeCategory("Квесты")]
    [NodeDisplay("Quest Task", "Задача квеста: строка в HUD со счётчиком и стрелкой. Пока задача выполняется и не стоит на паузе, работают её ветки: проход Progress добавляет +1, проход Fail When проваливает задачу, с Fail On Leave её проваливает и уход с локации. Count задают числом или берут из группы спавна. Complete — счётчик дошёл до Count, Fail — задача провалена", 0.95f, 0.75f, 0.25f, true, true, 2)]
    [NodeHint("×{target}")]
    [NodeSearchAliases("objective", "quest task", "task", "goal", "quest", "цель", "задача", "квест")]
    [ProducerType(typeof(IProducerTaskDescription), "objective")]
    public sealed class ObjectiveTaskDescription : ProducerTaskDescription, IProducerBranchOwner
    {
        public sealed class Condition
        {
            // PORTED_RVA: 0x44ed574
            public IList<object> RequirementsRaw { get; }

            // PORTED_RVA: 0x44ed57c
            public string PauseText { get; }

            // PORTED_RVA: 0x44ed3fc
            public Condition(IList<object> requirementsRaw, string pauseText)
            {
                RequirementsRaw = requirementsRaw;
                PauseText = pauseText;
            }
        }

        public const string NodeType = "objective";
        public const string TargetKey = "target";
        public const string TargetSpawnGroupKey = "target_spawn_group";
        public const string ResetOnResumeKey = "reset_on_resume";
        public const string FailOnLeaveKey = "fail_on_leave";
        public const string LocationsKey = "locations";
        public const string ConditionsKey = "conditions";
        public const string ArrowPointsKey = "arrow_points";
        public const string ArrowSection = "Стрелка";
        private const string PointsKey = "points";
        private const string ColorIdKey = "color_id";
        private const string MinDistanceKey = "min_distance";
        private const string FalloffDistanceKey = "falloff_distance";
        public const string PauseSection = "Пауза";
        public const string HudSection = "HUD и счётчик";
        public const string RewardsSection = "Награда за выполнение";

        [FlowOutput("Complete", false)]
        public const string CompletePort = "complete";

        [FlowOutput("Fail", true)]
        public const string FailPort = "fail";

        // PORTED_RVA: 0x44ed440
        public static readonly FlowPort CompleteFlowPort = new FlowPort("complete");
        public static readonly FlowPort FailFlowPort = new FlowPort("fail");

        // PORTED_RVA: 0x44ea9d4
        [FieldLabel(null)]
        [FieldPlaceholder("ключ локализации")]
        public string Title { get; }

        // PORTED_RVA: 0x44ea9dc
        [DefaultValue(1)]
        [FieldLabel("Count")]
        public int Target { get; }

        // PORTED_RVA: 0x44ea9e4
        [FieldLabel("Count From Group")]
        [FieldNoInput]
        [FieldPlaceholder("нет — Count задан числом")]
        [FieldSection("HUD и счётчик")]
        public string TargetSpawnGroup { get; }

        // PORTED_RVA: 0x44ea9ec
        [DefaultValue(true)]
        [FieldLabel("Show Counter")]
        [FieldSection("HUD и счётчик")]
        public bool ShowCounter { get; }

        // PORTED_RVA: 0x44ea9f4
        [FieldLabel("Sort Order")]
        [FieldSection("HUD и счётчик")]
        public int SortOrder { get; }

        // PORTED_RVA: 0x44ea9fc
        [ContentDropdownList("locations")]
        [FieldLabel(null)]
        public List<string> Locations { get; }

        // PORTED_RVA: 0x44eaa04
        [FieldLabel("Wrong Location Text")]
        [FieldPlaceholder("ключ локализации")]
        public string WrongLocationText { get; }

        // PORTED_RVA: 0x44eaa0c
        [FieldLabel("Reset Count On Resume")]
        [FieldSection("Пауза")]
        public bool ResetOnResume { get; }

        // PORTED_RVA: 0x44eaa14
        [FieldLabel("Fail On Leave")]
        [FieldSection("Пауза")]
        public bool FailOnLeave { get; }

        // PORTED_RVA: 0x44eaa1c
        [DefaultValue(true)]
        [FieldLabel("Auto Launch")]
        [FieldSection("Стрелка")]
        public bool AutoLaunchTip { get; }

        // PORTED_RVA: 0x44eaa24
        [DefaultValue("default")]
        [FieldLabel("Color")]
        [FieldSection("Стрелка")]
        public string ArrowColorId { get; }

        // PORTED_RVA: 0x44eaa2c
        [DefaultValue(3)]
        [FieldLabel("Min Distance")]
        [FieldSection("Стрелка")]
        public float ArrowMinDistance { get; }

        // PORTED_RVA: 0x44eaa34
        [DefaultValue(1)]
        [FieldLabel("Falloff")]
        [FieldSection("Стрелка")]
        public float ArrowFalloffDistance { get; }

        // PORTED_RVA: 0x44eaa3c
        [FieldExclude]
        public IList<object> ArrowPointsRaw { get; }

        // PORTED_RVA: 0x44eaa44
        [FieldExclude]
        public ArrowTaskTipDescription Arrow { get; }

        // PORTED_RVA: 0x44eaa4c
        [FieldExclude]
        public IReadOnlyList<Condition> Conditions { get; }

        // PORTED_RVA: 0x44eaa54
        [FieldExclude]
        public IList<object> RewardsRaw { get; }

        // PORTED_RVA: 0x44eaa5c
        public IList<IReward> Rewards { get; }

        // PORTED_RVA: 0x44eaa64
        [FieldExclude]
        public ProducerBranchPorts BranchPorts { get; }

        // PORTED_RVA: 0x44eaa6c
        [FieldExclude]
        public bool HasProgress { get; }

        // PORTED_RVA: 0x44ebdbc
        [FieldExclude]
        public string Objective => Id;

        // PORTED_RVA: 0x44ebdc4
        [FieldExclude]
        public bool HasLocation => Locations.Count > 0;

        // PORTED_RVA: 0x44ebe14
        [FieldExclude]
        public bool HasTargetSpawnGroup => !string.IsNullOrWhiteSpace(TargetSpawnGroup);

        // PORTED_RVA: 0x44eaa74
        // PORTED_RVA: 0x44ed51c
        public ObjectiveTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Title = descrNode.GetString("title", string.Empty);
            Target = ParseIntField(descrNode, "target", 1);
            TargetSpawnGroup = descrNode.GetString("target_spawn_group", string.Empty);
            ShowCounter = ParseBoolField(descrNode, "show_counter", true);
            SortOrder = ParseIntField(descrNode, "sort_order", 0);
            Locations = descrNode.GetStringList("locations");
            WrongLocationText = descrNode.GetString("wrong_location_text", string.Empty);
            ResetOnResume = ParseBoolField(descrNode, "reset_on_resume", false);
            FailOnLeave = ParseBoolField(descrNode, "fail_on_leave", false);
            AutoLaunchTip = ParseBoolField(descrNode, "auto_launch_tip", true);
            ArrowColorId = descrNode.GetString("arrow_color_id", "default");
            ArrowMinDistance = ParseFloatField(descrNode, "arrow_min_distance", 3f);
            ArrowFalloffDistance = ParseFloatField(descrNode, "arrow_falloff_distance", 1f);
            ArrowPointsRaw = descrNode.GetObjectList("arrow_points") ?? new List<object>();
            Arrow = ArrowPointsRaw.Count > 0
                ? BuildTip(ArrowPointsRaw, ArrowColorId, ArrowMinDistance, ArrowFalloffDistance, error => AddParseDiagnostic("arrow_points", error))
                : null;
            RewardsRaw = descrNode.GetObjectList("rewards");
            Rewards = RewardTaskDescription.BuildRewards(RewardsRaw, AddParseDiagnostic);
            Conditions = ParseConditions(descrNode);
            BranchPorts = ProducerBranchPorts.ForObjective(descrNode);
            HasProgress = HasFamily("progress_");
        }

        // PORTED_RVA: 0x44ebcd4
        public override IReadOnlyList<ProducerFlowPortSpec> GetFlowOutputSpecs()
        {
            return BranchPorts.AddTo(base.GetFlowOutputSpecs());
        }

        // PORTED_RVA: 0x44ebcfc
        public static bool IsFailWhen(FlowPort port)
        {
            return ProducerBranchPorts.TryGetNumber(port.Name, "fail_when_", out _);
        }

        // PORTED_RVA: 0x44ebe34
        public int ResolveTarget(IEnumerable<IProducerTaskDescription> graphTasks)
        {
            if (!string.IsNullOrWhiteSpace(TargetSpawnGroup))
            {
                ProducerSpawnGroupPlan plan = ProducerSpawnPlan.ForGroup(graphTasks, TargetSpawnGroup);
                if (plan.Total > 0)
                {
                    return plan.Total;
                }
            }

            return Target;
        }

        // PORTED_RVA: 0x44ebe84
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(Title))
            {
                context.ErrorAt("objective-title", "title", "У задачи нет заголовка");
            }

            if (!string.IsNullOrWhiteSpace(TargetSpawnGroup))
            {
                ValidateTargetSpawnGroup(context);
            }
            else if (Target < 1)
            {
                context.ErrorAt("objective-target", "target", "Count должен быть больше нуля");
            }

            bool hasFailWhen = HasFamily("fail_when_");
            if (hasFailWhen && !context.HasConnection("fail"))
            {
                context.Error("objective-fail", "Fail When подключён, а Fail нет: проваленной задаче некуда вести поток");
            }
            else if (FailOnLeave && !context.HasConnection("fail"))
            {
                context.Error("objective-fail", "Fail On Leave включён, а Fail нет: проваленной задаче некуда вести поток");
            }
            else if (!hasFailWhen && !FailOnLeave && context.HasConnection("fail"))
            {
                context.Warning("objective-fail", "Fail подключён, а ни одного Fail When и Fail On Leave нет: задача так не провалится");
            }

            if (FailOnLeave && !HasLocation)
            {
                context.WarningAt("objective-fail-on-leave", "fail_on_leave", "Fail On Leave без Locations: уходить не с чего, задача так не провалится");
            }

            if (!HasProgress)
            {
                context.Warning("objective-progress", "Нет Progress: граф не двигает счётчик задачи");
            }

            for (int i = 0; i < Conditions.Count; i++)
            {
                if (Conditions[i].RequirementsRaw.Count == 0)
                {
                    context.ErrorAt("objective-condition", "conditions", string.Format("У условия {0} нет требований: задача на паузе, пока они не выполнены", i + 1));
                }
            }
        }

        // PORTED_RVA: 0x44eb980
        private bool HasFamily(string prefix)
        {
            foreach (ProducerBranchPort branch in BranchPorts.All)
            {
                if (ProducerBranchPorts.TryGetNumber(branch.Port.Name, prefix, out _))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x44ec818
        private void ValidateTargetSpawnGroup(IProducerNodeValidationContext context)
        {
            ProducerSpawnGroupPlan plan = ProducerSpawnPlan.ForGroup(context.Producer?.Tasks, TargetSpawnGroup);

            foreach (string nodeId in plan.BoundGroups)
            {
                context.WarningAt(
                    "objective-target-group",
                    "target_spawn_group",
                    "У '" + nodeId + "' Spawn Group привязан к переменной: в Count из группы '" + TargetSpawnGroup + "' он не входит");
            }

            if (plan.Spawners == 0)
            {
                context.ErrorAt(
                    "objective-target-group",
                    "target_spawn_group",
                    "Ни один Wave или Spawn Avatar графа не спавнит группу '" + TargetSpawnGroup + "': Count не из чего посчитать");
                return;
            }

            foreach (ProducerPlannedSpawn spawn in plan.BoundCounts)
            {
                context.ErrorAt(
                    "objective-target-group",
                    "target_spawn_group",
                    "Count берётся из группы '" + TargetSpawnGroup + "', а у '" + spawn.NodeId + "' " + spawn.CountPath + " привязан к переменной: сколько заспавнится, заранее не известно");
            }

            if (plan.BoundCounts.Count == 0 && plan.Total <= 0)
            {
                context.ErrorAt(
                    "objective-target",
                    "target_spawn_group",
                    "Спавнеры группы '" + TargetSpawnGroup + "' не спавнят никого: Count получился 0");
            }
        }

        // PORTED_RVA: 0x44eb478
        private IReadOnlyList<Condition> ParseConditions(IDictionary<string, object> descrNode)
        {
            List<Condition> result = new List<Condition>();
            foreach (object raw in RawNode.EnumerateList(descrNode.GetObjectList("conditions")))
            {
                IDictionary<string, object> map = RawNode.ToObjectMap(raw);
                if (map == null)
                {
                    continue;
                }

                IList<object> reqs = map.GetObjectList("requirements") ?? new List<object>();
                RequirementTaskDescription.BuildRequirements(reqs, AddParseDiagnostic);
                string pauseText = map.GetString("pause_text", string.Empty);
                result.Add(new Condition(reqs, pauseText));
            }

            return result;
        }

        // PORTED_RVA: 0x44eb074
        private static ArrowTaskTipDescription BuildTip(IList<object> points, string colorId, float minDistance, float falloffDistance, Action<string> reportError)
        {
            Dictionary<string, object> raw = new Dictionary<string, object>
            {
                ["type"] = "arrow",
                ["duration"] = -1f,
                ["requirement"] = new Dictionary<string, object>
                {
                    ["type"] = "and",
                    ["requirements"] = new List<object>(),
                },
                ["points"] = points,
                ["color_id"] = colorId,
                ["min_distance"] = minDistance,
                ["falloff_distance"] = falloffDistance,
            };

            try
            {
                return new ArrowTaskTipDescription(raw);
            }
            catch (Exception ex)
            {
                reportError("Не удалось собрать стрелку: " + ex.Message);
                return null;
            }
        }
    }
}
