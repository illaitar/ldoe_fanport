// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.Tabs.BuilderUiTabContainer
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.Tabs
{
    public class BuilderUiTabContainer : MonoBehaviour
    {
        [Space]
        public GameObject RootGo;
        [Space]
        public Button Button;
        [Space]
        public CustomText ActiveLabel;
        public CustomText InactiveLabel;
        [Space]
        public GameObject Lock;
        public StateElementBase TabState;
        [Space]
        public Image TabIcon;
        [SerializeField]
        private Localize _subsectionTabName;
        [SerializeField]
        private UIElementObject _uIElementObject;

        // PORTED_RVA: 0x4cabca0
        public string Id => _uIElementObject.Id;

        // PORTED_RVA: 0x4cabcb8
        public void SetTabSubsection(string nameTerm)
        {
            if (_subsectionTabName == null || string.IsNullOrEmpty(nameTerm))
            {
                return;
            }
            _subsectionTabName.SetTerm(nameTerm);
        }

        // PORTED_RVA: 0x4cabd60
        public void ChangeUIId(string id)
        {
            _uIElementObject.ChangeUIId(id);
        }

        // PORTED_RVA: 0x4cabd78
        public BuilderUiTabContainer()
        {
        }
    }
}
