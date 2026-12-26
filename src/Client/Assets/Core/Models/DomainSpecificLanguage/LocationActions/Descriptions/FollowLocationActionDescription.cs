// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.FollowLocationActionDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class FollowLocationActionDescription : LocationActionDescriptionBase
    {
        private int? _attackColliderLayerMask;
        private readonly string[] _obstacleLayers;

        public bool NeedToCheckRaycast
        {
            // PORTED_RVA: 0x45dc864
            get;
        }

        public int AttackColliderLayerMask
        {
            // PORTED_RVA: 0x45dc86c
            get
            {
                if (!_attackColliderLayerMask.HasValue)
                {
                    _attackColliderLayerMask = NeedToCheckRaycast
                        ? LayerMask.GetMask(_obstacleLayers)
                        : 0;
                }
                return _attackColliderLayerMask.Value;
            }
        }

        // PORTED_RVA: 0x45d721c
        public FollowLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _obstacleLayers = !descrNode.ContainsKey("obstacle_layers")
                ? new[] { "AttackCollider" }
                : descrNode.GetStringList("obstacle_layers").ToArray();
            NeedToCheckRaycast = _obstacleLayers.Length != 0;
        }
    }
}
