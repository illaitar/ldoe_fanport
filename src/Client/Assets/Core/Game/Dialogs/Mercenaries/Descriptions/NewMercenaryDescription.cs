// PORTED_CLASS: Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;
using Models.Model.Mercenaries.Mercenary;

namespace Assets.Core.Game.Dialogs.Mercenaries.Descriptions
{
    public class NewMercenaryDescription : Description
    {
        public string Name { get; }
        public string AvatarId { get; }
        public string Description { get; }
        public string History { get; }
        public string RarityTerm { get; }
        public string Icon { get; }
        public string IconGacha { get; }
        public string[] Fractions { get; }
        public int Rarity { get; }
        public IRequirement UnlockRequirement { get; }
        public Descriptions<NewMercenaryStatDescription> Stats { get; }
        public IList<NewMercenariesPreviewDescription> Previews { get; }
        public IList<NewMercenariesGradeDescription> GradesDescription { get; }
        public CharacterGender Gender { get; }
        public string Role { get; }
        public List<NewMercenaryPerkDescription> Perks { get; }
        public string PerkButtonId { get; }
        public string LevelUpSound { get; }

        // PORTED_RVA: 0x4fc8cf8
        public NewMercenaryDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Name = descrNode.GetString("name", "");
            AvatarId = descrNode.GetString("avatar_id", "");
            Description = descrNode.GetString("description", "");
            History = descrNode.GetString("history", "");
            RarityTerm = descrNode.GetString("rarity_term", "");
            Icon = descrNode.GetString("icon", "");
            IconGacha = descrNode.GetString("icon_gacha", Icon);
            PerkButtonId = descrNode.GetString("perk_button_id", "");

            List<string> fractionsList = descrNode.GetStringList("fractions");
            Fractions = new string[fractionsList.Count];
            for (int i = 0; i < fractionsList.Count; i++)
            {
                Fractions[i] = fractionsList[i];
            }

            Rarity = descrNode.GetInt("rarity", 0);
            UnlockRequirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("unlock_requirement"));
            Stats = CreateDescriptions<NewMercenaryStatDescription>(descrNode.GetNode("stats"));
            Gender = (CharacterGender)descrNode.GetInt("gender", 0);
            Previews = CreateDescriptionList(descrNode.GetNodeList("previews"), node => new NewMercenariesPreviewDescription(node));
            GradesDescription = CreateDescriptionList(descrNode.GetNodeList("grades"), node => new NewMercenariesGradeDescription(node));
            Role = descrNode.GetString("role", "");
            LevelUpSound = descrNode.GetString("level_up_sound", "audio_sounds_battler_lvl_up_progress");
            Perks = new List<NewMercenaryPerkDescription>();
            foreach (IDictionary<string, object> perkNode in descrNode.GetNodeList("perks"))
            {
                Perks.Add(new NewMercenaryPerkDescription(string.Empty, perkNode));
            }
        }

        // PORTED_RVA: 0x4fc9af0
        public NewMercenariesPreviewDescription GetCurrentPreview(IMercenary mercenary)
        {
            int currentLevel = mercenary.ExperienceResource.CurrentLevel;
            NewMercenariesPreviewDescription result = Previews[0];
            for (int i = 0; i < Previews.Count; i++)
            {
                if (Previews[i].MinAvailableLevel <= currentLevel)
                {
                    result = Previews[i];
                }
            }
            return result;
        }
    }
}
