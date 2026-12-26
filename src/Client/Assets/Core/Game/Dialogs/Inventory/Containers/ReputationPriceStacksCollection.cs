// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.ReputationPriceStacksCollection
using System.Collections.Generic;
using Assets.Core.Game;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    public class ReputationPriceStacksCollection : ControllerBase
    {
        [SerializeField]
        private List<ReputationPriceStack> _stacks;

        // PORTED_RVA: 0x5144aec
        public void Init(GameManager manager)
        {
            foreach (ReputationPriceStack stack in _stacks)
            {
                stack.Init(manager);
            }
        }

        // PORTED_RVA: 0x5144c28
        public void Draw(List<string> stackIds)
        {
            int index = 0;
            if (stackIds.Count == 2)
            {
                _stacks[0].Hide();
                index = 1;
            }
            foreach (string stackId in stackIds)
            {
                _stacks[index].Draw(stackId);
                index++;
            }
            while (index < _stacks.Count)
            {
                _stacks[index].Hide();
                index++;
            }
        }

        // PORTED_RVA: 0x5144e54
        public void Draw(Dictionary<string, string> stackIdsToImages)
        {
            int index = 0;
            if (stackIdsToImages.Count == 2)
            {
                _stacks[0].Hide();
                index = 1;
            }
            foreach (KeyValuePair<string, string> kvp in stackIdsToImages)
            {
                _stacks[index].Draw(kvp.Key, kvp.Value);
                index++;
            }
            while (index < _stacks.Count)
            {
                _stacks[index].Hide();
                index++;
            }
        }

        // PORTED_RVA: 0x514509c
        public override void Dispose()
        {
            foreach (ReputationPriceStack stack in _stacks)
            {
                stack.Dispose();
            }
        }

        // PORTED_RVA: 0x51451d0
        public ReputationPriceStacksCollection()
        {
        }
    }
}
