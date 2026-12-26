// PORTED_CLASS: LocalPackages.Producer.Tasks.ProducerObjectDescriptions
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.LocationObject.View;
using Assets.Core.Models.Users.LocationObjectChecker;
using Assets.Core.Models.Users.ObjectComponents;
using Client.Models.References;
using LocalPackages.Producer.Common.TaskDescriptions;

namespace LocalPackages.Producer.Tasks
{
    internal static class ProducerObjectDescriptions
    {
        public const string UsePointAddressable = "prefab_LocationObject_UsePoint";
        public const string InteractionId = "producer_interaction";
        public const string InstantActionId = "producer_interaction_instant";
        private const string LyingType = "lying";
        private const string HoldActionType = "process_proxy";
        private const string InstantActionType = "reward";
        private const string UseDistanceCheckerId = "building_distance";

        private static readonly Dictionary<string, HashSet<string>> ObjectIdsByNode = new Dictionary<string, HashSet<string>>();
        private static readonly HashSet<string> NoObjectIds = new HashSet<string>();

        // PORTED_RVA: 0x47a4c10
        public static void RegisterInteraction(References references)
        {
            if (!references.LocationActionResolversDescriptions.ContainsKey(InteractionId))
            {
                Dictionary<string, object> resolverNode = new Dictionary<string, object>
                {
                    ["type"] = InteractionId,
                    ["checkers"] = new List<object> { UseDistanceCheckerId, InteractionId }
                };
                references.LocationActionResolversDescriptions[InteractionId] =
                    FactoryManager.Factory.Build<ILocationActionResolver>(
                        InteractionId,
                        new object[] { InteractionId, resolverNode });
            }

            if (!references.LocationObjectCheckers.ContainsKey(InteractionId))
            {
                Dictionary<string, object> checkerNode = new Dictionary<string, object>
                {
                    ["type"] = InteractionId
                };
                references.LocationObjectCheckers[InteractionId] =
                    FactoryManager.Factory.Build<ILocationObjectChecker>(
                        InteractionId,
                        new object[] { InteractionId, checkerNode });
            }

            if (!references.LocationActions.ContainsKey(InstantActionId))
            {
                Dictionary<string, object> rewardNode = new Dictionary<string, object>
                {
                    ["type"] = "empty"
                };
                Dictionary<string, object> actionNode = new Dictionary<string, object>
                {
                    ["type"] = InstantActionType,
                    ["reward"] = rewardNode,
                    ["is_simple"] = true,
                    ["create_view"] = false
                };
                references.LocationActions[InstantActionId] =
                    FactoryManager.Factory.Build<LocationActionDescriptionBase>(
                        InstantActionType,
                        new object[] { InstantActionId, actionNode });
            }
        }

