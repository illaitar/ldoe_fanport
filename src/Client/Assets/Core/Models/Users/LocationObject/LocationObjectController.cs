// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.LocationObjectController
using System.Collections.Generic;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Models.Description;
using Assets.Core.Models.Users.LocationObject.View;
using Assets.Core.Models.Users.Reasoner;
using UnityEngine;

namespace Assets.Core.Models.Users.LocationObject
{
    public class LocationObjectController : ILocationObjectController, ILocationObjectViewController
    {
        protected readonly ILocationObject _locationObject;
        protected readonly BattleContext _context;
        private readonly IReasoner _reasoner;
        private HashSet<ILocationObject> _locationObjectsInTrigger;

        // PORTED_RVA: 0x607833c
        private LocationObjectDescription _locationObjectDescription =>
            _context.References.LocationObjectDescriptions[_locationObject.LocationObjectId];

        // PORTED_RVA: 0x6078418
        public string Uid => _locationObject.UId;

        // PORTED_RVA: 0x60784b8
        public virtual ILocationObjectContainer Container { get; }

        // PORTED_RVA: 0x6076910
        public LocationObjectController(ILocationObject locationObject, BattleContext context)
        {
            _locationObject = locationObject;
            _context = context;
            _locationObjectsInTrigger = new HashSet<ILocationObject>();
            _context.References.LocationObjectDescriptions.ContainsKey(_locationObject.LocationObjectId);
            _reasoner = new Reasoner.Reasoner();
        }

        // PORTED_RVA: 0x607859c
        public void Init()
        {
            _locationObject.OnPreEnter += LocationObjectOnPreEnter;
            _locationObject.OnEnter += LocationObjectOnEnter;
            _locationObject.OnStay += LocationObjectOnStay;
            _locationObject.OnExit += LocationObjectOnExit;
            _locationObject.OnUse += LocationObjectOnUse;
            _locationObject.OnAttack += LocationObjectOnAttack;
            OnInit();
        }

        // PORTED_RVA: 0x6076b50
        protected virtual void OnInit()
        {
        }

        // PORTED_RVA: 0x6078988
        private bool LocationObjectOnAttack(ILocationObject owner)
        {
            return Resolve(owner, _locationObjectDescription.AttackResolverIds);
        }

        // PORTED_RVA: 0x6078c50
        private bool LocationObjectOnUse(ILocationObject owner)
        {
            return Resolve(owner, ProducerInteractionUse.UseResolverIds(_context, _locationObject, _locationObjectDescription));
        }

        // PORTED_RVA: 0x6078d88
        private bool LocationObjectOnStay(ILocationObject owner)
        {
            return Resolve(owner, _locationObjectDescription.StayResolversIds);
        }

        // PORTED_RVA: 0x6078dbc
        private bool LocationObjectOnExit(ILocationObject owner)
        {
            _locationObjectsInTrigger.Remove(owner);
            return Resolve(owner, _locationObjectDescription.ExitResolversIds);
        }

        // PORTED_RVA: 0x6078e30
        private bool LocationObjectOnEnter(ILocationObject owner)
        {
            _locationObjectsInTrigger.Add(owner);
            return Resolve(owner, _locationObjectDescription.EnterResolversIds);
        }

        // PORTED_RVA: 0x6078ea4
        private bool LocationObjectOnPreEnter(ILocationObject owner)
        {
            return Resolve(owner, _locationObjectDescription.PreEnterResolversIds);
        }

        // PORTED_RVA: 0x60789bc
        private bool Resolve(ILocationObject owner, List<string> resolversIds)
        {
            _reasoner.Clear();
            Descriptions<ILocationActionResolver> resolvers = _context.References.LocationActionResolversDescriptions;
            for (int i = 0; i < resolversIds.Count; i++)
            {
                if (resolvers.TryGetValue(resolversIds[i], out ILocationActionResolver resolver)
                    && resolver.Check(_context, owner, _locationObject, _reasoner))
                {
                    resolver.Resolve(_context, owner, _locationObject);
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x6078ed8
        public virtual bool ResourceCheckerContainsPoint(Vector3 position)
        {
            return true;
        }

        // PORTED_RVA: 0x6078ee0
        protected virtual void OnDispose()
        {
        }

        // PORTED_RVA: 0x6078ee4
        public void Dispose()
        {
            _locationObject.OnPreEnter -= LocationObjectOnPreEnter;
            _locationObject.OnEnter -= LocationObjectOnEnter;
            _locationObject.OnStay -= LocationObjectOnStay;
            _locationObject.OnExit -= LocationObjectOnExit;
            _locationObject.OnUse -= LocationObjectOnUse;
            _locationObject.OnAttack -= LocationObjectOnAttack;

            foreach (ILocationObject locationObject in _locationObjectsInTrigger)
            {
                Resolve(locationObject, _locationObjectDescription.ExitResolversIds);
            }

            _locationObjectsInTrigger.Clear();
            OnDispose();
        }
    }
}
