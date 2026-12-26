// PORTED_CLASS: Assets.Core.Models.PlayerPerks.PlayerPerk
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.PlayerPerks
{
    public class PlayerPerk : IModel, ISerializableObject
    {
        private readonly PlayerPerkDescription _description;
        private int _currentGradeIndex;

        // PORTED_RVA: 0x5c94f10
        public event Action<PlayerPerk> Upgraded;

        // PORTED_RVA: 0x5c94f08
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5c954e8
        public PlayerPerkDescription Description => _description;

        // PORTED_RVA: 0x5c954f0
        public int CurrentGradeIndex => _currentGradeIndex;

        // PORTED_RVA: 0x5c951c4
        public PlayerPerkGradeDescription CurrentGrade => _description.Grades[_currentGradeIndex];

        // PORTED_RVA: 0x5c95070
        public PlayerPerk(PlayerPerkDescription description, IDictionary<string, object> initNode)
        {
            _description = description;
            _currentGradeIndex = initNode.GetInt("current_grade", 0);
        }

        // PORTED_RVA: 0x5c950f4
        public void Upgrade(IEntity player)
        {
            _currentGradeIndex++;
            CurrentGrade.Reward.Award(player, null);
            CallChanged();
        }

        // PORTED_RVA: 0x5c95278
        private void CallChanged()
        {
            Upgraded?.Invoke(this);
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5c95360
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("current_grade", _currentGradeIndex);
            writer.WriteDictionaryEnd();
        }
    }
}