        // PORTED_RVA: 0x479e590
        public static string Register(References references, string producerId, ObjectTaskDescription description)
        {
            RegisterInteraction(references);

            string objectId = "producer_object." + producerId + "." + description.Id;
            if (!ObjectIdsByNode.TryGetValue(description.Id, out HashSet<string> ids))
            {
                ids = new HashSet<string>();
                ObjectIdsByNode[description.Id] = ids;
            }
            ids.Add(objectId);

            Dictionary<string, object> components = new Dictionary<string, object>();

            string stateComponentId = objectId + ".state";
            Dictionary<string, object> stateNode = new Dictionary<string, object>
            {
                ["type"] = "location_sbyte",
                ["item_id"] = description.StateKey,
                ["amount"] = 0,
                ["create_controller"] = false
            };
            AddComponent(references, stateComponentId, stateNode);
            components[description.StateKey] = stateComponentId;

            string viewComponentId = objectId + ".view";
            Dictionary<string, object> viewCompNode = new Dictionary<string, object>
            {
                ["type"] = "producer_object_view",
                ["state_component_id"] = description.StateKey,
                ["visual_addressable"] = description.Wrap ? description.Addressable : string.Empty,
                ["states"] = new List<object>(description.States),
                ["bindings"] = description.BindingNodes
            };
            AddComponent(references, viewComponentId, viewCompNode);
            components["producer_object_view"] = viewComponentId;

            if (description.Health > 0)
            {
                string healthComponentId = objectId + ".health";
                Dictionary<string, object> healthNode = new Dictionary<string, object>
                {
                    ["type"] = "object_health",
                    ["item_id"] = "health",
                    ["amount"] = description.Health,
                    ["start_amount"] = 0,
                    ["show_hp_bar"] = true,
                    ["hp_bar_offset"] = description.HpBarOffset
                };
                AddComponent(references, healthComponentId, healthNode);
                components["object_health"] = healthComponentId;
            }

            if (description.Actions != null)
            {
                foreach (ObjectActionEntry action in description.Actions)
                {
                    if (action.Mode == ObjectActionMode.Hold)
                    {
                        RegisterHoldAction(
                            references,
                            ActionDescriptionId(objectId, action),
                            action.Duration,
                            action.AnimationId,
                            action.Sound);
                    }
                }
            }

            Dictionary<string, object> descNode = new Dictionary<string, object>
            {
                ["type"] = LyingType,
                ["use"] = new List<object> { "move_to_bounds_path", InteractionId },
                ["use_select_checkers"] = new List<object> { InteractionId },
                ["components"] = components
            };
            references.LocationObjectDescriptions[objectId] =
                FactoryManager.Factory.Build<LocationObjectDescription>(
                    LyingType,
                    new object[] { objectId, descNode });

            Dictionary<string, object> viewNode = new Dictionary<string, object>
            {
                ["type"] = LyingType,
                ["addressable"] = description.Wrap ? UsePointAddressable : description.Addressable,
                ["use_icon"] = description.UseIcon
            };
            if (description.UseRadius > 0f)
            {
                viewNode["use_radius"] = description.UseRadius;
            }

            references.LocationObjectsViews[objectId] =
                FactoryManager.Factory.Build<LocationObjectViewDescription>(
                    LyingType,
                    new object[] { objectId, viewNode });

            return objectId;
        }

        // PORTED_RVA: 0x47ab294
        public static HashSet<string> ObjectIdsFor(string nodeId)
        {
            return nodeId != null && ObjectIdsByNode.TryGetValue(nodeId, out HashSet<string> ids)
                ? ids
                : NoObjectIds;
        }

        // PORTED_RVA: 0x47a03f4
        public static string ActionDescriptionId(string objectId, ObjectActionEntry action)
        {
            return action.Mode == ObjectActionMode.Hold
                ? objectId + "." + action.Id
                : InstantActionId;
        }

        // PORTED_RVA: 0x47ab0b4
        private static string AddComponent(References references, string id, Dictionary<string, object> node)
        {
            references.LocationObjectComponents[id] =
                FactoryManager.Factory.Build<IObjectComponentDescription>(
                    (string)node["type"],
                    new object[] { id, node });
            return id;
        }

        // PORTED_RVA: 0x47a5388
        public static string RegisterHoldAction(References references, string id, float duration, string animationId, string sound)
        {
            Dictionary<string, object> actionNode = new Dictionary<string, object>
            {
                ["type"] = HoldActionType,
                ["proxy_location_action_id"] = string.Empty,
                ["duration"] = duration
            };
            references.LocationActions[id] =
                FactoryManager.Factory.Build<LocationActionDescriptionBase>(
                    HoldActionType,
                    new object[] { id, actionNode });

            Dictionary<string, object> viewNode = new Dictionary<string, object>
            {
                ["type"] = HoldActionType,
                ["bar_scale"] = 0.8f,
                ["stop_action_stance"] = true,
                ["animation_id"] = animationId
            };
            if (!string.IsNullOrEmpty(sound))
            {
                viewNode["bar_sounds"] = new List<object> { sound };
            }

            references.LocationActionsView[id] =
                FactoryManager.Factory.Build<LocationActionViewDescriptionBase>(
                    HoldActionType,
                    new object[] { id, viewNode });

            return id;
        }
    }
}
