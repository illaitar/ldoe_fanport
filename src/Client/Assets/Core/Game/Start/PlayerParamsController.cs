// PORTED_CLASS: Assets.Core.Game.Start.PlayerParamsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Globalization;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Extensions;
using LdoeClient.Models;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Start
{
    public class PlayerParamsController : ControllerBase
    {
        public Color BadColor;
        public Color GoodColor;
        [Space]
        public GameObject HealthGO;
        public GameObject EnergyGO;
        public GameObject HungerGO;
        public GameObject ThirstGO;
        [Space]
        public CustomText HealthLabel;
        public CustomText EnergyLabel;
        public CustomText HungerLabel;
        public CustomText ThirstLabel;

        // PORTED_RVA: 0x48143dc
        public void Init(Player player, Framework.Legacy.Ecs.Resource.IResource snergyResource)
        {
            LimitedResource health = player.Resources.Get<LimitedResource>("health");
            double healthAmount = health.GetAmount() <= 0.0 ? health.Maximum : health.GetAmount();
            ConsumableResource hunger = player.Resources.Get<ConsumableResource>("hunger");
            int hungerValue = (int)(hunger.Maximum - hunger.GetAmount());
            string hungerText = hungerValue.ToString();
            Color hungerColor = (float)hungerValue / hunger.Maximum <= 0.2f ? BadColor : GoodColor;
            ConsumableResource thirst = player.Resources.Get<ConsumableResource>("thirst");
            int thirstValue = (int)(thirst.Maximum - thirst.GetAmount());
            string thirstText = thirstValue.ToString();
            Color thirstColor = (float)thirstValue / thirst.Maximum <= 0.2f ? BadColor : GoodColor;
            Color healthColor = healthAmount / health.Maximum <= 0.2 ? BadColor : GoodColor;
            HealthGO.SetSafeActive(true);
            HealthLabel.text = healthAmount.ToString(CultureInfo.InvariantCulture);
            HealthLabel.color = healthColor;
            HungerGO.SetSafeActive(true);
            HungerLabel.text = hungerText;
            HungerLabel.color = hungerColor;
            ThirstGO.SetSafeActive(true);
            ThirstLabel.text = thirstText;
            ThirstLabel.color = thirstColor;
            ShowEnergy(snergyResource);
        }

        // PORTED_RVA: 0x4814a78
        public void Init(SyncPlayerScreenValue playerScreenValue)
        {
            double healthAmount = playerScreenValue.Health > 0 ? playerScreenValue.Health : playerScreenValue.MaxHealth;
            Color healthColor = healthAmount / playerScreenValue.MaxHealth <= 0.2 ? BadColor : GoodColor;
            HealthGO.SetSafeActive(true);
            HealthLabel.text = healthAmount.ToString(CultureInfo.InvariantCulture);
            HealthLabel.color = healthColor;
            string hungerText = playerScreenValue.Hunger.ToString();
            Color hungerColor = (float)playerScreenValue.Hunger / playerScreenValue.MaxHunger <= 0.2f ? BadColor : GoodColor;
            HungerGO.SetSafeActive(true);
            HungerLabel.text = hungerText;
            HungerLabel.color = hungerColor;
            string thirstText = playerScreenValue.Thirst.ToString();
            Color thirstColor = (float)playerScreenValue.Thirst / playerScreenValue.MaxThirst <= 0.2f ? BadColor : GoodColor;
            ThirstGO.SetSafeActive(true);
            ThirstLabel.text = thirstText;
            ThirstLabel.color = thirstColor;
            EnergyGO.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4814988
        public void ShowEnergy(Framework.Legacy.Ecs.Resource.IResource resource)
        {
            EnergyGO.SetActive(true);
            EnergyLabel.text = resource.Amount.ToString();
        }

        // PORTED_RVA: 0x4814d24
        public override void Dispose()
        {
            HealthLabel.Release();
            EnergyLabel.Release();
            HungerLabel.Release();
            ThirstLabel.Release();
        }

        // PORTED_RVA: 0x4814d74
        public PlayerParamsController()
        {
        }
    }
}
