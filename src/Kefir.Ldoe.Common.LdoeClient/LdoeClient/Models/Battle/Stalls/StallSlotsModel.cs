// PORTED_CLASS: LdoeClient.Models.Battle.Stalls.StallSlotsModel
using System;
using System.Collections.Generic;
using LdoeClient.Models.Battle.Business;
using LdoeClient.Models.Battle.Entities;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using Models.Entities;
using Models.Model.Stall;
using Models.Model.StallDescription;

namespace LdoeClient.Models.Battle.Stalls
{
    public class StallSlotsModel : IStallSlotsModel
    {
        private readonly IStallDescription _stallDescription;
        private readonly IField<int> _availableSlotsField;
        private IPlayerEntityModel _playerEntityModel;
        private readonly IReadOnlyList<int> _stallGrades;

        // PORTED_RVA: 0x8a2856c
        public event Action AvailableSlotsChanged;

        // PORTED_RVA: 0x8a28814
        public IReadOnlyList<int> StallGrades => _stallGrades;

        // PORTED_RVA: 0x8a2881c
        public int AvailableSlots => _stallDescription.BaseAvailableSlots + _availableSlotsField.Value;

        // PORTED_RVA: 0x8a26a6c
        public StallSlotsModel(IUpdater<IBattleWorldEntity> updater, IStall stall, IStallDescription stallDescription, IReadOnlyList<int> stallGrades)
        {
            _stallDescription = stallDescription;
            _stallGrades = stallGrades;
            _availableSlotsField = new GenericField<IStall, int>(
                updater,
                handler => stall.AvailableSlotsChanged += handler,
                handler => stall.AvailableSlotsChanged -= handler,
                () => stall.AvailableSlots);
        }

        // PORTED_RVA: 0x8a286ac
        public void InitBattle(IPlayerEntityModel playerEntityModel)
        {
            _playerEntityModel = playerEntityModel;
        }

        // PORTED_RVA: 0x8a2715c
        public void ClearBattle()
        {
            _playerEntityModel = null;
        }

        // PORTED_RVA: 0x8a286b4
        private void OnAvailableSlotsChange(string entityId, int oldValue, int newValue)
        {
            _playerEntityModel?.BusinessMinimapModel.HighlightIcon(BusinessMinimapIconType.Stall, "stall");
            AvailableSlotsChanged?.Invoke();
        }

        // PORTED_RVA: 0x8a27724
        public void AddListener()
        {
            _availableSlotsField.AddListener();
            _availableSlotsField.ValueChanged += OnAvailableSlotsChange;
        }

        // PORTED_RVA: 0x8a27e64
        public void RemoveListener()
        {
            _availableSlotsField.RemoveListener();
            _availableSlotsField.ValueChanged -= OnAvailableSlotsChange;
            _playerEntityModel = null;
        }
    }
}
