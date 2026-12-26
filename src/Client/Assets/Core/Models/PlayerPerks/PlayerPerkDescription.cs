// PORTED_CLASS: Assets.Core.Models.PlayerPerks.PlayerPerkDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.PlayerPerks
{
    public class PlayerPerkDescription : Description.Description
    {
        private readonly IList<PlayerPerkGradeDescription> _grades;

        // PORTED_RVA: 0x5c95574
        public ItemPerkGroup? Group { get; }

        // PORTED_RVA: 0x5c954f8
        public IList<PlayerPerkGradeDescription> Grades => new List<PlayerPerkGradeDescription>(_grades);

        // PORTED_RVA: 0x5c9557c
        public PlayerPerkDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Group = descrNode.GetEnum<ItemPerkGroup>("group", null);
            _grades = new List<PlayerPerkGradeDescription>();
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("grades"))
            {
                _grades.Add(new PlayerPerkGradeDescription(node));
            }
        }
    }
}
