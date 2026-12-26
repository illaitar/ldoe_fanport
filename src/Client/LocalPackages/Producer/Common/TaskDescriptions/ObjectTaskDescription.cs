// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.ObjectTaskDescription
using System.Collections.Generic;
using System.ComponentModel;
using Assets.Core.Models.Users.ObjectComponents;
using Extensions;
using LocalPackages.Producer.Common.Attributes;
using LocalPackages.Producer.Common.Descriptions;
using LocalPackages.Producer.Common.Registries.Attributes;
using LocalPackages.Producer.Common.Validation;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    [NodeCategory("Объекты")]
    [NodeDisplay("Object", "Ставит на локацию объект с логикой из графа: состояния, связь состояний с частями prefab, действия игрока и здоровье. Out идёт сразу, выход Object отдаёт id объекта: его протягивают в Object у Wait For Object и Set Object State или пишут в переменную из Blackboard Key. Пока нода работает, объект отвечает на действия и меняет состояния; когда нода остановилась, он остаётся на месте до ухода игрока, а с Cleanup On End убирается сразу. Порт действия срабатывает на каждое успешное использование, Depleted — когда кончилось здоровье", 0.88f, 0.38f, 0.62f, true, true, 2)]
    [NodeHint("◆ {addressable|выбери prefab}")]
    [NodeSearchAliases("object", "prefab", "use", "interact", "state", "объект", "префаб", "использовать", "состояние")]
    [ProducerType(typeof(IProducerTaskDescription), "object")]
    public sealed class ObjectTaskDescription : ProducerTaskDescription
    {
        public const string NodeType = "object";
        public const string StatesKey = "states";
        public const string StateKeyKey = "state_key";
        public const string DefaultStateKey = "producer_object_state";
        public const string HealthComponentKey = "object_health";
        public const string ViewComponentKey = "producer_object_view";
        public const string ActionsKey = "actions";
        public const string BindingsKey = "bindings";
        public const string UsePortPrefix = "use_";
        public const float DefaultHoldDuration = 2.5f;
        public const string DefaultHoldAnimation = "ActionUseContainer";
        public const string ViewSection = "Вид";
        public const string HealthSection = "Здоровье";

        [FlowOutput("Out", false)]
        public const string OutPort = "out";

        [FlowOutput("Depleted", true)]
        public const string DepletedPort = "depleted";

        // PORTED_RVA: 0x44ea264
        public static readonly FlowPort OutFlowPort = new FlowPort("out");
        public static readonly FlowPort DepletedFlowPort = new FlowPort("depleted");
        public static readonly FlowPort ObjectIdOutputPort = new FlowPort("object_id");

        // PORTED_RVA: 0x44e7ef8
        [FieldExclude]
        [ValueOutput("Object")]
        public string ObjectId => null;

        // PORTED_RVA: 0x44e7f00
        [FieldLabel("Prefab")]
        [FieldPlaceholder("addressable")]
        public string Addressable { get; }

        // PORTED_RVA: 0x44e7f08
        [FieldLabel("Plain GameObject")]
        public bool Wrap { get; }

        // PORTED_RVA: 0x44e7f10
        [DefaultValue("UI/Icon_Use")]
        [FieldLabel("Use Icon")]
        [FieldSection("Вид")]
        public string UseIcon { get; }

        // PORTED_RVA: 0x44e7f18
        [FieldLabel("Use Radius")]
        [FieldSection("Вид")]
        public float UseRadius { get; }

        // PORTED_RVA: 0x44e7f20
        [ContentDropdown("poi_spawn_points")]
        [FieldLabel("POI")]
        public string PoiId { get; }

        // PORTED_RVA: 0x44e7f28
        [FieldLabel(null)]
        public Vector3 Position { get; }

        // PORTED_RVA: 0x44e7f34
        [FieldLabel("Rotation Y")]
        public float Rotation { get; }

        // PORTED_RVA: 0x44e7f3c
        [FieldLabel("Cleanup On End")]
        public bool CleanupOnEnd { get; }

        // PORTED_RVA: 0x44e7f44
        [FieldLabel(null)]
        [StringList]
        public List<string> States { get; }

        // PORTED_RVA: 0x44e7f4c
        [FieldLabel("State Key")]
        [FieldPlaceholder("producer_object_state")]
        public string StateKey { get; }

        // PORTED_RVA: 0x44e7f54
        [BlackboardKey]
        [FieldLabel("Blackboard Key")]
        public string BlackboardKey { get; }

        // PORTED_RVA: 0x44e7f5c
        [FieldLabel("Health")]
        [FieldSection("Здоровье")]
        public int Health { get; }

        // PORTED_RVA: 0x44e7f64
        [FieldLabel("Health In States")]
        [FieldSection("Здоровье")]
        [StringList]
        public List<string> HealthStates { get; }

        // PORTED_RVA: 0x44e7f6c
        [FieldLabel("Depleted State")]
        [FieldPlaceholder("не менять")]
        [FieldSection("Здоровье")]
        public string DepletedState { get; }

        // PORTED_RVA: 0x44e7f74
        [DefaultValue(1.5f)]
        [FieldLabel("HP Bar Offset")]
        [FieldSection("Здоровье")]
        public float HpBarOffset { get; }

        // PORTED_RVA: 0x44e7f7c
        [FieldExclude]
        public List<ObjectActionEntry> Actions { get; }

        // PORTED_RVA: 0x44e7f84
        [FieldExclude]
        public List<ProducerObjectViewBinding> Bindings { get; }

        // PORTED_RVA: 0x44e7f8c
        [FieldExclude]
        public List<object> BindingNodes { get; }

        // PORTED_RVA: 0x44e7f94
        public ObjectTaskDescription(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Addressable = descrNode.GetString("addressable", string.Empty);
            Wrap = ParseBoolField(descrNode, "wrap", false);
            UseIcon = descrNode.GetString("use_icon", "UI/Icon_Use");
            UseRadius = ParseFloatField(descrNode, "use_radius", 0f);
            PoiId = descrNode.GetString("poi_id", string.Empty);
            Position = ParseVector3Field(descrNode, "position", default);
            Rotation = ParseFloatField(descrNode, "rotation", 0f);
            CleanupOnEnd = ParseBoolField(descrNode, "cleanup_on_end", false);
            States = descrNode.GetStringList("states");
            string stateKey = descrNode.GetString("state_key", string.Empty);
            StateKey = string.IsNullOrWhiteSpace(stateKey) ? "producer_object_state" : stateKey;
            BlackboardKey = descrNode.GetString("blackboard_key", string.Empty);
            Health = ParseIntField(descrNode, "health", 0);
            HealthStates = descrNode.GetStringList("health_states");
            DepletedState = descrNode.GetString("depleted_state", string.Empty);
            HpBarOffset = ParseFloatField(descrNode, "hp_bar_offset", 1.5f);

            Actions = new List<ObjectActionEntry>();
            IList<object> rawActions = descrNode.GetObjectList("actions") ?? new List<object>();
            for (int i = 0; i < rawActions.Count; i++)
            {
                if (rawActions[i] is IDictionary<string, object> actionData)
                {
                    Actions.Add(new ObjectActionEntry(actionData));
                }
                else
                {
                    AddParseDiagnostic(string.Format("{0}[{1}]", "actions", i), "Действие должно быть объектом");
                }
            }

            Bindings = new List<ProducerObjectViewBinding>();
            BindingNodes = new List<object>();
            IList<object> rawBindings = descrNode.GetObjectList("bindings") ?? new List<object>();
            for (int i = 0; i < rawBindings.Count; i++)
            {
                if (rawBindings[i] is IDictionary<string, object> bindingData)
                {
                    Bindings.Add(new ProducerObjectViewBinding(bindingData));
                    BindingNodes.Add(bindingData);
                }
                else
                {
                    AddParseDiagnostic(string.Format("{0}[{1}]", "bindings", i), "Привязка должна быть объектом");
                }
            }
        }

        // PORTED_RVA: 0x44e89c8
        public static string UsePortKey(string actionId)
        {
            return "use_" + (actionId ?? string.Empty).ToLowerInvariant();
        }

        // PORTED_RVA: 0x44e8a48
        public static FlowPort UseFlowPort(string actionId)
        {
            return new FlowPort(UsePortKey(actionId));
        }

        // PORTED_RVA: 0x44e8ac0
        public string GetStateName(sbyte index)
        {
            if (index >= 0 && index < States.Count)
            {
                return States[index];
            }

            return null;
        }

        // PORTED_RVA: 0x44e8b44
        public bool TryGetAction(string actionId, out ObjectActionEntry action)
        {
            foreach (ObjectActionEntry entry in Actions)
            {
                if (entry.Id == actionId)
                {
                    action = entry;
                    return true;
                }
            }

            action = null;
            return false;
        }

        // PORTED_RVA: 0x44e8cc8
        public override IReadOnlyList<ProducerFlowPortSpec> GetFlowOutputSpecs()
        {
            List<ProducerFlowPortSpec> specs = new List<ProducerFlowPortSpec>(base.GetFlowOutputSpecs());
            foreach (ObjectActionEntry action in Actions)
            {
                if (!string.IsNullOrWhiteSpace(action.Id))
                {
                    specs.Add(new ProducerFlowPortSpec(UsePortKey(action.Id), action.Id, false));
                }
            }

            return specs;
        }

        // PORTED_RVA: 0x44e8f78
        public override void Validate(IProducerNodeValidationContext context)
        {
            if (string.IsNullOrWhiteSpace(Addressable))
            {
                context.ErrorAt("object-prefab", "addressable", "У Object не задан Prefab: нечего ставить на локацию");
            }

            if (States.Count == 0)
            {
                context.ErrorAt("object-states", "states", "У Object нет состояний: первое состояние — стартовое, без него объекту не с чего начать");
            }

            if (!string.IsNullOrEmpty(BlackboardKey) && !context.IsBlackboardDeclared(BlackboardKey))
            {
                context.ErrorAt("object-blackboard-key", "blackboard_key", "Переменной '" + BlackboardKey + "' нет в блекборде графа");
            }

            if (StateKey == "object_health" || StateKey == "producer_object_view")
            {
                context.ErrorAt("object-state-key", "state_key", "State Key '" + StateKey + "' занят компонентом объекта: возьми другой ключ");
            }

            HashSet<string> validStates = new HashSet<string>();
            for (int i = 0; i < States.Count; i++)
            {
                if (string.IsNullOrWhiteSpace(States[i]) || !validStates.Add(States[i]))
                {
                    context.ErrorAt("object-states", string.Format("{0}[{1}]", "states", i), "Состояние '" + States[i] + "' пустое или повторяется");
                }
            }

            HashSet<string> actionIds = new HashSet<string>();
            for (int i = 0; i < Actions.Count; i++)
            {
                ObjectActionEntry action = Actions[i];
                string actionPath = string.Format("{0}[{1}]", "actions", i);
                if (string.IsNullOrWhiteSpace(action.Id) || !actionIds.Add(action.Id.ToLowerInvariant()))
                {
                    context.ErrorAt("object-action-id", actionPath + ".id", string.Format("Действие {0}: id пустой или повторяется", i + 1));
                }

                if (action.Mode == ObjectActionMode.Hold && action.Duration <= 0f)
                {
                    context.ErrorAt("object-action-duration", actionPath + ".duration", "Действие '" + action.Id + "': удержание должно длиться больше нуля");
                }

                foreach (string state in action.AvailableIn)
                {
                    ReportUnknownState(context, validStates, state, actionPath + ".available_in", "Действие '" + action.Id + "' доступно в");
                }

                if (!string.IsNullOrEmpty(action.ThenState))
                {
                    ReportUnknownState(context, validStates, action.ThenState, actionPath + ".then_state", "Действие '" + action.Id + "' переводит в");
                }
            }

            for (int i = 0; i < Bindings.Count; i++)
            {
                ProducerObjectViewBinding binding = Bindings[i];
                string bindingPath = string.Format("{0}[{1}]", "bindings", i);
                if ((binding.Kind == ProducerObjectBindingKind.AnimatorBool || binding.Kind == ProducerObjectBindingKind.AnimatorTrigger)
                    && string.IsNullOrWhiteSpace(binding.Param))
                {
                    context.ErrorAt("object-binding-param", bindingPath + ".param", string.Format("Привязка {0}: для Animator нужен параметр", i + 1));
                }

                foreach (string state in binding.States)
                {
                    ReportUnknownState(context, validStates, state, bindingPath + ".states", string.Format("Привязка {0} включается в", i + 1));
                }
            }

            foreach (string state in HealthStates)
            {
                ReportUnknownState(context, validStates, state, "health_states", "Здоровье работает в");
            }

            if (!string.IsNullOrEmpty(DepletedState))
            {
                ReportUnknownState(context, validStates, DepletedState, "depleted_state", "Depleted State ссылается на");
            }

            if (Health > 0 && HealthStates.Count == 0)
            {
                context.WarningAt("object-health-states", "health_states", "Здоровье задано, но ни в одном состоянии не работает: полоски не будет и Depleted не сработает");
            }
        }

        // PORTED_RVA: 0x44ea0fc
        private static void ReportUnknownState(IProducerNodeValidationContext context, HashSet<string> states, string state, string path, string prefix)
        {
            if (!states.Contains(state))
            {
                context.ErrorAt("object-unknown-state", path, prefix + " состояние '" + state + "', которого у объекта нет");
            }
        }
    }
}
