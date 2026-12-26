// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.ZeroPointOfInterest
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class ZeroPointOfInterest : PointOfInterest
    {
        // PORTED_RVA: 0x46b8260
        public static ZeroPointOfInterest Instance { get; }

        // PORTED_RVA: 0x46b82b8
        private ZeroPointOfInterest()
            : base(EmptyRaw.Default)
        {
        }

        // PORTED_RVA: 0x46b8374
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            return Vector3.zero;
        }

        // PORTED_RVA: 0x46b83b8
        static ZeroPointOfInterest()
        {
            Instance = new ZeroPointOfInterest();
        }
    }
}
