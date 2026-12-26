// PORTED_CLASS: Assets.Core.Game.Battle.Character.ObjectStateContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    [global::System.Serializable]
    public class ObjectStateContainer
    {
        public global::UnityEngine.GameObject GameObject;
        public global::Assets.Core.Game.Battle.Character.ComparsionOperator Operator;
        public global::Assets.Core.Game.Battle.Character.Quality Quality;

        // PORTED_RVA: 0x4bc8838
        public void HandleVisibility(int settingQuality)
        {
            bool active = Operator switch
            {
                global::Assets.Core.Game.Battle.Character.ComparsionOperator.Equal => settingQuality == (int)Quality,
                global::Assets.Core.Game.Battle.Character.ComparsionOperator.Less => settingQuality < (int)Quality,
                global::Assets.Core.Game.Battle.Character.ComparsionOperator.LessOrEqual => settingQuality <= (int)Quality,
                global::Assets.Core.Game.Battle.Character.ComparsionOperator.Greater => settingQuality > (int)Quality,
                global::Assets.Core.Game.Battle.Character.ComparsionOperator.GreaterOrEqual => settingQuality >= (int)Quality,
                global::Assets.Core.Game.Battle.Character.ComparsionOperator.NotEqual => settingQuality != (int)Quality,
                _ => false
            };
            GameObject.SetActive(active);
        }

        // PORTED_RVA: 0x4bc8620
        public void Show()
        {
            GameObject.SetActive(true);
        }

        // PORTED_RVA: 0x4bc8970
        public ObjectStateContainer()
        {
        }
    }
}
