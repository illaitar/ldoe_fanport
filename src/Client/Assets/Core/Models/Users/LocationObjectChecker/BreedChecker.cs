// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.BreedChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class BreedChecker : LocationObjectCheckerBase
    {
        private readonly string _breed;

        // PORTED_RVA: 0x60517c0
        public BreedChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _breed = descrNode.GetString("breed", "");
        }

        // PORTED_RVA: 0x605185c
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            int breedNumber = (int)((CharacterModel)target).Stats["breed"].GetAmount();
            return context.References.DogBreeds.GetBreedByNumber(breedNumber).Id == _breed;
        }
    }
}
