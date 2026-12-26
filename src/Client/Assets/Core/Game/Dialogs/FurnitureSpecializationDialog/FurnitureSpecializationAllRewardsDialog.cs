// PORTED_CLASS: Assets.Core.Game.Dialogs.FurnitureSpecializationDialog.FurnitureSpecializationAllRewardsDialog
using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Rooms;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.FurnitureSpecializationDialog
{
    public class FurnitureSpecializationAllRewardsDialog : ModalDialogController
    {
        [SerializeField]
        private Transform _rewardsRoot;
        [SerializeField]
        private Transform _nextLevelGo;
        private IList<FurnitureSpecializationRewardByLvlController> _rewardsByLvl;
        private const string _prefabId = "prefab_FurnitureSpecializationRewardsByLvl";

        // PORTED_RVA: 0x51778e4
        public void Setup(GameManager gameManager, FurnitureSpecializationDescription description, IRoom room)
        {
            _rewardsByLvl = new List<FurnitureSpecializationRewardByLvlController>(description.Rewards.Count);
            for (int i = 0; i < description.Conditions.Count && i < description.Rewards.Count; i++)
            {
                BundleLoader loader = gameManager.LoadManager.GetLoader(LoaderType.Other);
                FurnitureSpecializationRewardByLvlController prefab = loader.GetComponent<FurnitureSpecializationRewardByLvlController>(_prefabId);
                FurnitureSpecializationRewardByLvlController instance = Instantiate(prefab, _rewardsRoot);
                instance.Init(gameManager, description, room, i);
                _rewardsByLvl.Add(instance);
            }
            _nextLevelGo.SetAsLastSibling();
        }

        // PORTED_RVA: 0x5177f2c
        private void RemoveRewards()
        {
            foreach (FurnitureSpecializationRewardByLvlController reward in _rewardsByLvl)
            {
                reward.Dispose();
                Destroy(reward);
            }
            _rewardsByLvl.Clear();
        }

        // PORTED_RVA: 0x5178290
        protected override void OnNativeReturn()
        {
        }

        // PORTED_RVA: 0x5178294
        protected override void OnHide()
        {
            RemoveRewards();
        }

        // PORTED_RVA: 0x51782b0
        protected override void OnDispose()
        {
            RemoveRewards();
        }

        // PORTED_RVA: 0x51782cc
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x5178360
        public FurnitureSpecializationAllRewardsDialog()
        {
        }
    }
}
