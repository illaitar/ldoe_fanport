// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapPoint.GlobalMapLocationPointsContainer
using System.Collections.Generic;
using Assets.Core.Manager;
using Extensions;
using Utils;

namespace Assets.Core.Game.GlobalMap.GlobalMapPoint
{
    public class GlobalMapLocationPointsContainer : GlobalMapPointListView<GlobalMapLocationPointContainer>
    {
        public List<TierLocationPoints> TierLocations;

        private readonly Dictionary<string, GlobalMapLocationPointContainer> _locationsDictionary = new Dictionary<string, GlobalMapLocationPointContainer>();

        private GameManager _manager;

        private TiersViewDescription _view;

        // PORTED_RVA: 0x4857ccc
        public override void Init(GameManager manager)
        {
            _manager = manager;
            _view = new TiersViewDescription(_manager.References.ContentViews["tiers"].ParamsNode);
            foreach (TierLocationPoints tierLocation in TierLocations)
            {
                foreach (MapLocation locationPoint in tierLocation.LocationPoints)
                {
                    _locationsDictionary[locationPoint.Id] = locationPoint.PointContainer;
                }
            }
            UpdateTiers();
        }

        // PORTED_RVA: 0x48583a4
        private void UpdateTiers()
        {
            foreach (TierLocationPoints tierLocation in TierLocations)
            {
                foreach (MapLocation locationPoint in tierLocation.LocationPoints)
                {
                    _locationsDictionary[locationPoint.Id] = locationPoint.PointContainer;
                }
                TierViewDescription tierViewDescription = _view.Tiers[tierLocation.TierId];
                bool flag = _manager.References.Requirements[tierViewDescription.RequirementId].Requirement.Check(_manager.Player);
                tierLocation.Root.SetSafeActive(flag);
                if (flag)
                {
                    if (tierLocation.TierId == "initial_tier")
                    {
                        LdoePlayerPrefs.SetInt(tierLocation.TierId, 1);
                        if (tierLocation.Animation != null)
                        {
                            tierLocation.Animation.transform.localScale = tierLocation.Animation.To;
                        }
                    }
                    else if (LdoePlayerPrefs.GetInt(tierLocation.TierId) == 0)
                    {
                        LdoePlayerPrefs.SetInt(tierLocation.TierId, 1);
                        if (tierLocation.Animation != null)
                        {
                            tierLocation.Animation.transform.localScale = tierLocation.Animation.From;
                            tierLocation.Animation.Play();
                            _manager.SoundManager.PlaySound("sounds_other_open_new_zone");
                        }
                    }
                }
                foreach (MapLocation locationPoint in tierLocation.LocationPoints)
                {
                    if (locationPoint.Id == "NewBase" && locationPoint.PointContainer != null)
                    {
                        locationPoint.PointContainer.gameObject.SetSafeActive(false);
                    }
                }
            }
        }

        // PORTED_RVA: 0x48589a0
        public override GlobalMapLocationPointContainer Get(string id = null)
        {
            return _locationsDictionary[id];
        }

        // PORTED_RVA: 0x4853b54
        public bool IsContains(string id)
        {
            return _locationsDictionary.ContainsKey(id);
        }

        // PORTED_RVA: 0x48589f8
        public GlobalMapLocationPointsContainer()
        {
        }
    }
}
