// PORTED_CLASS: Assets.Core.Models.ZombieContracts.ZombieExplorationContracts.ZombieExplorationContractsModel
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Randoms;
using Assets.Core.Models.Resources;
using Assets.Core.Models.ZombieContracts.ZombieExplorationContracts.Descriptions;
using Extensions;

namespace Assets.Core.Models.ZombieContracts.ZombieExplorationContracts
{
    public class ZombieExplorationContractsModel : global::Assets.Core.Models.Entity.Entity
    {
        private bool _isActive;
        private readonly IRandomModel _random;
        private readonly IResource _timeResource;
        private readonly ZombieExplorationContractsDescription _contractsDescription;
        private readonly Dictionary<int, List<string>> _difficulties = new Dictionary<int, List<string>>(3)
        {
            { 0, new List<string>() },
            { 1, new List<string>() },
            { 2, new List<string>() },
        };

        public event Action Explore;
        public event Action Changed;
        public event Action NewContracts;

        public List<ZombieExplorationContractModel> ActiveContracts { get; }
        public double ResetTs { get; private set; }

        // PORTED_RVA: 0x5b6ece4
        public ZombieExplorationContractsModel(string id, EntityContext context, IDictionary<string, object> initNode)
            : base(id, context)
        {
            _contractsDescription = _context.References.ZombieExplorationContracts;
            _random = _context.Player.RandomModels[_contractsDescription.RandomId];
            ActiveContracts = new List<ZombieExplorationContractModel>();
            IDictionary<string, object> contractsNode = initNode.TryGetNode("contracts");
            if (contractsNode != null)
            {
                foreach (KeyValuePair<string, object> pair in contractsNode)
                {
                    AddContract(pair.Key, (IDictionary<string, object>)pair.Value);
                }
            }

            ResetTs = initNode.GetDouble("reset_ts", 0.0);
            _timeResource = _context.Player.Resources[_contractsDescription.TimeResourceId];
            _context.Player.Resources[_contractsDescription.ResourceId].AmountChanged += ResourceOnAmountChanged;
            _isActive = true;
        }

        // PORTED_RVA: 0x5b6f578
        private void ResourceOnAmountChanged(IResource resource, double oldValue, double newValue)
        {
            Update();
        }

        // PORTED_RVA: 0x5b6f438
        private void AddContract(string key, IDictionary<string, object> initNode)
        {
            ZombieExplorationContractDescription description = _contractsDescription.Contracts[key];
            ActiveContracts.Add(new ZombieExplorationContractModel(key, _context, _random, description, initNode));
        }

        // PORTED_RVA: 0x5b6f834
        public void SelectContract(ZombieExplorationContractModel model)
        {
            _timeResource.SetAmount(_context.TsNow.Now + model.Description.Time);
            model.Select();
            CallChanged();
        }

        // PORTED_RVA: 0x5b6f9d4
        public void CancelSelected()
        {
            foreach (ZombieExplorationContractModel contract in ActiveContracts)
            {
                if (contract.Selected)
                {
                    contract.Cancel();
                    break;
                }
            }

            CallChanged();
        }

        // PORTED_RVA: 0x5b6fb24
        public ValueTuple<bool, bool> ExploreContract(ZombieExplorationContractModel model, Dictionary<string, int> items)
        {
            ValueTuple<bool, bool> result = model.Explore(items);
            Explore?.Invoke();
            CallChanged();
            return result;
        }

        // PORTED_RVA: 0x5b6f57c
        public void Update()
        {
            if (!_isActive)
            {
                return;
            }

            for (int i = 0; i < ActiveContracts.Count; i++)
            {
                ZombieExplorationContractModel contract = ActiveContracts[i];
                if (contract.Selected && !contract.Completed)
                {
                    if (contract.Description.CompleteRequirement.Check(_context.Player))
                    {
                        contract.Complete();
                        CallChanged();
                    }
                    else if ((int)(contract.EndTs - _context.TsNow.Now) <= 0)
                    {
                        contract.Cancel();
                        CallChanged();
                    }
                }
            }

            if (_context.TsNow.Now >= ResetTs)
            {
                SetNewContracts();
            }
        }

        // PORTED_RVA: 0x5b6fb88
        public void SetNewContracts()
        {
            _isActive = false;
            foreach (KeyValuePair<int, List<string>> pair in _difficulties)
            {
                pair.Value.Clear();
            }

            List<string> keys = _contractsDescription.Contracts.Keys.ToList();
            foreach (ZombieExplorationContractModel contract in ActiveContracts)
            {
                if (contract.Selected)
                {
                    contract.Cancel();
                }

                keys.Remove(contract.Id);
            }

            ActiveContracts.Clear();
            foreach (string key in keys)
            {
                ZombieExplorationContractDescription description = _contractsDescription.Contracts[key];
                if (description.Requirement.Check(_context.Player))
                {
                    _difficulties[description.Difficulty].Add(key);
                }
            }

            for (int i = 0; i < 3; i++)
            {
                List<string> list = _difficulties[i];
                string selectedKey = list[_random.FromRange(0, list.Count, true)];
                AddContract(selectedKey, EmptyRaw.Default);
            }

            ResetTs = _context.TsNow.Now + _contractsDescription.ResetTime.Generate(_context.Player);
            CryptoManager.LastChangeTs++;
            CryptoManager.SetDirty();
            _isActive = true;
            NewContracts?.Invoke();
            CallChanged();
        }

        // PORTED_RVA: 0x5b6f9b8
        private void CallChanged()
        {
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x5b704e4
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKey("contracts");
            writer.WriteDictionaryStart();
            bool needNext = false;
            foreach (ZombieExplorationContractModel contract in ActiveContracts)
            {
                if (needNext)
                {
                    writer.NextValue();
                }

                writer.WriteKeyValue(contract.Id, contract);
                needNext = true;
            }

            writer.WriteDictionaryEnd();
            writer.NextValue();
            writer.WriteKeyValue("reset_ts", ResetTs);
            writer.WriteDictionaryEnd();
        }
    }
}
