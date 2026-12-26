// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.SpawnCocoonBabyLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.Tween;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class SpawnCocoonBabyLocationAction : LocationActionBase<SpawnCocoonBabyLocationActionDescription>
    {
        private float _counter;
        private readonly BattleContext _context;
        private Vector3 _lineMiddle;
        private Vector3 _from;
        private Vector3 _to;

        public Vector3 Position
        {
            // PORTED_RVA: 0x45a9118
            get;
            // PORTED_RVA: 0x45a9124
            private set;
        }

        public Vector3 NextPosition
        {
            // PORTED_RVA: 0x45a9130
            get;
            // PORTED_RVA: 0x45a913c
            private set;
        }

        public Quaternion Rotation
        {
            // PORTED_RVA: 0x45a9148
            get;
            // PORTED_RVA: 0x45a9154
            private set;
        }

        // PORTED_RVA: 0x45a9160
        public SpawnCocoonBabyLocationAction(SpawnCocoonBabyLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target) : base(description, context, owner, target)
        {
            _context = context;
        }

        // PORTED_RVA: 0x45a91e8
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x45a91ec
        protected override void OnStart()
        {
            float halfDistance = Vector3.Distance(_from, _to) * 0.5f;
            _lineMiddle = SplineAnimation.LineMiddle(_from, _to) + Vector3.up * halfDistance;
        }

        // PORTED_RVA: 0x45a9300
        public override void Update(double deltaTime)
        {
            _counter += (float)deltaTime;
            float t = Description.Duration == 0f ? 0f : Mathf.Clamp01(_counter / Description.Duration);
            Position = SplineAnimation.SquareSplineDraw3D(_from, _lineMiddle, _to, t);
            NextPosition = SplineAnimation.SquareSplineDraw3D(_from, _lineMiddle, _to, t + 0.03f);
            Rotation = Quaternion.LookRotation(NextPosition - Position, Vector3.up);
            CallOnUpdate(deltaTime);

            if (_counter >= Description.Duration)
            {
                Rotation = Quaternion.identity;
                CallOnUpdate(deltaTime);
                Complete();
            }
        }

        // PORTED_RVA: 0x45a9528
        protected override void Completed()
        {
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddEntity("location", _context.LocationModel);
            arguments.AddEntity("player", _context.Player);
            arguments.AddEntity("character", _context.Player.Character);
            arguments.AddDouble("x", Position.x);
            arguments.AddDouble("y", 0.0);
            arguments.AddDouble("z", Position.z);
            Description.Reward.Award(_context.Player, arguments);
            base.Completed();
        }

        // PORTED_RVA: 0x45a9760
        public void SetPath(Vector3 from, Vector3 to)
        {
            _from = from;
            _to = to;
        }

        // PORTED_RVA: 0x45a9770
        protected override void Disposed()
        {
        }
    }
}
