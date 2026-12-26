// PORTED_CLASS: Assets.Core.Models.Resources.StatsBehaviours
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Model;
using Assets.Core.Models.Resources.Description;
using Assets.Core.Models.SerializableModels;
using Client.Models.Resources.Behaviour;
using Extensions;

namespace Assets.Core.Models.Resources
{
    public sealed class StatsBehaviours : IModel, ISerializableObject
    {
        private readonly Dictionary<string, List<IStatBehaviour>> _statsBehaviours = new Dictionary<string, List<IStatBehaviour>>();
        private readonly Arguments.Arguments _arguments = new Arguments.Arguments();

        // PORTED_RVA: 0x5c345b0
        public bool IsSerializable => false;

        // PORTED_RVA: 0x5c345b8
        public StatsBehaviours(IResourceCollection stats, IDictionary<string, List<IStatBehaviourDescription>> overrideStatBehaviourDescriptions, IDictionary<string, object> initNode)
        {
            HashSet<string> overriden = BuildOverrideStats(stats, overrideStatBehaviourDescriptions, initNode);
            BuildResourceOwnBehaviours(stats, overriden, initNode);
        }

        // PORTED_RVA: 0x5c35174
        public void Update(double deltaTime)
        {
            foreach (List<IStatBehaviour> behaviours in _statsBehaviours.Values)
            {
                for (int i = 0; i < behaviours.Count; i++)
                {
                    behaviours[i].Update(deltaTime);
                }
            }
        }

        // PORTED_RVA: 0x5c353c0
        public void TrySetOwnerArgument(CharacterModel owner)
        {
            _arguments.Clear();
            if (owner != null)
            {
                _arguments.Set("owner", owner);
            }
        }

        // PORTED_RVA: 0x5c346bc
        private HashSet<string> BuildOverrideStats(IResourceCollection stats, IDictionary<string, List<IStatBehaviourDescription>> overrideStatBehaviourDescriptions, IDictionary<string, object> initNode)
        {
            HashSet<string> overriden = new HashSet<string>();
            foreach (KeyValuePair<string, List<IStatBehaviourDescription>> pair in overrideStatBehaviourDescriptions)
            {
                if (stats.TryGetValue(pair.Key, out IResource resource))
                {
                    IDictionary<string, object> node = initNode.TryGetNode(pair.Key);
                    _statsBehaviours[pair.Key] = pair.Value
                        .Select(description => description.BuildBehaviour(resource, node.TryGetNode(description.Id), _arguments))
                        .ToList();
                    overriden.Add(pair.Key);
                }
            }
            return overriden;
        }

        // PORTED_RVA: 0x5c34be4
        private void BuildResourceOwnBehaviours(IResourceCollection stats, ICollection<string> overridenBehaviours, IDictionary<string, object> initNode)
        {
            foreach (KeyValuePair<string, IResource> pair in stats)
            {
                if (!overridenBehaviours.Contains(pair.Key))
                {
                    IDictionary<string, object> node = initNode.TryGetNode(pair.Key);
                    List<IStatBehaviour> list = pair.Value
                        .GetDescription<ResourceDescription>()
                        .Behaviours
                        .Select(description => description.BuildBehaviour(pair.Value, node.TryGetNode(description.Id), _arguments))
                        .ToList();
                    if (list.Count > 0)
                    {
                        _statsBehaviours[pair.Key] = list;
                    }
                }
            }
        }

        // PORTED_RVA: 0x6864efc
        public T FindBehaviour<T>(string resourceId) where T : class, IStatBehaviour
        {
            if (_statsBehaviours.TryGetValue(resourceId, out List<IStatBehaviour> behaviours))
            {
                foreach (IStatBehaviour behaviour in behaviours)
                {
                    if (behaviour is T typedBehaviour)
                    {
                        return typedBehaviour;
                    }
                }
            }
            return null;
        }

        // PORTED_RVA: 0x5c35484
        public void Serialize(ISerializeWriter writer)
        {
            throw new NotImplementedException();
        }
    }
}
