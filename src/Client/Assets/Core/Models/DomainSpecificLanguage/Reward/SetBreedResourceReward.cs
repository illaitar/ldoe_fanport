// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SetBreedResourceReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class SetBreedResourceReward : Reward, IResourceReward, IReward, ITyped
    {
        private readonly string _resource;

        // PORTED_RVA: 0x4723328
        public string ResourceId => _resource;

        // PORTED_RVA: 0x4723330
        public SetBreedResourceReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _resource = descrNode.GetString("resource", "");
        }

        // PORTED_RVA: 0x47233c0
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IResource resource = entity.Get<IResourceCollection>("resources")[_resource];
            string breedId = arguments.GetString("pet_breed", "");
            int breedNumber = entity.Context.References.DogBreeds.GetBreed(breedId).BreedNumber;
            resource.SetAmount(breedNumber);
            return EmptyRewardResult.Instance;
        }

        // PORTED_RVA: 0x4723790
        public double GetAmount(IEntity entity, IArguments arguments = null)
        {
            return 0.0;
        }
    }
}
