// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ReduceMusicVolumeLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ReduceMusicVolumeLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private readonly BattleContext _context;
        private readonly IState _cancelled;

        public CharacterModel Character
        {
            // PORTED_RVA: 0x4595050
            get;
        }

        // PORTED_RVA: 0x4595058
        public ReduceMusicVolumeLocationAction(
            SimpleLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            Character = (CharacterModel)owner;
            _cancelled = Character.States["cancel_action"];
            _cancelled.Changed += OnCancelled;
            _context.LocationModel.Characters.Removed += OnRemoveCharacter;
        }

        // PORTED_RVA: 0x459532c
        private void OnRemoveCharacter(IndexedCollection<CharacterModel, CharactersContext> collection, CharacterModel item)
        {
            if (Character == item)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x4595390
        private void OnCancelled(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x45953d8
        protected override void OnInit()
        {
            Character.States.Deactivate("default");
        }

        // PORTED_RVA: 0x45954a0
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x45954a4
        public override void Update(double deltaTime)
        {
            CallOnUpdate(deltaTime);
        }

        // PORTED_RVA: 0x45954fc
        protected override void Completed()
        {
            base.Completed();
            Character.States.Activate("default");
        }

        // PORTED_RVA: 0x45955e4
        protected override void Disposed()
        {
            _cancelled.Changed -= OnCancelled;
            _context.LocationModel.Characters.Removed -= OnRemoveCharacter;
        }
    }
}
