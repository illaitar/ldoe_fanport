// PORTED_CLASS: Assets.Core.Models.ZombieContracts.ZombieExplorationContracts.ZombieExplorationContractModel
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.Randoms;
using Assets.Core.Models.ZombieContracts.Descriptions;
using Assets.Core.Models.ZombieContracts.ZombieExplorationContracts.Descriptions;
using Extensions;

namespace Assets.Core.Models.ZombieContracts.ZombieExplorationContracts
{
    public class ZombieExplorationContractModel : global::Assets.Core.Models.Entity.Entity, IZombieContractModel
    {
        private readonly IRandomModel _random;

        public bool Selected { get; private set; }
        public bool Completed { get; private set; }
        public bool Explored { get; private set; }
        public double EndTs { get; private set; }
        public ZombieExplorationContractDescription Description { get; }

        // PORTED_RVA: 0x5b6d978
        public ZombieContractDescription GetDescription()
        {
            return Description;
        }

        // PORTED_RVA: 0x5b6d980
        public ZombieExplorationContractModel(
            string id,
            EntityContext context,
            IRandomModel random,
            ZombieExplorationContractDescription description,
            IDictionary<string, object> initNode)
            : base(id, context)
        {
            _random = random;
            Description = description;
            Selected = initNode.GetBool("selected", false);
            Completed = initNode.GetBool("completed", false);
            Explored = initNode.GetBool("explored", false);
            EndTs = initNode.GetDouble("end_ts", 0.0);
        }

        // PORTED_RVA: 0x5b6dad0
        public void Select()
        {
            Selected = true;
            EndTs = _context.TsNow.Now + Description.Time;
            Description.StartReward.Award(_context.Player);
            MarkChanged();
        }

        // PORTED_RVA: 0x5b6dcf8
        public void Complete()
        {
            Completed = true;
            Description.CompleteReward.Award(_context.Player);
            MarkChanged();
        }

        // PORTED_RVA: 0x5b6ddcc
        public ValueTuple<bool, bool> Explore(Dictionary<string, int> items)
        {
            Selected = false;
            Completed = false;
            Explored = true;
            IInventories inventories = _context.Player.Character.Inventories;
            Descriptions<ZombieExplorationRecipeDescription> recipes = _context.References.ZombieExplorationContracts.Recipes[Description.RecipeId];
            int totalPercent = 0;
            int totalCount = 0;
            foreach (KeyValuePair<string, int> pair in items)
            {
                ZombieExplorationRecipeDescription recipe = recipes[pair.Key];
                totalCount += pair.Value;
                totalPercent += recipe.Percent * pair.Value;
                inventories.RemoveStackAmount(pair.Key, pair.Value);
            }

            global::Assets.Core.Models.Arguments.Arguments arguments = new global::Assets.Core.Models.Arguments.Arguments();
            arguments.Set("count", totalCount);
            arguments.Set("percent", totalPercent);
            int roll = _random.FromRange(0, 101, true);
            bool success = roll <= totalPercent;
            bool over = false;
            if (success)
            {
                over = totalPercent > 100;
                arguments.Set("over", over);
                Description.ExplorationReward.Award(_context.Player, arguments);
            }
            else
            {
                Description.ExplorationFailReward.Award(_context.Player, arguments);
            }

            MarkChanged();
            return new ValueTuple<bool, bool>(success, over);
        }

        // PORTED_RVA: 0x5b6e3d4
        public void Cancel()
        {
            Selected = false;
            Completed = false;
            Description.CancelReward.Award(_context.Player);
            MarkChanged();
        }

        // PORTED_RVA: 0x5b6dc30
        private void MarkChanged()
        {
            CryptoManager.LastChangeTs++;
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5b6e4a4
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            bool needNext = false;
            if (Selected)
            {
                writer.WriteKeyValue("selected", Selected);
                needNext = true;
            }

            if (Completed)
            {
                if (needNext)
                {
                    writer.NextValue();
                }

                writer.WriteKeyValue("completed", Completed);
                needNext = true;
            }

            if (Explored)
            {
                if (needNext)
                {
                    writer.NextValue();
                }

                writer.WriteKeyValue("explored", Explored);
                needNext = true;
            }

            if (EndTs > 0.0)
            {
                if (needNext)
                {
                    writer.NextValue();
                }

                writer.WriteKeyValue("end_ts", EndTs);
            }

            writer.WriteDictionaryEnd();
        }
    }
}
