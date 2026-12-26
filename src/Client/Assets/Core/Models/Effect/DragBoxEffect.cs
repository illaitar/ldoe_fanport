// PORTED_CLASS: Assets.Core.Models.Effect.DragBoxEffect
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.Effect
{
    public class DragBoxEffect : TickEffect
    {
        private CharacterModel _character;

        // PORTED_RVA: 0x5def5e0
        public DragBoxEffect(IEntity entity, TickEffectDescription description)
            : base(entity, description)
        {
            _character = (CharacterModel)entity;
        }

        // PORTED_RVA: 0x5def67c
        public DragBoxEffect(IEntity entity, TickEffectDescription description, IDictionary<string, object> initNode)
            : base(entity, description, initNode)
        {
            _character = (CharacterModel)entity;
        }

        // PORTED_RVA: 0x5def720
        protected override bool GetOverState()
        {
            return _character.DragBox.IsEmpty();
        }
    }
}
