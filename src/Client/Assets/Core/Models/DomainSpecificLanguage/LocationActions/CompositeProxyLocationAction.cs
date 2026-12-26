// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.CompositeProxyLocationAction
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class CompositeProxyLocationAction : ProxyLocationActionBase<CompositeProxyLocationActionDescription>, ICharacterAndTargetLocationAction, ICharacterLocationAction, ILocationAction, ISerializableObject, ITargetLocationAction
    {
        public CharacterModel Character
        {
            // PORTED_RVA: 0x4541138
            get;
        }

        public ILocationObject Target
        {
            // PORTED_RVA: 0x4541140
            get => _target;
        }

        // PORTED_RVA: 0x4541148
        public CompositeProxyLocationAction(CompositeProxyLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            Character = _owner as CharacterModel;
        }

        // PORTED_RVA: 0x4541210
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4541214
        protected override void OnStart()
        {
            foreach (string actionId in Description.LocationActionIds)
            {
                DoAction(actionId);
            }
            Complete();
        }

        // PORTED_RVA: 0x4541394
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4541398
        protected override void Disposed()
        {
        }
    }
}
