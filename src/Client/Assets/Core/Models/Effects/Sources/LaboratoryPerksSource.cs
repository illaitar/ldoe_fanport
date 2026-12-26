// PORTED_CLASS: Assets.Core.Models.Effects.Sources.LaboratoryPerksSource
using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.Laboratory;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.Effects.Sources
{
    public class LaboratoryPerksSource : IActivePerkSource
    {
        private readonly GameManager _manager;
        private readonly Dictionary<string, string> _activeLaboratoryPerksBySector = new Dictionary<string, string>();
        private LaboratoryTerminalPerksDescription _laboratoryDescription;
        private TerminalPerksViewModel _laboratoryViewModel;
        private PlayerStorageModel _laboratoryStorage;
        private bool _laboratoryActive;
        private Action<ActiveItemPerkInfo> _onActivated;
        private Action<string, int> _onEnded;

        // PORTED_RVA: 0x5ddf6c8
        public LaboratoryPerksSource(GameManager manager)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x5de72e8
        public void Attach(Action<ActiveItemPerkInfo> onActivated, Action<string, int> onEnded)
        {
            _onActivated = onActivated;
            _onEnded = onEnded;
            _laboratoryDescription = _manager.References.LaboratoryTerminalPerksDescription;
            _laboratoryStorage = _manager.Player.PlayerStorages.GetModel(_laboratoryDescription.StorageId);
            _laboratoryViewModel = new TerminalPerksViewModel(_manager, _laboratoryStorage, _laboratoryDescription);
            _laboratoryActive = CheckLaboratoryActive();
            if (!_laboratoryActive)
            {
                return;
            }
            RefreshLaboratoryPerks(false);
            _laboratoryStorage.StorageChanged += OnLaboratoryStorageChanged;
        }

        // PORTED_RVA: 0x5de7a78
        public void Detach()
        {
            if (_laboratoryActive)
            {
                _laboratoryStorage.StorageChanged -= OnLaboratoryStorageChanged;
            }
            _activeLaboratoryPerksBySector.Clear();
            _laboratoryActive = false;
            _laboratoryViewModel = null;
            _laboratoryStorage = null;
            _laboratoryDescription = null;
        }

        // PORTED_RVA: 0x5de7b60
        public void AddActive(List<ActiveItemPerkInfo> buffer)
        {
            foreach (string perkId in _activeLaboratoryPerksBySector.Values)
            {
                buffer.Add(BuildLaboratoryPerkInfo(perkId));
            }
        }

        // PORTED_RVA: 0x5de7490
        private bool CheckLaboratoryActive()
        {
            IDictionary<string, object> requirementNode = _manager.References.ContentViews["laboratory_perks"].ParamsNode.GetNode("activate_requirement");
            string type = requirementNode.GetString("type", string.Empty);
            IRequirement requirement = FactoryManager.Factory.Build<IRequirement>(type, new object[] { requirementNode });
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddEntity("player", _manager.Player);
            return requirement.Check(_manager.Player, arguments);
        }

        // PORTED_RVA: 0x5de7ea4
        private void OnLaboratoryStorageChanged()
        {
            RefreshLaboratoryPerks(true);
        }

        // PORTED_RVA: 0x5de774c
        private void RefreshLaboratoryPerks(bool fireEvents)
        {
            foreach (string sectorId in _laboratoryDescription.Sectors.Keys)
            {
                bool hasPerk = _laboratoryViewModel.TryGetSectorPerkId(sectorId, out string perkId)
                    && _laboratoryDescription.TryGetPerkDescription(perkId, out _);

                if (_activeLaboratoryPerksBySector.TryGetValue(sectorId, out string oldPerkId))
                {
                    if (hasPerk && oldPerkId == perkId)
                    {
                        continue;
                    }
                    _activeLaboratoryPerksBySector.Remove(sectorId);
                    if (fireEvents)
                    {
                        _onEnded(oldPerkId, 0);
                    }
                }

                if (hasPerk)
                {
                    _activeLaboratoryPerksBySector[sectorId] = perkId;
                    if (fireEvents)
                    {
                        _onActivated(BuildLaboratoryPerkInfo(perkId));
                    }
                }
            }
        }

        // PORTED_RVA: 0x5de7d6c
        private ActiveItemPerkInfo BuildLaboratoryPerkInfo(string perkId)
        {
            _laboratoryDescription.TryGetPerkDescription(perkId, out PerkDescription description);
            ActivePerkView view = description != null
                ? new ActivePerkView(description.Icon, description.Name, description.Description, description.DescriptionParameters)
                : null;
            return new ActiveItemPerkInfo(perkId, 0, 0.0, 0.0, 0.0, ItemPerkGroup.General, view, true);
        }
    }
}
