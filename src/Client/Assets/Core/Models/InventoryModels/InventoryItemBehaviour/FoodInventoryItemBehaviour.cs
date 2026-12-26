using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryItemBehaviour
{
    public class FoodInventoryItemBehaviour : InventoryItemBehaviour
    {
        private readonly IAmount _health;
        private readonly int _hunger;
        private readonly int _thirst;
        private readonly int _defecate;
        private readonly int _cold;
        private readonly bool _alwaysUsable;

        public FoodInventoryItemBehaviour(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _health = FactoryManager.Factory.Build<IAmount>(new object[] { descrNode.GetValue("health", 0) });
            _hunger = descrNode.GetInt("hunger");
            _thirst = descrNode.GetInt("thirst");
            _cold = descrNode.GetInt("cold");
            _defecate = descrNode.GetInt("defecate");
            _alwaysUsable = descrNode.GetBool("always_usable");
        }

        public override bool Check(IEntity entity, IArguments arguments = null)
        {
            CharacterModel character = (CharacterModel)arguments.GetEntity("character");
            LimitedResource health = character.Stats.Get<LimitedResource>("health");
            IResource hunger = character.Stats["hunger"];
            IResource thirst = character.Stats["thirst"];
            LimitedResource cold = character.Stats.Get<LimitedResource>("cold");
            if (!base.Check(entity, arguments))
            {
                return false;
            }
            if (character.IsDead)
            {
                return false;
            }
            if (_defecate > 0 || _alwaysUsable)
            {
                return true;
            }
            double healthAmount = _health.Generate(entity, arguments);
            if (healthAmount < 0.0)
            {
                return true;
            }
            if (healthAmount > 0.0 && health.GetAmount() < (double)health.Maximum)
            {
                return true;
            }
            if (_cold < 0)
            {
                return true;
            }
            if (_cold != 0 && cold.GetAmount() > 0.0)
            {
                return true;
            }
            if (_hunger < 0)
            {
                return true;
            }
            if (_hunger != 0 && hunger.GetAmount() > 0.0)
            {
                return true;
            }
            if (_thirst < 0)
            {
                return true;
            }
            if (_thirst != 0 && thirst.GetAmount() > 0.0)
            {
                return true;
            }
            return false;
        }

        public override void Use(Player player, LocationModel location, CharacterModel character, IInventories inventories, References references, IInventoryStack stack)
        {
            IResource health = character.Stats["health"];
            IResource hunger = character.Stats["hunger"];
            IResource thirst = character.Stats["thirst"];
            IResource defecate = character.Stats["defecate"];
            IResource cold = character.Stats["cold"];
            if (!character.IsDead)
            {
                double before = health.GetAmount();
                health.SetAmount(before + _health.Generate(player));
                double after = health.GetAmount();
                SendAnalytics(player.Context, stack, (int)(after - before));
            }
            if (_hunger != 0)
            {
                hunger.SetAmount(hunger.GetAmount() - _hunger);
            }
            if (_thirst != 0)
            {
                thirst.SetAmount(thirst.GetAmount() - _thirst);
            }
            if (_cold != 0)
            {
                cold.SetAmount(cold.GetAmount() - _cold);
            }
            if (_defecate != 0)
            {
                defecate.SetAmount(defecate.GetAmount() + _defecate);
            }
        }

        private void SendAnalytics(IEntityContext context, IInventoryStack stack, int addHealth)
        {
            HashSet<string> tags = stack.GetDescription().Tags;
            string action = tags.Contains("medic")
                ? "medic"
                : (tags.Contains("food") ? "food" : "undefined");
            context.AnalyticsManager.CustomTrack(true, true, "consumable_use", action, stack.Id, addHealth, "");
        }
    }
}
