using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Game.GlobalMap.Models.GlobalMapEvent;
using Assets.Core.Manager.Requests;
using Assets.Core.Models.RaidLocations;
using Assets.Core.Models.Randoms;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Extensions;
using fastJSON;

namespace Assets.Core.Manager
{
    public class PvpLocationLoader
    {
        private readonly GameManager _manager;
        private readonly GlobalMapSiegeViewDescription _siegeViewDescription;
        private readonly Player _player;
        private readonly IGlobalMapEvent _globalMapEvent;
        private readonly IResource _locationLoadedFlag;
        private readonly IRandomModel _pvpLocationsRandom;

        public event Action<PvpLocationLoader> Completed;
        public event Action<PvpLocationLoader> Failed;

        public PvpLocationLoader(GameManager manager, GlobalMapSiegeViewDescription siegeViewDescription)
        {
            _manager = manager;
            _siegeViewDescription = siegeViewDescription;
            _player = manager.Player;
            _pvpLocationsRandom = _player.Get<RandomModels>("randoms")["pvp_location_random"];
            _globalMapEvent = _player.GlobalMapMovement.Events[siegeViewDescription.Event];
            _locationLoadedFlag = _player.Resources[siegeViewDescription.Resource];
        }

        public bool CheckLoad()
        {
            return _globalMapEvent.IsVisible && _locationLoadedFlag.GetAmount() == 0.0;
        }

        public void Load()
        {
            RaidLocationsCategoryDescription category = GetAvailableRaidLocationsCategory();
            if (category != null)
            {
                Load(category.Id, GetRandomPvpLocationId(category));
            }
        }

        public void Load(string categoryId, string locationId)
        {
            _manager.RequestManager.SendGetRequest(0f, _manager.RaidLocationsUrl, categoryId + "/" + locationId, null, null, OnRequestCompleted, OnRequestFailed, true);
        }

        private RaidLocationsCategoryDescription GetAvailableRaidLocationsCategory()
        {
            return _manager.LocationsManager.GlobalMap.Description.RaidLocationsCategories.FirstOrDefault(category => category.Requirement.Check(_manager.Player));
        }

        private string GetRandomPvpLocationId(RaidLocationsCategoryDescription category)
        {
            _pvpLocationsRandom.DeactivateTempState(false);
            string id = _pvpLocationsRandom.FromRange(0, category.Count, true).ToString();
            _pvpLocationsRandom.DeactivateTempState(true);
            return id;
        }

        private void CompleteLoading(IDictionary<string, object> data)
        {
            IDictionary<string, object> raidNode = data.GetNode("raid");
            IDictionary<string, object> locationNode = raidNode.GetNode("location");
            string name = raidNode.GetString("name", "");
            _manager.LocationsManager.SetPvpLocation(_siegeViewDescription.Location, locationNode, _siegeViewDescription.Event, name);
            CallCompleted();
        }

        private void OnRequestCompleted(Request request, string response)
        {
            IDictionary<string, object> data = (IDictionary<string, object>)JSON.Parse(response, true);
            if (data == null)
            {
                CallFailed();
                return;
            }

            CompleteLoading(data);
        }

        private void OnRequestFailed(Request request, string error)
        {
            if (!string.IsNullOrEmpty(error))
            {
                CallFailed();
            }
        }

        private void CallFailed()
        {
            Failed?.Invoke(this);
        }

        private void CallCompleted()
        {
            Completed?.Invoke(this);
        }
    }
}
