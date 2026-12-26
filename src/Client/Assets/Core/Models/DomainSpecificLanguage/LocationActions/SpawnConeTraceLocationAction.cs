// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.SpawnConeTraceLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Core.Models.LocationActions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class SpawnConeTraceLocationAction : LocationObjectAction<SpawnConeTraceLocationActionDescription>, ISpawnTraceLocationAction
    {
        private double _startRadius;
        private double _growTime;
        private double _maxRadius;
        private double _lifeTime;
        private double _finishRadius;
        private double _reductionTime;
        private Vector3 _startPoint;
        private Vector3 _finishPoint;
        private double _elapsedTime;

        // PORTED_RVA: 0x45a9774
        // PORTED_RVA: 0x45a9824
        public event Action<Vector3, double, double> DrawTrace;

        public byte ColorMask
        {
            // PORTED_RVA: 0x45a98d4
            get => _context.References.TraceDescriptions[TraceIntId].ColorChannel;
        }

        public float BrushStrength
        {
            // PORTED_RVA: 0x45a99e8
            get => Description.BrushStrength;
        }

        public int TraceIntId
        {
            // PORTED_RVA: 0x45a99a0
            get => Description.TraceIntId;
        }

        public bool IsDestructible
        {
            // PORTED_RVA: 0x45a9a30
            get => _context.References.TraceDescriptions[TraceIntId].IsDestructible;
        }

        // PORTED_RVA: 0x45a9afc
        public SpawnConeTraceLocationAction(SpawnConeTraceLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target) : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45a9b74
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x45a9b78
        protected override void OnStart()
        {
            if (!(_owner is CharacterModel characterModel))
            {
                Complete();
                return;
            }

            _startPoint = Description.StartPoint.Generate(_context.Player, _context.LocationModel, characterModel);
            float length = (float)Description.Lenght.Generate(_context.Player, _context.StandardArguments);
            _finishPoint = _startPoint + (Quaternion.Euler(characterModel.Rotation) * Vector3.forward) * length;

            _startRadius = Description.StartRadius.Generate(_context.Player, _context.StandardArguments);
            _growTime = Description.GrowTime.Generate(_context.Player, _context.StandardArguments);
            _maxRadius = Description.MaxRadius.Generate(_context.Player, _context.StandardArguments);
            _lifeTime = Description.LifeTime.Generate(_context.Player, _context.StandardArguments);
            _finishRadius = Description.FinishRadius.Generate(_context.Player, _context.StandardArguments);
            _reductionTime = Description.ReductionTime.Generate(_context.Player, _context.StandardArguments);
            _elapsedTime = 0.0;

            if (_maxRadius < _startRadius || _maxRadius < _finishRadius || _growTime <= 0.0)
            {
                Complete();
                return;
            }

            CallDrawCircle(_startPoint, _startRadius);
        }

        // PORTED_RVA: 0x45aa264
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            if (_elapsedTime >= _growTime)
            {
                _elapsedTime = _growTime;
                CallDrawCircle(_finishPoint, _maxRadius);
                Complete();
                return;
            }

            float t = Mathf.Clamp01((float)(_elapsedTime / _growTime));
            Vector3 position = Vector3.Lerp(_startPoint, _finishPoint, t);
            double radius = _startRadius + (1.0 - (_growTime - _elapsedTime) / _growTime) * (_maxRadius - _startRadius);
            CallDrawCircle(position, radius);
        }

        // PORTED_RVA: 0x45aa374
        private double CalcTraceLifeTime(double radius)
        {
            if (radius > _maxRadius)
            {
                return 0.0;
            }

            if (radius <= _finishRadius)
            {
                return _growTime + _lifeTime + _reductionTime;
            }

            return _growTime + _lifeTime + (1.0 - (radius - _finishRadius) / (_maxRadius - _finishRadius)) * _reductionTime;
        }

        // PORTED_RVA: 0x45aa1f4
        private void CallDrawCircle(Vector3 position, double radius)
        {
            DrawTrace?.Invoke(position, radius, CalcTraceLifeTime(radius) - _elapsedTime);
        }

        // PORTED_RVA: 0x45aa3c8
        protected override void Disposed()
        {
        }
    }
}
