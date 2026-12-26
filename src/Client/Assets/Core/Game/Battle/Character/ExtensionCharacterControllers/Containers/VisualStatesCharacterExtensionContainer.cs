// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Containers.VisualStatesCharacterExtensionContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Containers
{
    public class VisualStatesCharacterExtensionContainer : global::UnityEngine.MonoBehaviour, global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Containers.IVisualStatesCharacterExtensionContainer
    {
        [global::System.Serializable]
        public struct VisualState
        {
            public int Percent;
            public global::UnityEngine.GameObject StateRootGo;
        }

        [global::UnityEngine.HeaderAttribute("0% <")]
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Containers.VisualStatesCharacterExtensionContainer.VisualState> States;

        // PORTED_RVA: 0x4bdc40c
        public void SetVisual(int percent)
        {
            int index = States.Count - 1;
            for (int i = 0; i < States.Count; i++)
            {
                if (percent <= States[i].Percent)
                {
                    index = i;
                    break;
                }
            }

            for (int i = 0; i < States.Count; i++)
            {
                States[i].StateRootGo.SetSafeActive(i == index);
            }
        }

        // PORTED_RVA: 0x4bdc4f8
        public VisualStatesCharacterExtensionContainer()
        {
        }
    }
}
