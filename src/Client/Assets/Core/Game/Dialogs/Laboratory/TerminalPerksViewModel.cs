// PORTED_CLASS: Assets.Core.Game.Dialogs.Laboratory.TerminalPerksViewModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Randoms;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Dialogs.Laboratory
{
    public class TerminalPerksViewModel
    {
        private GameManager _gameManager;
        private IRandomModel _random;
        private string _possiblePerksParameter = "possible_perks";
        private string _perkIdParameter = "perk_id";
        private string _perksHistoryParameter = "perks_history";
        private string _sectorsParameter = "sectors";
        private string _threatIdParameter = "threat_id";
        private string _threatHistoryParameter = "threats_history";
        private Arguments _arguments;

        // PORTED_RVA: 0x4fd5b94
        private PlayerStorageModel Storage { get; }

        // PORTED_RVA: 0x4fd5b9c
        private LaboratoryTerminalPerksDescription LaboratoryTerminalPerksDescription { get; }

        // PORTED_RVA: 0x4fcf178
        public TerminalPerksViewModel(GameManager gameManager, PlayerStorageModel storage, LaboratoryTerminalPerksDescription laboratoryTerminalPerksDescription)
        {
            _gameManager = gameManager;
            Storage = storage;
            LaboratoryTerminalPerksDescription = laboratoryTerminalPerksDescription;
            _random = _gameManager.Player.RandomModels["laboratory_random"];
            _arguments = new Arguments();
            _arguments.Set<IEntity>("player", _gameManager.Player);
        }

        // PORTED_RVA: 0x4fd5ba4
        private Arguments GetArguments()
        {
            _arguments.Set<IEntity>("location", _gameManager.LocationsManager.Current);
            return _arguments;
        }

        // PORTED_RVA: 0x4fd3dfc
        public void SetSectorPerk(string sectorId, string perkId)
        {
            GetSectorData(sectorId)[_perkIdParameter] = perkId;
            Storage.SetChanged();
        }

        // PORTED_RVA: 0x4fd21dc
        public void SetSectorThreat(string sectorId, string threatId)
        {
            GetSectorData(sectorId)[_threatIdParameter] = threatId;
            Storage.SetChanged();
        }

        // PORTED_RVA: 0x4fcf7d8
        public bool TryGetSectorPerkId(string sectorId, out string perkId)
        {
            perkId = GetSectorData(sectorId).GetString(_perkIdParameter, string.Empty);
            return !string.IsNullOrEmpty(perkId);
        }

        // PORTED_RVA: 0x4fd09f0
        public List<string> GetAvailablePerks(string sectorId)
        {
            IDictionary<string, object> sectorData = GetSectorData(sectorId);
            List<string> list = sectorData.GetStringList(_possiblePerksParameter);
            if (list.Count == 0)
            {
                list = SelectPerks(sectorId);
                sectorData[_possiblePerksParameter] = list;
            }
            return list;
        }

        // PORTED_RVA: 0x4fd4aa8
        public List<string> ReselectAvailablePerks(string sectorId)
        {
            IDictionary<string, object> sectorData = GetSectorData(sectorId);
            List<string> list = SelectPerks(sectorId);
            sectorData[_possiblePerksParameter] = list;
            return list;
        }

        // PORTED_RVA: 0x4fd66a0
        private void ClearSectorPerksHistory(string sectorId, IList<string> elements)
        {
            foreach (string element in elements)
            {
                ClearSectorPerksHistory(sectorId, element);
            }
            Storage.SetChanged();
        }

        // PORTED_RVA: 0x4fd6960
        private void ClearSectorPerksHistory(string sectorId, string element)
        {
            IDictionary<string, object> sectorData = GetSectorData(sectorId);
            if (!sectorData.ContainsKey(_perksHistoryParameter))
            {
                sectorData[_perksHistoryParameter] = new List<string>();
            }
            List<string> history = sectorData.GetStringList(_perksHistoryParameter);
            history.Remove(element);
            sectorData[_perksHistoryParameter] = history;
        }

        // PORTED_RVA: 0x4fd6b78
        private void RegisterSectorPerkHistory(string sectorId, List<string> perks)
        {
            foreach (string perk in perks)
            {
                RegisterSectorPerkHistory(sectorId, perk);
            }
        }

        // PORTED_RVA: 0x4fd6cb0
        private void RegisterSectorPerkHistory(string sectorId, string perk)
        {
            IDictionary<string, object> sectorData = GetSectorData(sectorId);
            if (!sectorData.ContainsKey(_perksHistoryParameter))
            {
                List<string> list = new List<string> { perk };
                sectorData[_perksHistoryParameter] = list;
                return;
            }
            List<string> history = sectorData.GetStringList(_perksHistoryParameter);
            history.Add(perk);
            sectorData[_perksHistoryParameter] = history;
        }

        // PORTED_RVA: 0x4fd6f78
        private List<string> GetPerksHistory(string sectorId)
        {
            IDictionary<string, object> sectorData = GetSectorData(sectorId);
            if (!sectorData.ContainsKey(_perksHistoryParameter))
            {
                List<string> list = new List<string>();
                sectorData[_perksHistoryParameter] = list;
                return list;
            }

            if (sectorData.TryGetValue(_perksHistoryParameter, out object raw) && raw is IList<object> objList)
            {
                List<string> result = new List<string>();
                foreach (object item in objList)
                {
                    result.Add(Convert.ToString(item));
                }
                return result;
            }
            return new List<string>(0);
        }

        // PORTED_RVA: 0x4fd7108
        private List<string> GetThreatsHistory(string sectorId)
        {
            IDictionary<string, object> sectorData = GetSectorData(sectorId);
            if (!sectorData.ContainsKey(_threatHistoryParameter))
            {
                List<string> list = new List<string>();
                sectorData[_threatHistoryParameter] = list;
                return list;
            }

            if (sectorData.TryGetValue(_threatHistoryParameter, out object raw) && raw is IList<object> objList)
            {
                List<string> result = new List<string>();
                foreach (object item in objList)
                {
                    result.Add(Convert.ToString(item));
                }
                return result;
            }
            return new List<string>(0);
        }

        // PORTED_RVA: 0x4fd5e38
        private List<string> SelectPerks(string sectorId)
        {
            List<string> selectedPerks = new List<string>();
            HashSet<string> validPerks = new HashSet<string>();
            HashSet<string> invalidPerks = new HashSet<string>();
            List<string> activatedPerks = GetActivatedSectorsPerks();

            for (int i = 0; i < LaboratoryTerminalPerksDescription.PerksInRow; i++)
            {
                GroupDescription groupDesc = ViewHelpers.CalculateRandomItemByWeight(
                    LaboratoryTerminalPerksDescription.Sectors[sectorId].PerksGroups,
                    groupData => groupData.Weight,
                    _random);
                List<string> groupPerks = LaboratoryTerminalPerksDescription.PerksGroups[groupDesc.Group];

                foreach (string perkId in groupPerks)
                {
                    if (validPerks.Contains(perkId) || invalidPerks.Contains(perkId))
                    {
                        continue;
                    }

                    if (LaboratoryTerminalPerksDescription.TryGetPerkDescription(perkId, out PerkDescription perkDesc)
                        && _gameManager.References.Requirements[perkDesc.RequirementId].Requirement.Check(_gameManager.Player, GetArguments()))
                    {
                        validPerks.Add(perkId);
                    }
                    else
                    {
                        invalidPerks.Add(perkId);
                    }
                }

                List<string> perksHistory = GetPerksHistory(sectorId);
                List<string> candidates = groupPerks
                    .Except(perksHistory)
                    .Except(activatedPerks)
                    .Except(invalidPerks)
                    .ToList();

                if (candidates.Count == 0)
                {
                    List<string> clearList = groupPerks
                        .Except(selectedPerks)
                        .Except(activatedPerks)
                        .Except(invalidPerks)
                        .ToList();
                    ClearSectorPerksHistory(sectorId, clearList);
                    RegisterSectorPerkHistory(sectorId, selectedPerks);
                    candidates = clearList;
                }

                string chosenPerk = ViewHelpers.CalculateRandomItemByWeight(candidates, _ => 1f, _random);
                RegisterSectorPerkHistory(sectorId, chosenPerk);
                selectedPerks.Add(chosenPerk);
            }

            return selectedPerks;
        }

        // PORTED_RVA: 0x4fd1a64
        public string SelectSectorThreat(string sectorId)
        {
            HashSet<string> validThreats = new HashSet<string>();
            HashSet<string> invalidThreats = new HashSet<string>();

            GroupDescription groupDesc = ViewHelpers.CalculateRandomItemByWeight(
                LaboratoryTerminalPerksDescription.Sectors[sectorId].ThreatsGroups,
                groupData => groupData.Weight,
                _random);
            List<string> groupThreats = LaboratoryTerminalPerksDescription.ThreatsGroups[groupDesc.Group];

            foreach (string threatId in groupThreats)
            {
                if (validThreats.Contains(threatId) || invalidThreats.Contains(threatId))
                {
                    continue;
                }

                if (LaboratoryTerminalPerksDescription.TryGetThreatDescription(threatId, out ThreatDescription threatDesc)
                    && _gameManager.References.Requirements[threatDesc.RequirementId].Requirement.Check(_gameManager.Player, GetArguments()))
                {
                    validThreats.Add(threatId);
                }
                else
                {
                    invalidThreats.Add(threatId);
                }
            }

            List<string> threatsHistory = GetThreatsHistory(sectorId);
            Dictionary<string, string> activatedThreats = GetActivatedSectorsThreats();
            List<string> candidates = groupThreats
                .Except(threatsHistory)
                .Except(activatedThreats.Values)
                .Except(invalidThreats)
                .ToList();

            if (candidates.Count == 0)
            {
                ClearSectorThreatsHistory(sectorId, groupThreats);
                candidates = groupThreats
                    .Except(activatedThreats.Values)
                    .Except(invalidThreats)
                    .ToList();
                RegisterThreatHistory(activatedThreats);
            }

            string chosenThreat = ViewHelpers.CalculateRandomItemByWeight(candidates, _ => 1f, null);
            RegisterThreatHistory(sectorId, chosenThreat);
            return chosenThreat;
        }

        // PORTED_RVA: 0x4fd7680
        private void ClearSectorThreatsHistory(string sectorId, List<string> threats)
        {
            IDictionary<string, object> sectorData = GetSectorData(sectorId);
            if (!sectorData.ContainsKey(_threatHistoryParameter))
            {
                sectorData[_threatHistoryParameter] = new List<string>();
            }
            List<string> history = sectorData.GetStringList(_threatHistoryParameter);
            foreach (string threat in threats)
            {
                history.Remove(threat);
            }
            sectorData[_threatHistoryParameter] = history;
            Storage.SetChanged();
        }

        // PORTED_RVA: 0x4fd79a8
        private void RegisterThreatHistory(Dictionary<string, string> activatedThreats)
        {
            foreach (KeyValuePair<string, string> kvp in activatedThreats)
            {
                RegisterThreatHistory(kvp.Key, kvp.Value);
            }
        }

        // PORTED_RVA: 0x4fd7af4
        private void RegisterThreatHistory(string sectorId, string threatId)
        {
            IDictionary<string, object> sectorData = GetSectorData(sectorId);
            if (!sectorData.ContainsKey(_threatHistoryParameter))
            {
                List<string> list = new List<string> { threatId };
                sectorData[_threatHistoryParameter] = list;
                return;
            }
            List<string> history = sectorData.GetStringList(_threatHistoryParameter);
            history.Add(threatId);
            sectorData[_threatHistoryParameter] = history;
        }

        // PORTED_RVA: 0x4fd19d4
        public bool TryGetSectorThreat(string sectorId, out string threatId)
        {
            threatId = GetSectorData(sectorId).GetString(_threatIdParameter, string.Empty);
            return !string.IsNullOrEmpty(threatId);
        }

        // PORTED_RVA: 0x4fd22b8
        public Dictionary<string, bool> CalculateSectorsAvailability()
        {
            Dictionary<string, bool> result = new Dictionary<string, bool>();
            foreach (KeyValuePair<string, SectorDescription> kvp in LaboratoryTerminalPerksDescription.Sectors)
            {
                bool available = _gameManager.References.Requirements[kvp.Value.AvailabilityRequirementId]
                    .Requirement.Check(_gameManager.Player, GetArguments());
                result.Add(kvp.Key, available);
            }
            return result;
        }

        // PORTED_RVA: 0x4fd7298
        private List<string> GetActivatedSectorsPerks()
        {
            List<string> list = new List<string>();
            foreach (KeyValuePair<string, SectorDescription> kvp in LaboratoryTerminalPerksDescription.Sectors)
            {
                if (TryGetSectorPerkId(kvp.Key, out string perkId))
                {
                    list.Add(perkId);
                }
            }
            return list;
        }

        // PORTED_RVA: 0x4fd74ac
        private Dictionary<string, string> GetActivatedSectorsThreats()
        {
            Dictionary<string, string> dict = new Dictionary<string, string>();
            foreach (KeyValuePair<string, SectorDescription> kvp in LaboratoryTerminalPerksDescription.Sectors)
            {
                if (TryGetSectorThreat(kvp.Key, out string threatId))
                {
                    dict.Add(kvp.Key, threatId);
                }
            }
            return dict;
        }

        // PORTED_RVA: 0x4fd5c58
        private IDictionary<string, object> GetSectorData(string sectorId)
        {
            if (!Storage.PropertiesNode.ContainsKey(_sectorsParameter))
            {
                Storage.PropertiesNode[_sectorsParameter] = Storage.PropertiesNode.GetOrCreateNode(_sectorsParameter);
            }
            IDictionary<string, object> sectors = Storage.PropertiesNode.GetNode(_sectorsParameter);
            if (!sectors.ContainsKey(sectorId))
            {
                sectors[sectorId] = sectors.GetOrCreateNode(sectorId);
            }
            return sectors.GetNode(sectorId);
        }
    }
}
