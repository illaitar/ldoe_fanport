// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.QuestScore.QuestScoreContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.QuestScore
{
    public class QuestScoreContainer : global::UnityEngine.MonoBehaviour
    {
        public global::UnityEngine.GameObject Root;
        [global::UnityEngine.SpaceAttribute]
        public global::TMPro.CustomText YourName;
        public global::TMPro.CustomText YourScore;
        [global::UnityEngine.SpaceAttribute]
        public global::TMPro.CustomText OpponentName;
        public global::TMPro.CustomText OpponentScore;

        // PORTED_RVA: 0x4ccfa80
        public QuestScoreContainer()
        {
        }
    }
}
