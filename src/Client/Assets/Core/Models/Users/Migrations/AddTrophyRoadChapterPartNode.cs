// PORTED_CLASS: Assets.Core.Models.Users.Migrations.AddTrophyRoadChapterPartNode
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class AddTrophyRoadChapterPartNode : Migration
    {
        private readonly string _chapterId;
        private readonly string _partId;
        private readonly IDictionary<string, object> _partContent;

        // PORTED_RVA: 0x5fb9abc
        public AddTrophyRoadChapterPartNode(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _chapterId = node.GetString("chapter_id", "");
            _partId = node.GetString("part_id", "");
            _partContent = node.GetNode("part_content");
        }

        // PORTED_RVA: 0x5fb9bd0
        public override void Migrate(IDictionary<string, object> node)
        {
            IDictionary<string, object> partsNode = node.GetNode("player")
                .GetOrCreateNode("trophy_road")
                .GetOrCreateNode("chapters")
                .GetOrCreateNode(_chapterId)
                .GetOrCreateNode("parts");
            if (partsNode.ContainsKey(_partId))
            {
                return;
            }
            partsNode.Add(_partId, _partContent);
        }
    }
}
