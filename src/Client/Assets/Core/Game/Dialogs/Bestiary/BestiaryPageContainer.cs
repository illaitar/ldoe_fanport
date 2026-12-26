// PORTED_CLASS: Assets.Core.Game.Dialogs.Bestiary.BestiaryPageContainer
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Bestiary
{
    public class BestiaryPageContainer : MonoBehaviour
    {
        [SerializeField]
        private CustomText _name;
        [SerializeField]
        private Image _image;
        [SerializeField]
        private CustomText _shortDescription;
        [Space]
        [SerializeField]
        private CustomText _questDescription;
        [SerializeField]
        private StateElementBase _questState;
        [SerializeField]
        private RewardCell _rewardCell;
        [SerializeField]
        private Button _button;
        [Space]
        [SerializeField]
        private CustomText _description;
        [Space]
        [SerializeField]
        private RectTransform _questsRoot;
        [SerializeField]
        private GameObject _questsTemplate;

        // PORTED_RVA: 0x52a9750
        public Button Button => _button;

        // PORTED_RVA: 0x52a9758
        public RectTransform QuestRoot => _questsRoot;

        // PORTED_RVA: 0x52a9760
        public GameObject QuestTemplate => _questsTemplate;

        // PORTED_RVA: 0x52a9768
        public void SetName(string name)
        {
            _name.text = name;
        }

        // PORTED_RVA: 0x52a9780
        public void SetImage(Sprite spriteItem)
        {
            _image.sprite = spriteItem;
        }

        // PORTED_RVA: 0x52a9798
        public void SetShortDescription(string description)
        {
            _shortDescription.text = description;
        }

        // PORTED_RVA: 0x52a97b0
        public void SetQuestDescription(string description)
        {
            _questDescription.text = description;
        }

        // PORTED_RVA: 0x52a97c8
        public void SetQuestState(int state)
        {
            if (_questState.MaxState >= state)
            {
                _questState.State = state;
            }
        }

        // PORTED_RVA: 0x52a9824
        public void SetReward(GameManager manager, SingleRewardInfo info)
        {
            _rewardCell.Dispose();
            _rewardCell.Init(manager, info);
            _rewardCell.SetTooltipEnableState(false);
            _rewardCell.Draw();
        }

        // PORTED_RVA: 0x52a9884
        public void DisposeReward()
        {
            _rewardCell.Dispose();
        }

        // PORTED_RVA: 0x52a98a0
        public void SetDescription(string description)
        {
            _description.text = description;
        }

        // PORTED_RVA: 0x52a98b8
        public BestiaryPageContainer()
        {
        }
    }
}
