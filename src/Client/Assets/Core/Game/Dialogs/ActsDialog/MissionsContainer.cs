// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.MissionsContainer
using System.Collections.Generic;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.UI.State;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.ActsDialog
{
    public class MissionsContainer : MonoBehaviour
    {
        public Localize Title;
        public Localize Description;
        public StateGroup MissionState;
        public CustomText MissionProgressText;
        public CustomText TaskNumber;
        public CustomText TaskDescription;
        public CustomText TaskProgressText;
        public Button ClaimButton;
        public Button PremiumButton;
        [Space]
        [SerializeField]
        private Image FirstProgressImage;
        [SerializeField]
        private GameObject FirstProgressGO;
        [SerializeField]
        private List<Image> MiddleProgressImages;
        [SerializeField]
        private List<GameObject> MiddleProgressImagesGO;
        [SerializeField]
        private Image LastProgressImage;
        [SerializeField]
        private GameObject LastProgressImageGO;
        [Space]
        public List<ActsDialogRewardCell> Rewards;
        public List<MissionTab> Tabs;
        public RectTransform TabsRectTransform;
        [Space]
        public string MissionProgressTerm;
        public Button ResetMissionButton;

        // PORTED_RVA: 0x52de820
        public List<Image> GetActiveProgressImages(int count)
        {
            FirstProgressGO.SetSafeActive(false);
            foreach (GameObject go in MiddleProgressImagesGO)
            {
                go.SetSafeActive(false);
            }

            LastProgressImageGO.SetSafeActive(false);
            List<Image> result = new List<Image>(count);
            if (count <= 0)
            {
                return result;
            }

            FirstProgressGO.SetSafeActive(true);
            result.Add(FirstProgressImage);
            if (count == 1)
            {
                return result;
            }

            for (int i = 1; i < count - 1; i++)
            {
                MiddleProgressImagesGO[i].SetSafeActive(true);
                result.Add(MiddleProgressImages[i]);
            }

            LastProgressImageGO.SetSafeActive(true);
            result.Add(LastProgressImage);
            return result;
        }

        // PORTED_RVA: 0x52deba0
        public MissionsContainer()
        {
        }
    }
}
