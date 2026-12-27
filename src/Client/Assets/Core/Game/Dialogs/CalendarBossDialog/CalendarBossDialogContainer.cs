// PORTED_CLASS: Assets.Core.Game.Dialogs.CalendarBossDialog.CalendarBossDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.CalendarBossDialog.Descriptions;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.CalendarBossDialog
{
    public sealed class CalendarBossDialogContainer : MonoBehaviour
    {
        [SerializeField]
        private VulnerabilityContainer[] _vulnerabilities;
        [SerializeField]
        private CalendarBossTabContainer[] _tabContainers;
        [SerializeField]
        private Button _startBattleButton;
        [SerializeField]
        private CustomText _startButtonText;
        [SerializeField]
        private CustomText _headerText;
        [SerializeField]
        private CustomText _deadText;
        [SerializeField]
        private StateElementBase[] _lvlStates;
        [SerializeField]
        private StateElementBase _dialogState;

        public Button StartBattleButton
        {
            // PORTED_RVA: 0x5294780
            get => _startBattleButton;
        }

        public IList<CalendarBossTabContainer> TabsContainers
        {
            // PORTED_RVA: 0x5294788
            get => _tabContainers;
        }

        public CustomText HeaderText
        {
            // PORTED_RVA: 0x5294790
            get => _headerText;
        }

        public CustomText DeadText
        {
            // PORTED_RVA: 0x5294798
            get => _deadText;
        }

        // PORTED_RVA: 0x52947a0
        public void DrawSelectedTab(GameManager manager, CalendarBossTabDescription tabDescription)
        {
            _dialogState.State = tabDescription.AliveRequirement.Check(manager.Player, manager.EntityContext.Arguments) ? 0 : 1;
            _startButtonText.text = LocalizationManager.GetTermTranslation(tabDescription.StartButtonTerm);
            DrawThreats(manager, tabDescription);
            DrawVulnerabilities(manager, tabDescription);
        }

        // PORTED_RVA: 0x5294944
        private void DrawThreats(GameManager manager, CalendarBossTabDescription tabDescription)
        {
            int i = 0;
            while (i < _lvlStates.Length && tabDescription.LvlAmount.Generate(manager.Player, manager.EntityContext.Arguments) > i)
            {
                _lvlStates[i].State = 1;
                i++;
            }

            while (i < _lvlStates.Length)
            {
                _lvlStates[i].State = 0;
                i++;
            }
        }

        // PORTED_RVA: 0x5294af4
        private void DrawVulnerabilities(GameManager manager, CalendarBossTabDescription tabDescription)
        {
            int index = 0;
            foreach (CalendarVulnerabilityDescription vulnerability in tabDescription.Vulnerabilities)
            {
                if (index >= _vulnerabilities.Length)
                {
                    break;
                }

                if (vulnerability.Requirement.Check(manager.Player, manager.EntityContext.Arguments))
                {
                    _vulnerabilities[index].DrawView(manager, vulnerability);
                    index++;
                }
            }

            while (index < _vulnerabilities.Length)
            {
                _vulnerabilities[index].SetActive(false);
                index++;
            }
        }

        // PORTED_RVA: 0x5295064
        public CalendarBossDialogContainer()
        {
        }
    }
}
