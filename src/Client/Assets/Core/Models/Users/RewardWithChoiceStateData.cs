// PORTED_CLASS: Assets.Core.Models.Users.RewardWithChoiceStateData
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.Users
{
    public sealed class RewardWithChoiceStateData : ISerializableObject
    {
        // PORTED_RVA: 0x5fa4564
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5fa456c
        public string Uid { get; }
        // PORTED_RVA: 0x5fa4574
        // PORTED_RVA: 0x5fa457c
        public string TemplateId { get; private set; }
        // PORTED_RVA: 0x5fa4584
        // PORTED_RVA: 0x5fa458c
        public int Version { get; private set; }
        // PORTED_RVA: 0x5fa4594
        // PORTED_RVA: 0x5fa459c
        public string SelectedOptionId { get; private set; }
        // PORTED_RVA: 0x5fa45a4
        // PORTED_RVA: 0x5fa45ac
        public RewardWithChoiceState State { get; private set; }

        // PORTED_RVA: 0x5fa45b4
        public RewardWithChoiceStateData(string uid, string templateId, int version)
        {
            Uid = uid;
            TemplateId = templateId;
            SelectedOptionId = string.Empty;
            Version = version;
            State = RewardWithChoiceState.Unselected;
        }

        // PORTED_RVA: 0x5fa4630
        public RewardWithChoiceStateData(string uid, IDictionary<string, object> initNode)
        {
            Uid = uid;
            TemplateId = initNode.GetString("template_id", "");
            Version = initNode.GetInt("version", 0);
            SelectedOptionId = initNode.GetString("selected_option_id", string.Empty);
            int rawState = initNode.GetInt("state", 0);
            State = Enum.IsDefined(typeof(RewardWithChoiceState), rawState)
                ? (RewardWithChoiceState)rawState
                : RewardWithChoiceState.Unselected;
        }

        // PORTED_RVA: 0x5fa480c
        public bool ShouldResetTemplate(string templateId, int version)
        {
            return TemplateId != templateId || Version != version;
        }

        // PORTED_RVA: 0x5fa484c
        public bool ResetTemplate(string templateId, int version)
        {
            bool changed = TemplateId != templateId
                || Version != version
                || SelectedOptionId != string.Empty
                || State != RewardWithChoiceState.Unselected;
            TemplateId = templateId;
            SelectedOptionId = string.Empty;
            Version = version;
            State = RewardWithChoiceState.Unselected;
            return changed;
        }

        // PORTED_RVA: 0x5fa4908
        public bool SetSelected(string optionId)
        {
            bool changed = SelectedOptionId != optionId;
            SelectedOptionId = optionId;
            State = RewardWithChoiceState.Selected;
            return changed;
        }

        // PORTED_RVA: 0x5fa4950
        public bool ResetSelectedOption()
        {
            bool changed = SelectedOptionId != string.Empty || State != RewardWithChoiceState.Unselected;
            SelectedOptionId = string.Empty;
            State = RewardWithChoiceState.Unselected;
            return changed;
        }

        // PORTED_RVA: 0x5fa49cc
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("template_id", TemplateId);
            writer.NextValue();
            writer.WriteKeyValue("version", Version);
            writer.NextValue();
            writer.WriteKeyValue("selected_option_id", SelectedOptionId);
            writer.NextValue();
            writer.WriteKeyValue("state", (int)State);
            writer.WriteDictionaryEnd();
        }
    }
}
