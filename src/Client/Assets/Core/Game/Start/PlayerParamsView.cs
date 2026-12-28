// PORTED_CLASS: Assets.Core.Game.Start.PlayerParamsView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Globalization;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using LdoeClient.Models;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Start
{
    public sealed class PlayerParamsView : VisualElement
    {
        [Serializable]
        public new sealed class UxmlSerializedData : VisualElement.UxmlSerializedData
        {
            // PORTED_RVA: 0x48154d4
            public override object CreateInstance()
            {
                return new PlayerParamsView();
            }

            // PORTED_RVA: 0x4815528
            public UxmlSerializedData()
            {
            }
        }

        private const string BadValueClassName = "player-params__value--bad";
        private const float BadPercent = 0.2f;
        private VisualElement _healthItem;
        private Label _healthLabel;
        private VisualElement _energyItem;
        private Label _energyLabel;
        private VisualElement _hungerItem;
        private Label _hungerLabel;
        private VisualElement _thirstItem;
        private Label _thirstLabel;

        // PORTED_RVA: 0x4814d7c
        public VisualElement HealthItem => _healthItem ??= this.Q<VisualElement>("health-item");

        // PORTED_RVA: 0x4814e28
        public Label HealthLabel => _healthLabel ??= this.Q<Label>("health-label");

        // PORTED_RVA: 0x4815324
        public VisualElement EnergyItem => _energyItem ??= this.Q<VisualElement>("energy-item");

        // PORTED_RVA: 0x48153d0
        public Label EnergyLabel => _energyLabel ??= this.Q<Label>("energy-label");

        // PORTED_RVA: 0x4814f78
        public VisualElement HungerItem => _hungerItem ??= this.Q<VisualElement>("hunger-item");

        // PORTED_RVA: 0x4815024
        public Label HungerLabel => _hungerLabel ??= this.Q<Label>("hunger-label");

        // PORTED_RVA: 0x48150d0
        public VisualElement ThirstItem => _thirstItem ??= this.Q<VisualElement>("thirst-item");

        // PORTED_RVA: 0x481517c
        public Label ThirstLabel => _thirstLabel ??= this.Q<Label>("thirst-label");

        // PORTED_RVA: 0x48125cc
        public void Init(Player player, Framework.Legacy.Ecs.Resource.IResource energyResource)
        {
            LimitedResource health = player.Character.Stats.Get<LimitedResource>("health");
            double healthAmount = health.GetAmount() <= 0.0 ? health.Maximum : health.GetAmount();
            ConsumableResource hunger = player.Character.Stats.Get<ConsumableResource>("hunger");
            int hungerValue = (int)(hunger.Maximum - hunger.GetAmount());
            ConsumableResource thirst = player.Character.Stats.Get<ConsumableResource>("thirst");
            int thirstValue = (int)(thirst.Maximum - thirst.GetAmount());
            SetValue(HealthItem, HealthLabel, healthAmount.ToString(CultureInfo.InvariantCulture), healthAmount / health.Maximum);
            SetValue(HungerItem, HungerLabel, hungerValue.ToString(), (float)hungerValue / hunger.Maximum);
            SetValue(ThirstItem, ThirstLabel, thirstValue.ToString(), (float)thirstValue / thirst.Maximum);
            ShowEnergy(energyResource);
        }

        // PORTED_RVA: 0x4811f18
        public void Init(SyncPlayerScreenValue playerScreenValue)
        {
            double healthAmount = playerScreenValue.Health > 0 ? playerScreenValue.Health : playerScreenValue.MaxHealth;
            SetValue(HealthItem, HealthLabel, healthAmount.ToString(CultureInfo.InvariantCulture), healthAmount / playerScreenValue.MaxHealth);
            SetValue(HungerItem, HungerLabel, playerScreenValue.Hunger.ToString(), (float)playerScreenValue.Hunger / playerScreenValue.MaxHunger);
            SetValue(ThirstItem, ThirstLabel, playerScreenValue.Thirst.ToString(), (float)playerScreenValue.Thirst / playerScreenValue.MaxThirst);
            LoadingScreenRoot.SetActive(EnergyItem, false);
        }

        // PORTED_RVA: 0x4815228
        public void ShowEnergy(Framework.Legacy.Ecs.Resource.IResource resource)
        {
            LoadingScreenRoot.SetActive(EnergyItem, true);
            EnergyLabel.text = resource.Amount.ToString();
        }

        // PORTED_RVA: 0x4814ed4
        private static void SetValue(VisualElement item, Label label, string text, double percent)
        {
            LoadingScreenRoot.SetActive(item, true);
            label.text = text;
            label.EnableInClassList(BadValueClassName, percent <= BadPercent);
        }

        // PORTED_RVA: 0x481547c
        public PlayerParamsView()
        {
        }
    }
}
