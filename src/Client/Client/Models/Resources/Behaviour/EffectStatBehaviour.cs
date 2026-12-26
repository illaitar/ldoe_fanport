// PORTED_CLASS: Client.Models.Resources.Behaviour.EffectStatBehaviour
using System;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Effect;
using Assets.Core.Models.Resources;

namespace Client.Models.Resources.Behaviour
{
    public sealed class EffectStatBehaviour : StatBehaviour<EffectStatBehaviourDescription>
    {
        private readonly CharacterModel _characterModel;
        private readonly IReadOnlyArguments _arguments;

        public override bool IsSerializable
        {
            // PORTED_RVA: 0x4a2d400
            get => false;
        }

        // PORTED_RVA: 0x4a2d408
        public EffectStatBehaviour(IResource resource, EffectStatBehaviourDescription description, IReadOnlyArguments arguments)
            : base(resource, description)
        {
            _characterModel = (CharacterModel)resource.Entity;
            _arguments = arguments;
            _resource.AmountChanged += OnAmountChanged;
        }

        // PORTED_RVA: 0x4a2d5fc
        private void OnAmountChanged(IResource resource, double oldValue, double newValue)
        {
            double threshold = _description.EffectActiveThreshold.Generate(_characterModel);
            if (newValue >= oldValue && newValue >= threshold)
            {
                IEffect effect = _characterModel.Effects.Add(_description.EffectId, _arguments);
                effect?.Start();
                return;
            }

            if (newValue < threshold)
            {
                foreach (IEffect effect in _characterModel.Effects.Where(e => e.Description.Id == _description.EffectId).ToList())
                {
                    _characterModel.Effects.Remove(effect);
                }
            }
        }

        // PORTED_RVA: 0x4a2d83c
        protected override void OnUpdate(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4a2d840
        public override void Serialize(ISerializeWriter writer)
        {
            throw new NotImplementedException();
        }

        // PORTED_RVA: 0x4a2d878
        private static void Log(string message)
        {
        }
    }
}
