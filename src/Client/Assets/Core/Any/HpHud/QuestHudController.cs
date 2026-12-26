// PORTED_CLASS: Assets.Core.Any.HpHud.QuestHudController
using UnityEngine;

namespace Assets.Core.Any.HpHud
{
    public class QuestHudController : UiHpHudController
    {
        // PORTED_RVA: 0x53448f8
        public void SetImage(Sprite sprite)
        {
            ((QuestHudContainer)Container).Image.sprite = sprite;
        }

        // PORTED_RVA: 0x5344988
        public QuestHudController()
        {
        }
    }
}
