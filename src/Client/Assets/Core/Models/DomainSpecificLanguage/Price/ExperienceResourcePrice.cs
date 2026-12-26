// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.ExperienceResourcePrice
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.DomainSpecificLanguage.Price
{
    public class ExperienceResourcePrice : ResourcePrice
    {
        // PORTED_RVA: 0x4507c20
        public ExperienceResourcePrice(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4507cd0
        public override bool Check(IEntity entity, IArguments arguments = default, int count = 1)
        {
            return Resource(entity).GetAmount() >= (double)(GetAmountValue(entity, arguments) * count);
        }

        // PORTED_RVA: 0x4507f40
        public override PaymentResult Pay(IEntity entity, IArguments arguments = default, int count = 1)
        {
            IExperienceResource experienceResource = Resource(entity);
            int currentLevelIndex = experienceResource.CurrentLevelIndex;
            double amount = experienceResource.GetAmount();
            int num = GetAmountValue(entity, arguments) * count;
            experienceResource.SetAmount(amount - (double)num);
            int recountedLevelIndex = experienceResource.RecountedLevelIndex;
            if (recountedLevelIndex != currentLevelIndex)
            {
                experienceResource.LevelUp(entity, recountedLevelIndex);
            }

            return new PaymentResult(amount >= (double)num);
        }

        // PORTED_RVA: 0x4507dd0
        private IExperienceResource Resource(IEntity entity)
        {
            return entity.Get<IResourceCollection>("resources").Get<IExperienceResource>(ResourceId);
        }
    }
}
