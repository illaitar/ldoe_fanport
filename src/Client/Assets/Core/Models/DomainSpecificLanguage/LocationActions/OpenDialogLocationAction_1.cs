// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.OpenDialogLocationAction`1
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public abstract class OpenDialogLocationAction<TDescription> : LocationActionBase<TDescription>
        where TDescription : OpenDialogActionDescription
    {
        private readonly ILocationObject _owner;
        private readonly CharacterModel _characterModel;

        public ILocationObject Target
        {
            // PORTED_RVA: 0x76d4560
            get;
        }

        public BattleContext Context
        {
            // PORTED_RVA: 0x76d4568
            get;
        }

        // PORTED_RVA: 0x76d4570
        protected OpenDialogLocationAction(TDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            Context = context;
            _owner = owner;
            Target = target;
            _characterModel = (CharacterModel)owner;
        }

        // PORTED_RVA: 0x76d4660
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x76d4664
        protected override void OnStart()
        {
            RotateToTarget();
            _characterModel.States.Deactivate("default");
            _characterModel.States.Deactivate("player_stealth");
            Complete();
        }

        // PORTED_RVA: 0x76d47e0
        private void RotateToTarget()
        {
            if (Target != null)
            {
                Vector3 targetPos = Target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
                Vector3 ownerPos = _owner.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
                Vector3 dir = (targetPos - ownerPos).normalized;
                _characterModel.SetRotation(dir.RotationVector());
            }
        }

        // PORTED_RVA: 0x76d4b38
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x76d4b3c
        protected override void Disposed()
        {
            _characterModel.States.Activate("default");
        }
    }
}
