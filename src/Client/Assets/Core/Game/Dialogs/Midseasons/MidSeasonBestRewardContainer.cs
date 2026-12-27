// PORTED_CLASS: Assets.Core.Game.Dialogs.Midseasons.MidSeasonBestRewardContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Midseasons
{
    public class MidSeasonBestRewardContainer : MonoBehaviour
    {
        [SerializeField]
        private GameObject _root;
        public Image Icon;
        public CustomText Count;
        public CustomText WeaponModules;
        public StateGroup RarityState;
        public Localize Description;

        // PORTED_RVA: 0x4faecd4
        public void SetActive(bool isActive)
        {
            _root.SetSafeActive(isActive);
        }

        // PORTED_RVA: 0x4faece0
        public MidSeasonBestRewardContainer()
        {
        }
    }
}
