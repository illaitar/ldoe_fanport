// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.CharacterPlaySoundLocationAction
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class CharacterPlaySoundLocationAction : LocationActionBase<CharacterPlaySoundLocationActionDescription>
    {
        public CharacterModel Owner
        {
            // PORTED_RVA: 0x453595c
            get;
        }

        public LocationObjectModel Target
        {
            // PORTED_RVA: 0x4535964
            get;
        }

        // PORTED_RVA: 0x453596c
        public CharacterPlaySoundLocationAction(
            CharacterPlaySoundLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            Owner = (CharacterModel)owner;
            Target = (LocationObjectModel)target;
        }

        // PORTED_RVA: 0x4535abc
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4535ac0
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x4535ac4
        public override void Update(double deltaTime)
        {
            Arguments.Arguments arguments = Arguments.Arguments.GetFromPool();
            arguments.AddEntity("player", Owner);
            arguments.AddEntity("location", Context.LocationModel);
            if (Description.StartRequirement.Check(Owner, arguments))
            {
                Complete();
            }
            arguments.Release();
        }

        // PORTED_RVA: 0x4535c58
        protected override void Disposed()
        {
        }
    }
}
