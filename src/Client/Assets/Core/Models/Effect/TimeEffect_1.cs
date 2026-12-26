// PORTED_CLASS: Assets.Core.Models.Effect.TimeEffect`1
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Effect
{
    public abstract class TimeEffect<TDescription> : Effect<TDescription>, ITimeEffect, IEffect, ITyped, IModel, ISerializableObject, IRestartableEffect where TDescription : TimeEffectDescription
    {
        private double _elapsedTime;
        private readonly double _time;

        // PORTED_RVA: 0x7c519c0
        public float Duration => (float)_time;

        // PORTED_RVA: 0x7c519cc
        public float Progress => (float)_elapsedTime;

        // PORTED_RVA: 0x7c519d8
        protected TimeEffect(IEntity entity, TDescription description)
            : base(entity, description)
        {
            _time = _description.Time.Generate(entity);
        }

        // PORTED_RVA: 0x7c51ac0
        protected TimeEffect(IEntity entity, TDescription description, IDictionary<string, object> initNode)
            : base(entity, description)
        {
            _elapsedTime = initNode.GetDouble("elapsed_time", 0.0);
            _time = initNode.GetDouble("time", 0.0);
        }

        // PORTED_RVA: 0x7c51b88
        protected override bool GetOverState()
        {
            return _elapsedTime >= _time;
        }

        // PORTED_RVA: 0x7c51b98
        protected override void OnReset()
        {
        }

        // PORTED_RVA: 0x7c51b9c
        public void RestartTimer()
        {
            _elapsedTime = 0.0;
        }

        // PORTED_RVA: 0x7c51ba4
        public void SetElapsedTime(double elapsedSeconds)
        {
            _elapsedTime = elapsedSeconds;
        }

        // PORTED_RVA: 0x7c51bac
        public override void Update(double dt)
        {
            _elapsedTime += dt;
        }

        // PORTED_RVA: 0x7c51bbc
        public override string ToString()
        {
            return string.Format("{0}: time({1}) elapsed({2})", _description.Id, _time, _elapsedTime);
        }

        // PORTED_RVA: 0x7c51c6c
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("elapsed_time", _elapsedTime);
            writer.NextValue();
            writer.WriteKeyValue("time", _time);
            writer.WriteDictionaryEnd();
        }
    }
}
