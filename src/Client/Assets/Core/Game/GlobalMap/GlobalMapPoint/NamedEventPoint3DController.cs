// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapPoint.NamedEventPoint3DController
using TMPro;
using Utils;

namespace Assets.Core.Game.GlobalMap.GlobalMapPoint
{
    public class NamedEventPoint3DController : EventPoint3dController
    {
        public TextMeshPro NameText;

        // PORTED_RVA: 0x4858dd0
        public void SetNameText(string pointName)
        {
            NameText.text = TextHelper.CorrectName(NameText.font, pointName);
        }

        // PORTED_RVA: 0x4858e5c
        public NamedEventPoint3DController()
        {
        }
    }
}
