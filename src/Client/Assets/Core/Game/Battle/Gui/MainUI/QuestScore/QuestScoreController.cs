// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.QuestScore.QuestScoreController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.QuestScore
{
    public class QuestScoreController : global::Assets.Core.Game.ControllerBase
    {
        public global::Assets.Core.Game.Battle.Gui.MainUI.QuestScore.QuestScoreContainer Container;

        // PORTED_RVA: 0x4ccfa88
        public void Init(global::Assets.Core.Manager.GameManager manager)
        {
        }

        // PORTED_RVA: 0x4ccfa8c
        public void SetActive(bool state)
        {
            if (Container.Root.activeSelf != state)
            {
                Container.Root.SetActive(state);
            }
        }

        // PORTED_RVA: 0x4ccfaac
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x4ccfab0
        public QuestScoreController()
        {
        }
    }
}
