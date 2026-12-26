// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.CustomPlaySoundLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class CustomPlaySoundLocationAction : DelayLocationAction<CustomPlaySoundLocationActionDescription>
    {
        public LocationObjectModel Owner
        {
            // PORTED_RVA: 0x454442c
            get;
        }

        public LocationObjectModel Target
        {
            // PORTED_RVA: 0x4544434
            get;
        }

        // PORTED_RVA: 0x454443c
        public CustomPlaySoundLocationAction(CustomPlaySoundLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            Owner = (LocationObjectModel)owner;
            Target = (LocationObjectModel)target;
        }
    }
}
