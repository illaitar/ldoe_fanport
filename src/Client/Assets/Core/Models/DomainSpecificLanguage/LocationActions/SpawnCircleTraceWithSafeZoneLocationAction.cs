// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.SpawnCircleTraceWithSafeZoneLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Core.Models.LocationActions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class SpawnCircleTraceWithSafeZoneLocationAction : LocationObjectAction<SpawnCircleTraceWithSafeZoneActionDescription>
    {
        private double _growTime;
        private double _startRadius;
        private double _maxRadius;
        private double _safeZoneRadius;
        private double _elapsedTime;

        // PORTED_RVA: 0x45a8810
        // PORTED_RVA: 0x45a88c0
        public event Action<double> DrawCircle;

        public byte ColorMask
        {
            // PORTED_RVA: 0x45a8970
            get => _context.References.TraceDescriptions[TraceIntId].ColorChannel;
        }

        public float BrushStrength
        {
            // PORTED_RVA: 0x45a8a84
            get => Description.BrushStrength;
        }

        public int TraceIntId
        {
            // PORTED_RVA: 0x45a8a3c
            get => Description.TraceIntId;
        }

        public Vector3 Center
        {
            // PORTED_RVA: 0x45a8acc
            get;
            // PORTED_RVA: 0x45a8ad8
            private set;
        }

        public Vector3 SafeZoneCenter
        {
            // PORTED_RVA: 0x45a8ae4
            get;
            // PORTED_RVA: 0x45a8af0
            private set;
        }

        public double SafeZoneRadius
        {
            // PORTED_RVA: 0x45a8afc
            get;
            // PORTED_RVA: 0x45a8b04
            private set;
        }

        // PORTED_RVA: 0x45a8b0c
        public SpawnCircleTraceWithSafeZoneLocationAction(SpawnCircleTraceWithSafeZoneActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target) : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45a8b84
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x45a8b88
        protected override void OnStart()
        {
            Center = Description.Center.Generate(_context.Player, _context.LocationModel, _owner as CharacterModel);
            SafeZoneCenter = Description.SafeZoneCenter.Generate(_context.Player, _context.LocationModel, _owner as CharacterModel);
            SafeZoneRadius = Description.SafeZoneRadius.Generate(_context.Player, _context.StandardArguments);
            _startRadius = Description.StartRadius.Generate(_context.Player, _context.StandardArguments);
            _growTime = Description.GrowTime.Generate(_context.Player, _context.StandardArguments);
            _maxRadius = Description.MaxRadius.Generate(_context.Player, _context.StandardArguments);
            _elapsedTime = 0.0;

            if (_maxRadius < _startRadius || _growTime <= 0.0)
            {
                Complete();
                return;
            }

            CallDrawCircle(_startRadius);
        }

        // PORTED_RVA: 0x45a9034
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            if (_elapsedTime >= _growTime)
            {
                _elapsedTime = _growTime;
                CallDrawCircle(_maxRadius);
                Complete();
                return;
            }

            double radius = _startRadius + (1.0 - (_growTime - _elapsedTime) / _growTime) * (_maxRadius - _startRadius);
            CallDrawCircle(radius);
        }

        // PORTED_RVA: 0x45a9018
        private void CallDrawCircle(double radius)
        {
            DrawCircle?.Invoke(radius);
        }

        // PORTED_RVA: 0x45a9114
        protected override void Disposed()
        {
        }
    }
}
