// PORTED_CLASS: Assets.Core.Models.Producers.ProducerScopes
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using LocalPackages.Producer.Runtime;

namespace Assets.Core.Models.Producers
{
    public class ProducerScopes
    {
        private readonly Dictionary<LocationObjectModel, ProducerScope> _ownerScopes = new Dictionary<LocationObjectModel, ProducerScope>();
        private ProducerScope _location;

        // PORTED_RVA: 0x5c8ff18
        public ProducerScope Root { get; } = ProducerScope.CreateRoot();

        // PORTED_RVA: 0x5c8ff20
        public int OwnerScopeCount => _ownerScopes.Count;

        // PORTED_RVA: 0x5c8ff70
        public ProducerScope CurrentVisit => _location != null && _location.IsAlive ? _location : null;

        // PORTED_RVA: 0x5c901d0
        private LocationModel VisitedLocation => _location?.Owner as LocationModel;

        // PORTED_RVA: 0x5c8ff90
        public void EndAll()
        {
            Root.End();
        }

        // PORTED_RVA: 0x5c8ffa8
        public void BeginLocationVisit(LocationModel location)
        {
            if (location == null)
            {
                return;
            }

            _location?.End();
            ProducerScope visit = Root.CreateChild(location);
            if (visit == null)
            {
                return;
            }

            _location = visit;
            visit.Ended += () => ForgetVisit(visit);
        }

        // PORTED_RVA: 0x5c900e4
        public void EndLocationVisit()
        {
            _location?.End();
        }

        // PORTED_RVA: 0x5c900f8
        public bool TryResolve(ProducerScopeKind kind, ProducerScope callerScope, LocationModel location, string requester, out ProducerScope scope)
        {
            switch (kind)
            {
                case ProducerScopeKind.Caller:
                    if (callerScope == null)
                    {
                        scope = null;
                        return false;
                    }
                    scope = callerScope;
                    return true;
                case ProducerScopeKind.Location:
                    scope = ForLocation(location);
                    return scope != null;
                case ProducerScopeKind.Player:
                    scope = Root;
                    return true;
                default:
                    scope = null;
                    return false;
            }
        }

        // PORTED_RVA: 0x5c90184
        public ProducerScope ForLocation(LocationModel location)
        {
            if (location == null || VisitedLocation != location)
            {
                return null;
            }

            return _location.IsAlive ? _location : null;
        }

        // PORTED_RVA: 0x5c90238
        public ProducerScope ForOwner(LocationObjectModel owner)
        {
            if (owner == null)
            {
                return null;
            }

            if (_ownerScopes.TryGetValue(owner, out ProducerScope existing))
            {
                return existing != null && existing.IsAlive ? existing : null;
            }

            if (_location == null || !_location.IsAlive)
            {
                return null;
            }

            ProducerScope scope = _location.CreateChild(owner);
            _ownerScopes[owner] = scope;
            if (owner is CharacterModel character)
            {
                EndWithCharacter(character, scope);
            }
            return scope;
        }

        // PORTED_RVA: 0x5c9049c
        public void NotifyOwnerGone(LocationObjectModel owner)
        {
            if (owner != null && _ownerScopes.TryGetValue(owner, out ProducerScope scope))
            {
                scope.End();
            }
        }

        // PORTED_RVA: 0x5c90520
        public void NotifyLocationDestroyed(LocationModel location)
        {
            if (location != null && VisitedLocation == location)
            {
                _location?.End();
            }
        }

        // PORTED_RVA: 0x5c90564
        private void ForgetVisit(ProducerScope visit)
        {
            if (_location == visit)
            {
                _location = null;
                _ownerScopes.Clear();
            }
        }

        // PORTED_RVA: 0x5c90354
        private void EndWithCharacter(CharacterModel character, ProducerScope scope)
        {
            // PORTED_RVA: 0x5c906a8
            void OnDied(CharacterModel dead) => NotifyOwnerGone(dead);
            character.Died += OnDied;
            scope.Ended += () => character.Died -= OnDied;
        }

        // PORTED_RVA: 0x5c905e8
        public ProducerScopes()
        {
        }
    }
}
