// PORTED_CLASS: Assets.Core.Models.LocationEventAction.SpawnRaidAvatarLocationEventActionDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.RaidGraph;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Randoms;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.LocationEventAction
{
    public class SpawnRaidAvatarLocationEventActionDescription : LocationEventActionDescription
    {
        protected readonly string _avatar;
        protected readonly string _behaviour;
        protected readonly List<string> _parties;
        protected readonly int _amount;
        protected readonly IReward _reward;
        protected readonly float _dropPercent;
        protected readonly string _locationObjectId;

        // PORTED_RVA: 0x5ce6af0
        public string AvatarId => _avatar;

        // PORTED_RVA: 0x5ce5984
        public SpawnRaidAvatarLocationEventActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _avatar = descrNode.GetString("avatar", "");
            _dropPercent = descrNode.GetFloat("drop_percent", 0f);
            _parties = descrNode.GetStringList("parties");
            _behaviour = descrNode.GetString("behaviour", "");
            _amount = descrNode.GetInt("amount", 1);
            _locationObjectId = descrNode.GetString("location_object_id", "");
            IDictionary<string, object> rewardNode = descrNode.TryGetNode("reward");
            if (rewardNode.Count > 0)
            {
                _reward = FactoryManager.Factory.Build<IReward>(rewardNode.GetString("type", ""), new object[] { rewardNode });
            }
        }

        // PORTED_RVA: 0x5ce6af8
        protected override void OnMake(IEntity player, IEntity location, IArguments arguments)
        {
            RaidGraph raidGraph = (RaidGraph)arguments.GetObject("raid_graph");
            global::Assets.Core.Models.Characters.Characters characters = location.Get<global::Assets.Core.Models.Characters.Characters>("characters");
            LocationModel locationModel = (LocationModel)location;
            IRandomModel random = player.Get<RandomModels>("randoms")["self_raid"];
            for (int i = 0; i < _amount; i++)
            {
                GridNode randomOpennedEmptyGridNode = raidGraph.GetRandomOpennedEmptyGridNode();
                if (randomOpennedEmptyGridNode == null)
                {
                    break;
                }
                Vector3 worldCenterPosition = randomOpennedEmptyGridNode.GetWorldCenterPosition(locationModel);
                Spawn(locationModel, characters, worldCenterPosition, player, Random.value * 360f, random, arguments);
            }
        }

        // PORTED_RVA: 0x5ce6744
        protected void Spawn(LocationModel locationModel, global::Assets.Core.Models.Characters.Characters characters, Vector3 position, IEntity player, float rotation, IRandomModel random, IArguments arguments)
        {
            CharacterModel characterModel = characters.AddAvatar(_avatar, position, locationModel, player, rotation);
            foreach (string party in _parties)
            {
                locationModel.AddToParty(party, characterModel);
            }
            ClearCharacterInventory(characterModel);
            _reward?.Award(characterModel);
            FillInventory(characterModel, (IInventories)arguments.GetObject("inventories"), random);
            if (!string.IsNullOrEmpty(_behaviour))
            {
                characterModel.SetBehaviour(_behaviour);
            }
            if (!string.IsNullOrEmpty(_locationObjectId))
            {
                characterModel.SetLocationObjectId(_locationObjectId);
            }
            characterModel.InitPosition();
        }

        // PORTED_RVA: 0x5ce7334
        protected void FillInventory(CharacterModel character, IInventories inventories, IRandomModel random)
        {
            List<IInventoryCell> list = new List<IInventoryCell>();
            float totalCost = 0f;
            foreach (IInventory inventoryPart in inventories.InventoryParts)
            {
                foreach (IInventoryCell cell in inventoryPart.Cells)
                {
                    if (!cell.IsEmpty())
                    {
                        list.Add(cell);
                        totalCost += cell.Stack.GetCost();
                    }
                }
            }
            float targetCost = totalCost * _dropPercent;
            if (targetCost <= 0f)
            {
                return;
            }
            float currentCost = 0f;
            while (list.Count > 0 && currentCost < targetCost)
            {
                int index = random.FromRange(0, list.Count);
                IInventoryCell cell = list[index];
                float cost = cell.Stack.GetCost();
                character.Inventories.Add(cell.Stack);
                cell.Clear();
                list.RemoveAt(index);
                currentCost += cost;
            }
        }

        // PORTED_RVA: 0x5ce6e78
        private void ClearCharacterInventory(CharacterModel character)
        {
            foreach (IInventory inventoryPart in character.Inventories.InventoryParts)
            {
                if (!(inventoryPart.Id != "equip"))
                {
                    continue;
                }
                foreach (IInventoryCell cell in inventoryPart.Cells)
                {
                    if (!cell.IsEmpty())
                    {
                        cell.Clear();
                    }
                }
            }
        }
    }
}
