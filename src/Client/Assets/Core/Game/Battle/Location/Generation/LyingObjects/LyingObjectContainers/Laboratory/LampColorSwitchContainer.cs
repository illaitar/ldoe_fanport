// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Laboratory.LampColorSwitchContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Laboratory
{
    public class LampColorSwitchContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer
    {
        public global::UnityEngine.Light[] LightsToChangeColor;
        public global::UnityEngine.Color ChangeToColor;

        // PORTED_RVA: 0x4b00f84
        public void InitTrigger(bool state)
        {
            ColorSwitch(state);
        }

        // PORTED_RVA: 0x4b01000
        public void UpdateTrigger(bool state)
        {
            ColorSwitch(state);
        }

        // PORTED_RVA: 0x4b00f88
        private void ColorSwitch(bool state)
        {
            if (state)
            {
                for (int i = 0; i < LightsToChangeColor.Length; i++)
                {
                    LightsToChangeColor[i].color = ChangeToColor;
                }
            }
        }

        // PORTED_RVA: 0x4b01004
        public LampColorSwitchContainer()
        {
        }
    }
}
