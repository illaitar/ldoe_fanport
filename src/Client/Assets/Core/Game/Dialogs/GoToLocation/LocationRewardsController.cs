// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.LocationRewardsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward;

namespace Assets.Core.Game.Dialogs.GoToLocation
{
    public sealed class LocationRewardsController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly LocationRewardsContainer _container;
        private GlobalMapLocationDescription _description;
        private LocationRewardsPool _rewardsPool;
        private readonly List<RewardCell> _guaranteedRewardCells = new List<RewardCell>();
        private readonly List<RewardCell> _optionalRewardCells = new List<RewardCell>();
        private readonly List<RewardCell> _encounterCompleteRewardCells = new List<RewardCell>();
        private readonly List<RewardCell> _encounterQuestRequiredEquipment = new List<RewardCell>();
        private readonly List<RewardCell> _encounterBossRewardCells = new List<RewardCell>();

        // PORTED_RVA: 0x500714c
        private IEnumerable<RewardCell> AllRewardCells => _guaranteedRewardCells.Concat(_optionalRewardCells);

        // PORTED_RVA: 0x5007194
        private IEnumerable<RewardCell> AllEncounterRewardCells => _encounterCompleteRewardCells.Concat(_encounterQuestRequiredEquipment);

        // PORTED_RVA: 0x50039d0
        public LocationRewardsController(GameManager manager, LocationRewardsContainer container)
        {
            _manager = manager;
            _container = container;
        }

        // PORTED_RVA: 0x50071dc
        protected override void OnActivate()
        {
            RewardCell prefab = _manager.LoadManager.GetLoader(LoaderType.Other).GetComponent<RewardCell>("prefab_GoToDialogRewardCell");
            _rewardsPool = new LocationRewardsPool(_container.CreateRewardCell, _container.DestroyRewardCell, prefab);
            _rewardsPool.Activate();
        }

        // PORTED_RVA: 0x500648c
        public void WarmUp()
        {
            _rewardsPool.WarmUp();
        }

        // PORTED_RVA: 0x5007508
        public void DrawEncounterRewards(IEnumerable<SingleRewardInfo> completeRewards, IEnumerable<SingleRewardInfo> requiredEquipment)
        {
            ClearEncountersRewardsScroll();
            if (completeRewards != null)
            {
                _encounterCompleteRewardCells.AddRange(BuildRewardCells(completeRewards, LocationRewardsContainer.RewardsType.EncounterCompletion));
            }
            if (requiredEquipment != null)
            {
                _encounterQuestRequiredEquipment.AddRange(BuildRewardCells(requiredEquipment, LocationRewardsContainer.RewardsType.RequiredEquipment));
            }
            _container.SetEncountersRewardsAvailability(
                _encounterCompleteRewardCells.Count > 0,
                _encounterQuestRequiredEquipment.Count > 0);
            foreach (RewardCell cell in AllEncounterRewardCells)
            {
                cell.Draw();
            }
            _container.ResetScroll();
        }

        // PORTED_RVA: 0x5007d04
        public void DrawBossRewards(IEnumerable<SingleRewardInfo> bossKillRewards, bool showRewards)
        {
            ClearEncountersBossRewardsScroll();
            if (bossKillRewards != null && showRewards)
            {
                _encounterBossRewardCells.AddRange(BuildRewardCells(bossKillRewards, LocationRewardsContainer.RewardsType.BossKill));
            }
            _container.SetEncountersBossRewardsAvailability(_encounterBossRewardCells.Count > 0);
            foreach (RewardCell cell in _encounterBossRewardCells)
            {
                cell.Draw();
            }
            _container.ResetScroll();
        }

        // PORTED_RVA: 0x500799c
        private void ClearEncountersRewardsScroll()
        {
            foreach (RewardCell cell in AllEncounterRewardCells)
            {
                cell.Hide();
            }
            ReturnEncountersCellsToPool();
        }

        // PORTED_RVA: 0x5007ec8
        private void ClearEncountersBossRewardsScroll()
        {
            foreach (RewardCell cell in _encounterBossRewardCells)
            {
                cell.Hide();
            }
            ReturnEncountersBossCellsToPool();
        }

