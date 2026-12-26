// PORTED_CLASS: Assets.Core.Models.CharacterImpacts.SurfaceCharacterImpactSystem
using Assets.Core.Ecs.System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Transport;

namespace Assets.Core.Models.CharacterImpacts
{
    public class SurfaceCharacterImpactSystem : RateSystem<CharacterModel>
    {
        // PORTED_RVA: 0x5e5e638
        public SurfaceCharacterImpactSystem()
            : base("surface_impact", 1f, 1)
        {
        }

        // PORTED_RVA: 0x5e5e6a8
        protected override void Update(CharacterModel character, double deltaTime)
        {
            SurfaceDescription surfaceDescription = character.SurfaceDescription;
            if (surfaceDescription == null)
            {
                return;
            }
            foreach (string impactId in surfaceDescription.Impacts)
            {
                character.Context.References.CharacterImpacts.Impacts[impactId].Apply(character, null, 1.0);
            }
        }
    }
}
