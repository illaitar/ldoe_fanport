// PORTED_CLASS: Assets.Core.Models.Companions.CompanionThrowSpotTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Characters;
using LocalPackages.Producer.Runtime;
using LocalPackages.Producer.Tasks;
using UnityEngine;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionThrowSpotTask : ProducerValueTask<CompanionThrowSpotTaskDescription>
    {
        private const string NodeTypeName = "CompanionThrowSpot";
        private CompanionThrowReach _reach;
        private int _evaluatedFrame;
        private Vector3 _evaluatedTarget;
        private bool _found;
        private Vector3 _spot;

        // PORTED_RVA: 0x4504490
        public CompanionThrowSpotTask(CompanionThrowSpotTaskDescription description, IProducerContext context)
            : base(description, context)
        {
            _evaluatedFrame = -1;
        }

        // PORTED_RVA: 0x4504538
        public override bool TryEvaluateValue(FlowPort port, out object value)
        {
            if (port.Equals(CompanionThrowSpotTaskDescription.FoundPort))
            {
                Evaluate();
                value = _found;
                return true;
            }

            if (port.Equals(CompanionThrowSpotTaskDescription.SpotPort))
            {
                Evaluate();
                value = _spot;
                return true;
            }

            value = null;
            return false;
        }

        // PORTED_RVA: 0x45046b0
        private void Evaluate()
        {
            Vector3 target = Description.Target;
            int frameCount = Time.frameCount;
            if (_evaluatedFrame == frameCount && (target - _evaluatedTarget).sqrMagnitude < 1e-10f)
            {
                return;
            }

            _evaluatedFrame = frameCount;
            _evaluatedTarget = target;
            _found = TryFind(target, out _spot);
        }

        // PORTED_RVA: 0x45047f4
        private bool TryFind(Vector3 target, out Vector3 spot)
        {
            spot = Vector3.zero;
            CharacterModel owner = ProducerAvatars.Resolve(Context, Description.TrackingKey.Read(Values), Description.Id, NodeTypeName);
            if (owner == null)
            {
                return false;
            }

            if (_reach == null)
            {
                _reach = CompanionThrowReach.TryCreate(Context.EntityContext.References as global::Client.Models.References.References, Description.ActionId);
                if (_reach == null)
                {
                    return false;
                }
            }

            return _reach.TryFindSpot(owner.Position, owner.AvatarDescription.AreaMask, target, Description.Distance.Read(Values), out spot);
        }
    }
}
