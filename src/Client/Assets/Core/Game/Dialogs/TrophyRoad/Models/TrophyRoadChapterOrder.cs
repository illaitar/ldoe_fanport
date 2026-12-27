// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Models.TrophyRoadChapterOrder
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.TrophyRoad.Descriptions;
using Extensions;

namespace Assets.Core.Game.Dialogs.TrophyRoad.Models
{
    public sealed class TrophyRoadChapterOrder
    {
        private readonly IReadOnlyList<TrophyRoadSectionChains> _sections;

        // PORTED_RVA: 0x4dfb438
        public TrophyRoadChapterOrder(IReadOnlyList<TrophyRoadSectionChains> sections)
        {
            _sections = sections;
        }

        // PORTED_RVA: 0x4dfb468
        public static TrophyRoadChapterOrder From(TrophyRoadDescription description)
        {
            List<TrophyRoadSectionChains> sections = new List<TrophyRoadSectionChains>();
            foreach (SectionDescription sectionDescription in description.Sections.Values)
            {
                Dictionary<string, IReadOnlyList<TrophyRoadChapterRef>> chains = new Dictionary<string, IReadOnlyList<TrophyRoadChapterRef>>();
                string fallbackChainId = string.Empty;
                foreach (ITrophyRoadChainDescription leaf in sectionDescription.Chain.Leaves(description.Chains))
                {
                    fallbackChainId = leaf.Id;
                    if (!chains.ContainsKey(leaf.Id))
                    {
                        chains[leaf.Id] = leaf.ChapterIds
                            .Select(chapterId => new TrophyRoadChapterRef(chapterId, ChapterName(description, leaf.Id, chapterId)))
                            .ToArray();
                    }
                }

                sections.Add(new TrophyRoadSectionChains(sectionDescription.Id, fallbackChainId, chains));
            }

            return new TrophyRoadChapterOrder(sections);
        }

        // PORTED_RVA: 0x4dfbe68
        private static string ChapterName(TrophyRoadDescription description, string chainId, string chapterId)
        {
            if (description.Chapters.TryGetValue(chapterId, out ChapterDescription chapter))
            {
                return chapter.Name;
            }

            throw new InvalidOperationException($"Trophy road chain '{chainId}' refers to chapter '{chapterId}' that is missing in trophy_road_chapters");
        }

        // PORTED_RVA: 0x4dfbfc4
        public string ResolveCurrentChapterTerm(IDictionary<string, object> trophyRoadNode)
        {
            IDictionary<string, object> chainsNode = trophyRoadNode.TryGetNode("chains");
            IDictionary<string, object> chaptersNode = trophyRoadNode.TryGetNode("chapters");
            foreach (TrophyRoadSectionChains section in _sections)
            {
                foreach (TrophyRoadChapterRef chapterRef in ResolveChapters(section, chainsNode))
                {
                    if (!chaptersNode.TryGetNode(chapterRef.Id).GetBool("completed", false))
                    {
                        return chapterRef.NameTerm;
                    }
                }
            }

            return GetAllCompletedTerm(chainsNode);
        }

        // PORTED_RVA: 0x4dfc72c
        private string GetAllCompletedTerm(IDictionary<string, object> chainsNode)
        {
            if (_sections.Count == 0)
            {
                return string.Empty;
            }

            IReadOnlyList<TrophyRoadChapterRef> chapters = ResolveChapters(_sections[0], chainsNode);
            return chapters.Count == 0 ? string.Empty : chapters[chapters.Count - 1].NameTerm;
        }

        // PORTED_RVA: 0x4dfc5c4
        private static IReadOnlyList<TrophyRoadChapterRef> ResolveChapters(TrophyRoadSectionChains section, IDictionary<string, object> chainsNode)
        {
            string chainId = chainsNode.GetString(section.Id, string.Empty);
            return section.Chains.TryGetValue(chainId, out IReadOnlyList<TrophyRoadChapterRef> chapters)
                ? chapters
                : section.Chains[section.FallbackChainId];
        }
    }
}
