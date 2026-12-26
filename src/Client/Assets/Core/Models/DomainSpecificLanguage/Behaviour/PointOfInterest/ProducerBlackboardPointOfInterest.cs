// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.ProducerBlackboardPointOfInterest
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Extensions;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class ProducerBlackboardPointOfInterest : PointOfInterest
    {
        private readonly string _producerId;
        private readonly string _key;

        // PORTED_RVA: 0x46b23c4
        public ProducerBlackboardPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _producerId = descrNode.GetString("producer_id", string.Empty);
            _key = descrNode.GetString("key", string.Empty);
        }

        // PORTED_RVA: 0x46b24ac
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            ProducerManager manager = GameManager.Instance.ProducerService.Manager;
            if (location != null && owner != null && location.Characters.TryGetIndex(owner, out string ownerUid))
            {
                foreach (ProducerHandle handle in manager.GetAllRunning())
                {
                    Producer producer = manager.Get(handle);
                    if (producer == null || producer.OwnerUid != ownerUid)
                    {
                        continue;
                    }
                    if (!producer.Context.ContainsKey(_key))
                    {
                        continue;
                    }
                    if (string.IsNullOrEmpty(_producerId) || producer.Id == _producerId)
                    {
                        return producer.Context.Get<Vector3>(_key);
                    }
                }
            }

            if (!string.IsNullOrEmpty(_producerId))
            {
                foreach (Producer producer in manager.GetRunningProducers(_producerId))
                {
                    if (producer != null && producer.Context.ContainsKey(_key))
                    {
                        return producer.Context.Get<Vector3>(_key);
                    }
                }
            }

            return Vector3.positiveInfinity;
        }
    }
}
