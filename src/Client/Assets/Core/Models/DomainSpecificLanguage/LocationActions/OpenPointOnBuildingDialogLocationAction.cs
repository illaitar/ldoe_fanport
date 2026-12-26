// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.OpenPointOnBuildingDialogLocationAction
using System.Collections.Generic;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class OpenPointOnBuildingDialogLocationAction : LocationActionBase<OpenDialogActionDescription>
    {
        private BattleContext _battleContext;
        private ILocationObject _owner;
        protected ILocationObject _target;
        private CharacterModel _characterModel;

        // PORTED_RVA: 0x45801b0
        public OpenPointOnBuildingDialogLocationAction(OpenDialogActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _target = target;
            _owner = owner;
            _battleContext = context;
            _characterModel = (CharacterModel)owner;
        }

        // PORTED_RVA: 0x4581c68
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4581c6c
        protected override void OnStart()
        {
            Vector3 usePosition = GetUsePosition(_battleContext, _target);
            Vector3 ownerPosition = _owner.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 direction = (usePosition - ownerPosition).normalized;
            _characterModel.SetRotation(direction.RotationVector());
            _battleContext.ManagerModelView.DialogsModel.ShowDialogAsync(new DialogParams(Description.DialogId, GetArguments()));
            Complete();
        }

        // PORTED_RVA: 0x4581fa4
        private Vector3 GetUsePosition(BattleContext context, ILocationObject currentTarget)
        {
            return currentTarget.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
        }

        // PORTED_RVA: 0x4580588
        protected virtual Dictionary<string, object> GetArguments()
        {
            Dictionary<string, object> arguments = new Dictionary<string, object>();
            arguments.Add("workbench", _target.GetProperty<IWorkbench>("workbench"));
            arguments.Add("building", _target.UId);
            arguments.Add("location", _battleContext.LocationModel.Description.Id);
            return arguments;
        }

        // PORTED_RVA: 0x45820e8
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45820ec
        protected override void Disposed()
        {
        }
    }
}
