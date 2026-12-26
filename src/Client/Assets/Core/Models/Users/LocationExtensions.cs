// PORTED_CLASS: Assets.Core.Models.Users.LocationExtensions
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Location;
using Extensions;

namespace Assets.Core.Models.Users
{
    public static class LocationExtensions
    {
        private static HashSet<string> _playerStachesLocations;

        // PORTED_RVA: 0x5f76ef4
        public static bool IsOnItsGlobalPoint(this LocationModel location)
        {
            return location.Description.IsOnItsGlobalPoint(location.Context);
        }

        // PORTED_RVA: 0x5f76f10
        public static bool IsOnItsGlobalPoint(this LocationDescription location, EntityContext context)
        {
            IReadOnlyList<string> levelIds = context.Player.GlobalMapMovement.GlobalMapLocationDescription.LevelIds;
            for (int i = 0; i < levelIds.Count; i++)
            {
                if (levelIds[i] == location.Id)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5f77090
        public static bool IsPlayerStashesLocation(this Player player)
        {
            IReadOnlyList<string> levelIds = player.GlobalMapMovement.GlobalMapLocationDescription.LevelIds;
            int pointId = player.GlobalMapMovement.GlobalMapPointId;
            if ((uint)pointId < (uint)levelIds.Count)
            {
                return GetStashesLocations().Contains(levelIds[pointId]);
            }
            return false;
        }

        // PORTED_RVA: 0x5f77328
        public static bool IsPlayerStashesLocation(this LocationDescription location)
        {
            return GetStashesLocations().Contains(location.Id);
        }

        // PORTED_RVA: 0x5f77200
        private static HashSet<string> GetStashesLocations()
        {
            if (_playerStachesLocations == null)
            {
                _playerStachesLocations = GameManager.Instance.References.ContentViews["player_stashes_locations"].ParamsNode.GetHashSetString("locations");
            }
            return _playerStachesLocations;
        }

        // PORTED_RVA: 0x5f77380
        private static void ResetStatics()
        {
            _playerStachesLocations = null;
        }
    }
}
