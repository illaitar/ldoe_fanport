// PORTED_CLASS: Assets.Core.Models.PlayerPerks.PlayerPerkSlotBase
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.TsNow;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.PlayerPerks
{
    public abstract class PlayerPerkSlotBase : IPlayerPerkSlot, IModel, ISerializableObject
    {
        private readonly PlayerPerkSlotDescription _description;
        protected readonly ITsNow TsNow;

        // PORTED_RVA: 0x5c96eb4
        public event Action<IPlayerPerkSlot, string> Set;

        // PORTED_RVA: 0x5c97014
        public event Action<IPlayerPerkSlot> Used;

        // PORTED_RVA: 0x5c96eac
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5c97174
        public string CurrentPerkId { get; protected set; }

        // PORTED_RVA: 0x5c97184
        public double CooldownTs { get; protected set; }

        // PORTED_RVA: 0x5c97194
        public PlayerPerkSlotDescription Description => _description;

        // PORTED_RVA: 0x5c965a4
        protected PlayerPerkSlotBase(PlayerPerkSlotDescription description, IDictionary<string, object> initNode, ITsNow tsNow)
        {
            _description = description;
            TsNow = tsNow;
            CurrentPerkId = initNode.GetString("current_perk", string.Empty);
            CooldownTs = initNode.GetDouble("cooldown_ts", 0.0);
        }

        // PORTED_RVA: 0x5c9719c
        public double CurrentPerkColdown(IEntity player)
        {
            return player.Get<PlayerPerks>("perks")[CurrentPerkId].CurrentGrade.CooldownAmount.Generate(player, null);
        }

        // PORTED_RVA: 0x5c9730c
        public bool CheckUsePerk(IEntity player)
        {
            PlayerPerks perks = player.Get<PlayerPerks>("perks");
            if (string.IsNullOrEmpty(CurrentPerkId))
            {
                return false;
            }
            if (TsNow.Now <= CooldownTs)
            {
                return false;
            }
            return perks[CurrentPerkId].CurrentGrade.UsePrice.Check(player, null, 1);
        }

        // PORTED_RVA: 0x5c97534
        public bool CheckSetPerk(IEntity player, string perk)
        {
            PlayerPerks perks = player.Get<PlayerPerks>("perks");
            if (!_description.Perks.Contains(perk))
            {
                return false;
            }
            return perks[perk].CurrentGradeIndex > 0;
        }

        // PORTED_RVA: 0x5c96964
        protected void CallSetPerk()
        {
            Set?.Invoke(this, CurrentPerkId);
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5c96a50
        protected void CallUsed()
        {
            Used?.Invoke(this);
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5c97678
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("current_perk", CurrentPerkId);
            writer.NextValue();
            writer.WriteKeyValue("cooldown_ts", CooldownTs);
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5c978ec
        public void UsePerk(BattleContext context)
        {
            CrashlyticsManager.UsePerk(CurrentPerkId);
            OnUsePerk(context.Player);
            context.AnalyticsManager.CustomTrack(true, true, "perk_use", CurrentPerkId, context.LocationsManager.Current.Id, 1, string.Empty);
        }

        public abstract void SetPerk(IEntity player, string perkId);
        protected abstract void OnUsePerk(IEntity player);
    }
}
