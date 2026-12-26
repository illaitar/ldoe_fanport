// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.StraightFollowLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class StraightFollowLocationAction : FollowAbstractLocationAction
    {
        private readonly bool _ignoreNavMesh;
        private bool _isPause;

        protected override bool CheckStuckOffNavMesh
        {
            // PORTED_RVA: 0x45b1d70
            get => !_ignoreNavMesh;
        }

        // PORTED_RVA: 0x45b1d48
        public StraightFollowLocationAction(FollowLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target, bool ignoreNavMesh) : base(description, context, owner, target)
        {
            _ignoreNavMesh = ignoreNavMesh;
        }

        // PORTED_RVA: 0x45b1d80
        public override void Update(double deltaTime)
        {
            if (_isPause)
            {
                return;
            }

            base.Update(deltaTime);
        }

        // PORTED_RVA: 0x45b1d94
        protected override Vector3[] FindPath(Vector3 source, Vector3 target)
        {
            return new Vector3[] { source, target };
        }

        // PORTED_RVA: 0x45b1e38
        public void Pause()
        {
            _isPause = true;
        }

        // PORTED_RVA: 0x45b1e44
        public void Resume()
        {
            _isPause = false;
        }
    }
}
