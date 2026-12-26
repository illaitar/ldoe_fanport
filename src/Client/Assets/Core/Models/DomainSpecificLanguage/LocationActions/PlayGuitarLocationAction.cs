// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.PlayGuitarLocationAction
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class PlayGuitarLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private readonly BattleContext _context;
        private readonly IState _cancelled;

        public CharacterModel Character
        {
            // PORTED_RVA: 0x45889b8
            get;
        }

        // PORTED_RVA: 0x45889c0
        public PlayGuitarLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            Character = (CharacterModel)owner;
            _cancelled = Character.States["cancel_action"];
            _cancelled.Changed += OnCancelled;
            _context.LocationModel.Characters.Removed += OnRemoveCharacter;
        }

        // PORTED_RVA: 0x4588c94
        private void OnRemoveCharacter(IndexedCollection<CharacterModel, CharactersContext> collection, CharacterModel item)
        {
            if (Character == item)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x4588cf8
        private void OnCancelled(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x4588d40
        protected override void OnInit()
        {
            Character.States.Deactivate("default");
        }

        // PORTED_RVA: 0x4588e08
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x4588e0c
        public override void Update(double deltaTime)
        {
            CallOnUpdate(deltaTime);
        }

        // PORTED_RVA: 0x4588e64
        protected override void Completed()
        {
            base.Completed();
            Character.States.Activate("default");
        }

        // PORTED_RVA: 0x4588f4c
        protected override void Disposed()
        {
            _cancelled.Changed -= OnCancelled;
            _context.LocationModel.Characters.Removed -= OnRemoveCharacter;
        }
    }
}
