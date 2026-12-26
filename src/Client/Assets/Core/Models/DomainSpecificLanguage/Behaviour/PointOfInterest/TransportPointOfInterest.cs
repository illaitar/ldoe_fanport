// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest.TransportPointOfInterest
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest
{
    public class TransportPointOfInterest : PointOfInterest
    {
        // PORTED_RVA: 0x46b71c4
        private string _transportId { get; }

        // PORTED_RVA: 0x46b71cc
        private bool _searchInLocation { get; }

        // PORTED_RVA: 0x46b71d4
        private bool _searchInPlayer { get; }

        // PORTED_RVA: 0x46b71dc
        public TransportPointOfInterest(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _transportId = descrNode.GetString("transport_id", "");
            _searchInLocation = descrNode.GetBool("search_in_location", true);
            _searchInPlayer = descrNode.GetBool("search_in_player", true);
        }

        // PORTED_RVA: 0x46b72f8
        protected override Vector3 OnGenerate(Player player, LocationModel location, CharacterModel owner, IArguments arguments = null)
        {
            TransportModel closest = null;
            float minSqrDistance = float.MaxValue;

            foreach (TransportModel transport in GetTransports(player, location))
            {
                if (transport.Id != _transportId)
                {
                    continue;
                }

                float sqrDistance = (owner.Position - transport.Position).sqrMagnitude;
                if (sqrDistance < minSqrDistance)
                {
                    closest = transport;
                    minSqrDistance = sqrDistance;
                }
            }

            if (closest == null)
            {
                return Vector3.one * float.MaxValue;
            }

            return closest.Position;
        }

        // PORTED_RVA: 0x46b7714
        private IEnumerable<TransportModel> GetTransports(Player player, LocationModel location)
        {
            if (_searchInPlayer)
            {
                foreach (TransportModel transport in player.Transport.GetAllTransport())
                {
                    yield return transport;
                }
            }

            if (_searchInLocation)
            {
                foreach (TransportModel transport in location.LocationTransports)
                {
                    yield return transport;
                }
            }
        }
    }
}