        // PORTED_RVA: 0x5004d24
        public void DrawLocation(GlobalMapLocationDescription description)
        {
            _description = description;
            ClearRewardsScroll();
            _guaranteedRewardCells.AddRange(BuildRewardCells(_description.LocationGuaranteedRewards, LocationRewardsContainer.RewardsType.Guaranteed));
            _optionalRewardCells.AddRange(BuildRewardCells(_description.LocationOptionalRewards, LocationRewardsContainer.RewardsType.Optional));
            _container.SetRewardsAvailability(
                _guaranteedRewardCells.Count > 0,
                _optionalRewardCells.Count > 0,
                _description.DefaultDescription);
            ShowRewards();
            _description.OpenItemsDropListReward?.Award(_manager.Player, _manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x50083ec
        private void ClearRewardsScroll()
        {
            foreach (RewardCell cell in AllRewardCells)
            {
                cell.Hide();
            }
            ReturnCellsToPool();
        }

        // PORTED_RVA: 0x5008754
        private void ShowRewards()
        {
            bool hasRewards = false;
            foreach (RewardCell cell in AllRewardCells)
            {
                cell.Draw();
                hasRewards = true;
            }
            if (hasRewards)
            {
                _container.ResetScroll();
            }
        }

        // PORTED_RVA: 0x50086b0
        private IEnumerable<RewardCell> BuildRewardCells(IEnumerable<IReward> rewards, LocationRewardsContainer.RewardsType rewardsType)
        {
            foreach (IReward reward in rewards)
            {
                IRewardInfo info = FactoryManager.Factory.Build<IRewardInfo>(reward.Type, _manager, reward);
                foreach (RewardCell cell in BuildRewardCells(RewardInfoCalculator.GetInfo(info, false), rewardsType))
                {
                    yield return cell;
                }
            }
        }

        // PORTED_RVA: 0x50086b0
        private IEnumerable<RewardCell> BuildRewardCells(IEnumerable<SingleRewardInfo> rewardInfos, LocationRewardsContainer.RewardsType rewardsType)
        {
            foreach (SingleRewardInfo rewardInfo in rewardInfos)
            {
                RewardCell cell = _rewardsPool.GetFromPool(rewardsType);
                cell.Init(_manager, rewardInfo);
                cell.CachedTransform.SetAsLastSibling();
                yield return cell;
            }
        }

        // PORTED_RVA: 0x5008018
        private void ReturnEncountersCellsToPool()
        {
            foreach (RewardCell cell in _encounterCompleteRewardCells)
            {
                _rewardsPool.ReturnToPool(cell, LocationRewardsContainer.RewardsType.EncounterCompletion);
            }
            foreach (RewardCell cell in _encounterQuestRequiredEquipment)
            {
                _rewardsPool.ReturnToPool(cell, LocationRewardsContainer.RewardsType.RequiredEquipment);
            }
            _encounterCompleteRewardCells.Clear();
            _encounterQuestRequiredEquipment.Clear();
        }

        // PORTED_RVA: 0x5008278
        private void ReturnEncountersBossCellsToPool()
        {
            foreach (RewardCell cell in _encounterBossRewardCells)
            {
                _rewardsPool.ReturnToPool(cell, LocationRewardsContainer.RewardsType.BossKill);
            }
            _encounterBossRewardCells.Clear();
        }

        // PORTED_RVA: 0x5008a00
        private void ReturnCellsToPool()
        {
            foreach (RewardCell cell in _guaranteedRewardCells)
            {
                _rewardsPool.ReturnToPool(cell, LocationRewardsContainer.RewardsType.Guaranteed);
            }
            foreach (RewardCell cell in _optionalRewardCells)
            {
                _rewardsPool.ReturnToPool(cell, LocationRewardsContainer.RewardsType.Optional);
            }
            _guaranteedRewardCells.Clear();
            _optionalRewardCells.Clear();
        }

        // PORTED_RVA: 0x5008d74
        protected override void OnDeactivate()
        {
            ClearRewardsScroll();
            ClearEncountersRewardsScroll();
            ClearEncountersBossRewardsScroll();
            _rewardsPool.Deactivate();
            _guaranteedRewardCells.Clear();
            _optionalRewardCells.Clear();
            _encounterCompleteRewardCells.Clear();
            _encounterQuestRequiredEquipment.Clear();
            _encounterBossRewardCells.Clear();
        }
    }
}
