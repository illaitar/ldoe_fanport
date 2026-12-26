// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.SpeechLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Core.Models.LocationActions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class SpeechLocationAction : LocationObjectAction<SpeechLocationActionDescription>
    {
        public CharacterModel CharacterModel
        {
            // PORTED_RVA: 0x45aa3cc
            get => (CharacterModel)_owner;
        }

        // PORTED_RVA: 0x45aa428
        public SpeechLocationAction(SpeechLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target) : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45aa4a0
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x45aa4a4
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x45aa4ec
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45aa4f0
        protected override void Disposed()
        {
        }
    }
}
