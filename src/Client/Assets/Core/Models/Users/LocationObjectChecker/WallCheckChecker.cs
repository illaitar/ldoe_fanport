// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.WallCheckChecker
using System.Collections.Generic;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class WallCheckChecker : LocationObjectCheckerBase
    {
        private readonly string[] _obstacleLayers;
        private readonly float _useDistance;

        // PORTED_RVA: 0x606dbd8
        public WallCheckChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _obstacleLayers = descrNode.GetStringList("obstacle_layers").ToArray();
            _useDistance = descrNode.GetFloat("use_distance", 0f);
        }

        // PORTED_RVA: 0x606dca8
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            Vector3 targetPosition = target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 ownerPosition = owner.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 direction = (targetPosition - ownerPosition).normalized;
            float maxDistance = Vector3.Distance(ownerPosition, targetPosition) - _useDistance;
            Ray ray = new Ray(ownerPosition + Vector3.up * 0.2f, direction);
            int layerMask = LayerMask.GetMask(_obstacleLayers);
            return !Physics.Raycast(ray, out RaycastHit _, Mathf.Max(maxDistance, 0f), layerMask);
        }

        // PORTED_RVA: 0x606e194
        protected override void AddNotificationToReasoner(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner, string speech)
        {
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddString("speech", LocalizationManager.GetTermTranslation(speech, true, 0, true, false, null, null, true));
            arguments.AddString("type", "neutral");
            arguments.AddLong("duration", 3L);
            arguments.AddObject("speaker", owner);
            reasoner.AddReason(1000, "simple_speech", arguments);
        }
    }
}
