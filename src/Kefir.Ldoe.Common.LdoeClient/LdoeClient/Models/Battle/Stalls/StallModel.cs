// PORTED_CLASS: LdoeClient.Models.Battle.Stalls.StallModel
using System.Collections.Generic;
using Framework.Legacy.Core.Now;
using LdoeClient.Models.Battle.Entities;
using LdoeClient.Models.Battle.Updater;
using Models.Entities;
using Models.Model.Stall;
using Models.Model.StallDescription;

namespace LdoeClient.Models.Battle.Stalls
{
    public class StallModel : IStallModel
    {
        private readonly IStall _stall;
        private readonly StallTitleModel _stallTitleModel;
        private readonly StallViewsModel _stallViewsModel;
        private readonly StallLikesModel _stallLikesModel;
        private readonly StallItemsModel _stallItemsModel;
        private readonly StallLockedModel _stallLockedModel;
        private readonly StallTagModel _stallTagModel;
        private readonly StallPopularityModel _stallPopularityModel;
        private readonly StallSlotsModel _stallSlotsModel;
        private readonly SelectedStallSkinModel _skinModel;

        // PORTED_RVA: 0x8a27fe0
        public string Id => _stall.Id;

        // PORTED_RVA: 0x8a28080
        public string OwnerUid { get; }

        // PORTED_RVA: 0x8a28088
        public bool BelongsToPlayer { get; }

        // PORTED_RVA: 0x8a28090
        public IStallDescription Description => _stall.Description;

        // PORTED_RVA: 0x8a28130
        public IStallViewsModel Views => _stallViewsModel;

        // PORTED_RVA: 0x8a28138
        public IStallLikesModel Likes => _stallLikesModel;

        // PORTED_RVA: 0x8a28140
        public IStallTitleModel Title => _stallTitleModel;

        // PORTED_RVA: 0x8a28148
        public IStallItemsModel Items => _stallItemsModel;

        // PORTED_RVA: 0x8a28150
        public IClientTagModel Tag => _stallTagModel;

        // PORTED_RVA: 0x8a28158
        public IStallPopularityModel Popularity => _stallPopularityModel;

        // PORTED_RVA: 0x8a28160
        public IStallSlotsModel Slots => _stallSlotsModel;

        // PORTED_RVA: 0x8a28168
        public ISelectedStallSkinModel SkinModel => _skinModel;

        // PORTED_RVA: 0x8a260f4
        public StallModel(IUpdater<IBattleWorldEntity> updater, IStall stall, string ownerUid, bool belongsToPlayer, INow now, IStallDescription stallDescription, IReadOnlyList<int> stallGrades, IBadWordsModel badWordsModel)
        {
            _stall = stall;
            OwnerUid = ownerUid;
            BelongsToPlayer = belongsToPlayer;
            _stallViewsModel = new StallViewsModel(updater, stall);
            _stallLikesModel = new StallLikesModel(updater, stall);
            _stallTitleModel = new StallTitleModel(updater, stall, now, badWordsModel);
            _stallSlotsModel = new StallSlotsModel(updater, stall, stallDescription, stallGrades);
            _stallItemsModel = new StallItemsModel(updater, stall.Items, now, stallDescription, updater.Entity.Context.Timers, _stallSlotsModel);
            _stallLockedModel = new StallLockedModel(updater, stall);
            _stallTagModel = new StallTagModel(updater, stall);
            _stallPopularityModel = new StallPopularityModel(updater, stall, stallDescription);
            _skinModel = new SelectedStallSkinModel(updater, stall, stallDescription);
        }

        // PORTED_RVA: 0x8a27128
        public void InitBattle(IPlayerEntityModel playerEntityModel)
        {
            _stallSlotsModel.InitBattle(playerEntityModel);
        }

        // PORTED_RVA: 0x8a27140
        public void ClearBattle()
        {
            _stallSlotsModel.ClearBattle();
        }

        // PORTED_RVA: 0x8a27168
        public void AddListener()
        {
            _stallViewsModel.AddListener();
            _stallLikesModel.AddListener();
            _stallTitleModel.AddListener();
            _stallItemsModel.AddListener();
            _stallLockedModel.AddListener();
            _stallPopularityModel.AddListener();
            _stallSlotsModel.AddListener();
            _skinModel.AddListener();
        }

        // PORTED_RVA: 0x8a27888
        public void RemoveListener()
        {
            _stallViewsModel.RemoveListener();
            _stallLikesModel.RemoveListener();
            _stallTitleModel.RemoveListener();
            _stallItemsModel.RemoveListener();
            _stallLockedModel.RemoveListener();
            _stallPopularityModel.RemoveListener();
            _stallSlotsModel.RemoveListener();
            _skinModel.RemoveListener();
        }
    }
}
