using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Tuple;
using Assets.Core.Models.Users;
using Client.Models.References;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.InventoryModels.InventoryItemBehaviour
{
    public class CompositeRandomInventoryItemBehaviour : InventoryItemBehaviour
    {
        private readonly IList<CustomTuple<float, IInventoryItemBehaviour>> _behaviours = new List<CustomTuple<float, IInventoryItemBehaviour>>();

        public CompositeRandomInventoryItemBehaviour(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("behaviours"))
            {
                float weight = node.GetFloat("weight");
                IDictionary<string, object> behaviourNode = node.GetNode("behaviour");
                IInventoryItemBehaviour behaviour = FactoryManager.Factory.Build<IInventoryItemBehaviour>(
                    behaviourNode.GetString("type", ""),
                    new object[] { behaviourNode });
                _behaviours.Add(new CustomTuple<float, IInventoryItemBehaviour>(weight, behaviour));
            }
        }

        public override void Use(Player player, LocationModel location, CharacterModel character, IInventories inventories, References references, IInventoryStack stack)
        {
            float totalWeight = 0f;
            foreach (CustomTuple<float, IInventoryItemBehaviour> item in _behaviours)
            {
                totalWeight += item.Item1;
            }
            float rand = UnityEngine.Random.Range(0f, 1f);
            float accum = 0f;
            for (int i = 0; i < _behaviours.Count; i++)
            {
                CustomTuple<float, IInventoryItemBehaviour> item = _behaviours[i];
                if (i == _behaviours.Count - 1)
                {
                    item.Item2.Use(player, location, character, inventories, references, stack);
                    return;
                }
                accum += item.Item1;
                if (rand <= accum / totalWeight)
                {
                    item.Item2.Use(player, location, character, inventories, references, stack);
                    return;
                }
            }
            throw new Exception();
        }
    }
}
