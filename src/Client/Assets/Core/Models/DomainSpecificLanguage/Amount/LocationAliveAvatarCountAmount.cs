// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.LocationAliveAvatarCountAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class LocationAliveAvatarCountAmount : Amount
    {
        public string Avatar
        {
            // PORTED_RVA: 0x47d770c
            get;
        }

        // PORTED_RVA: 0x47d7714
        public LocationAliveAvatarCountAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Avatar = descrNode.GetString("avatar", string.Empty);
        }

        // PORTED_RVA: 0x47d77a4
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            if (string.IsNullOrEmpty(Avatar))
            {
                return 0.0;
            }

            double count = 0.0;
            foreach (CharacterModel character in entity.Get<global::Assets.Core.Models.Characters.Characters>("characters"))
            {
                if (character.AvatarDescription?.Id == Avatar && !character.IsDead)
                {
                    count += 1.0;
                }
            }
            return count;
        }
    }
}
