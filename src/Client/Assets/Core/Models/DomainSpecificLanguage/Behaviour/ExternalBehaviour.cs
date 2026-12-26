// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.ExternalBehaviour
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Client.Models.References;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public class ExternalBehaviour : Behaviour<ExternalBehaviourDescription>
    {
        private readonly IBehaviour _externalBehaviour;

        // PORTED_RVA: 0x4679ab0
        public override bool RunOnPlayerDeath => _externalBehaviour.RunOnPlayerDeath;

        // PORTED_RVA: 0x4679f7c
        public IBehaviour Behaviour => _externalBehaviour;

        // PORTED_RVA: 0x46798a0
        public ExternalBehaviour(ExternalBehaviourDescription description)
            : base(description)
        {
            _externalBehaviour = References.Instance.Behaviours[description.BehaviourId].Behaviour.GetBehaviour();
        }

        // PORTED_RVA: 0x4679b54
        protected override void Bind(CharacterModel behaviourOwner)
        {
            _externalBehaviour.Init(behaviourOwner);
        }

        // PORTED_RVA: 0x4679c00
        public override void Update(double dt, Player player, LocationModel location, CharacterModel character, BattleContext battleContext)
        {
            _externalBehaviour.Update(dt, player, location, character, battleContext);
        }

        // PORTED_RVA: 0x4679ce4
        public override void Reset()
        {
            _externalBehaviour.Reset();
        }

        // PORTED_RVA: 0x4679d88
        public override void Skip()
        {
            _externalBehaviour.Skip();
        }

        // PORTED_RVA: 0x4679e2c
        public override void UnSkip()
        {
            _externalBehaviour.UnSkip();
        }

        // PORTED_RVA: 0x4679ed0
        protected override void OnDispose(CharacterModel characterModel)
        {
            _externalBehaviour.Dispose(characterModel);
        }
    }
}
