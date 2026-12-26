// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadChapterPrewarm
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.TrophyRoad.Descriptions;
using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.Video;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class TrophyRoadChapterPrewarm
    {
        private readonly GameManager _manager;
        private readonly HashSet<string> _loaded;
        private readonly List<string> _ids;
        private int _generation;

        // PORTED_RVA: 0x4d9d5e0
        public TrophyRoadChapterPrewarm(GameManager manager)
        {
            _loaded = new HashSet<string>();
            _ids = new List<string>();
            _manager = manager;
        }

        // PORTED_RVA: 0x4d9d6d0
        public void Start(ITrophyRoadSection section)
        {
            int generation = _generation + 1;
            _generation = generation;
            CollectSpriteIds(section);
            Run(generation);
        }

        // PORTED_RVA: 0x4d9dfa4
        public void Cancel()
        {
            _generation++;
        }

        // PORTED_RVA: 0x4d9d700
        private void CollectSpriteIds(ITrophyRoadSection section)
        {
            _ids.Clear();
            if (section == null)
            {
                return;
            }

            VideoViews videoViews = _manager.Player.References.VideoViews;
            foreach (ITrophyRoadChapter chapter in section.Chapters.Values)
            {
                string videoView = chapter.Description.VideoView;
                if (!string.IsNullOrEmpty(videoView) && videoViews.TryGetValue(videoView, out VideoViewDescription viewDescription))
                {
                    AddId(viewDescription.Icon);
                }

                foreach (SingleRewardInfo reward in chapter.GetChapterShowcaseRewardsInfo(_manager))
                {
                    AddId(reward.SpriteId);
                }
            }
        }

        // PORTED_RVA: 0x4d9dfb4
        private void AddId(string spriteId)
        {
            if (string.IsNullOrEmpty(spriteId) || _loaded.Contains(spriteId) || _ids.Contains(spriteId))
            {
                return;
            }

            _ids.Add(spriteId);
        }

        // PORTED_RVA: 0x4d9dee8
        private async void Run(int generation)
        {
            string[] ids = _ids.ToArray();
            for (int i = 0; i < ids.Length; i++)
            {
                if (generation != _generation)
                {
                    return;
                }

                string id = ids[i];
                await _manager.LoadManager.GetSpriteAsync(id);
                _loaded.Add(id);
            }
        }
    }
}
