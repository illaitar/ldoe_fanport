// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.SetPathLocationAction`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public abstract class SetPathLocationAction<TDescription> : LocationActionBase<TDescription>
        where TDescription : LocationActionDescriptionBase
    {
        protected readonly BattleContext _context;
        protected readonly ILocationObject _owner;
        protected readonly ILocationObject _target;
        private Vector3[] _path;
        private IPrimitiveProperty<Vector3[]> _pathProperty;

        // PORTED_RVA: 0x7a87d00
        public SetPathLocationAction(
            TDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _owner = owner;
            _target = target;
        }

        // PORTED_RVA: 0x7a87d68
        protected override void OnInit()
        {
            if (_path == null)
            {
                _path = GetPath();
            }

            _pathProperty = _owner.GetProperty<IPrimitiveProperty<Vector3[]>>("path");
            _pathProperty.Value = _path;
        }

        // PORTED_RVA: 0x7a87f04
        protected override void OnStart()
        {
            Complete();
        }

        protected abstract Vector3[] GetPath();

        // PORTED_RVA: 0x7a87f20
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x7a87f24
        protected override void Disposed()
        {
            _pathProperty = null;
            _path = null;
        }
    }
}
