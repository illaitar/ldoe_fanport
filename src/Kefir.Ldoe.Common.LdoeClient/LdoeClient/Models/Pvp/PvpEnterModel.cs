// PORTED_CLASS: LdoeClient.Models.Pvp.PvpEnterModel
using System;
using Framework.Legacy.Core.Now;
using LdoeClient.Models.Battle.Entities;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using Models.Entities;
using Models.Model.PvpSettingsDescription;

namespace LdoeClient.Models.Pvp
{
    public class PvpEnterModel : IPvpEnterModel
    {
        private readonly IPvpSettingsDescription _settings;
        private readonly INow _now;
        private readonly IField<string> _savedPvp;
        private readonly IResourceField _priceResource;

        // PORTED_RVA: 0x8977b00
        // PORTED_RVA: 0x8977b9c
        public event Action ParticipatingChanged;

        // PORTED_RVA: 0x89785ac
        public long TimeUntilEnterAvailable => _settings.GetNextPeriodStartTs((long)_now.Get) - (long)_now.Get;

        // PORTED_RVA: 0x897876c
        public bool IsParticipating => _savedPvp.Value != null;

        // PORTED_RVA: 0x8977ee0
        public bool IsEnterAvailable => _settings.CheckJoinPvpAvailable((long)_now.Get) || IsParticipating;

        // PORTED_RVA: 0x897881c
        public bool CanPayPrice => _priceResource.Value >= _settings.PriceAmount;

        // PORTED_RVA: 0x8977c38
        public PvpEnterModel(
            IPvpSettingsDescription settings,
            INow now,
            IUpdater<IUserTempEntity> userTempUpdater,
            IResourceField priceResource)
        {
            _settings = settings;
            _now = now;
            _savedPvp = new StringField(userTempUpdater, userTempUpdater.Entity.Strings["saved_pvp_room"]);
            _priceResource = priceResource;
        }

        // PORTED_RVA: 0x8977e88
        private void OnValueChanged(string entityid, string oldvalue, string newvalue)
        {
            ParticipatingChanged?.Invoke();
        }

        // PORTED_RVA: 0x8977ea4
        public bool CheckPlayerEnterPvp(IPlayerEntityModel player)
        {
            return IsEnterAvailable && CheckGearScore(player);
        }

        // PORTED_RVA: 0x8978030
        private bool CheckGearScore(IPlayerEntityModel player)
        {
            return player.Inventories.GetInventory("equip").GearScore >= _settings.Battle.GearScore;
        }

        // PORTED_RVA: 0x89782dc
        public void AddListeners()
        {
            _savedPvp.AddListener();
            _savedPvp.ValueChanged += OnValueChanged;
        }

        // PORTED_RVA: 0x8978440
        public void RemoveListeners()
        {
            _savedPvp.RemoveListener();
            _savedPvp.ValueChanged -= OnValueChanged;
        }
    }
}
