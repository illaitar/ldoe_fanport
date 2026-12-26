// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.LocationAvatarCountAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class LocationAvatarCountAmount : Amount
    {
        private readonly string _avatar;
        private readonly HashSet<string> _avatarIds;
        private readonly bool _countAlive;
        private readonly bool _countDead;

        // PORTED_RVA: 0x47d7b28
        public LocationAvatarCountAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _avatar = descrNode.GetString("avatar", string.Empty);
            _avatarIds = new HashSet<string>(descrNode.GetStringList("avatars"));
            if (!string.IsNullOrEmpty(_avatar))
            {
                _avatarIds.Add(_avatar);
            }
            _countAlive = descrNode.GetBool("alive", true);
            _countDead = descrNode.GetBool("dead", true);
            if (!_countAlive && !_countDead)
            {
                _countAlive = true;
            }
        }

        // PORTED_RVA: 0x47d7d00
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            if (_avatarIds.Count == 0)
            {
                return 0.0;
            }

            double count = 0.0;
            foreach (CharacterModel character in entity.Get<global::Assets.Core.Models.Characters.Characters>("characters"))
            {
                string avatarId = character.AvatarDescription?.Id;
                if (!string.IsNullOrEmpty(avatarId) && _avatarIds.Contains(avatarId) &&
                    ((_countAlive && !character.IsDead) || (_countDead && character.IsDead)))
                {
                    count += 1.0;
                }
            }
            return count;
        }
    }
}
