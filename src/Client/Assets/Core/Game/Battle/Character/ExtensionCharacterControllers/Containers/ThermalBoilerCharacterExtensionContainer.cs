// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Containers.ThermalBoilerCharacterExtensionContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Containers
{
    public class ThermalBoilerCharacterExtensionContainer : global::UnityEngine.MonoBehaviour, global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Containers.IVisualStatesCharacterExtensionContainer
    {
        [global::System.Serializable]
        public struct VisualState
        {
            public int Percent;
            public global::UnityEngine.GameObject StateRootGo;
            public global::UnityEngine.ParticleSystem Effect;
        }

        [global::UnityEngine.HeaderAttribute("0% <")]
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Containers.ThermalBoilerCharacterExtensionContainer.VisualState> States;

        // PORTED_RVA: 0x4bdc1d8
        public void SetVisual(int percent)
        {
            if (percent <= 0)
            {
                States[0].StateRootGo.SetSafeActive(true);
                States[1].StateRootGo.SetSafeActive(false);
                for (int i = 0; i < States.Count; i++)
                {
                    if (States[i].Effect != null)
                    {
                        States[i].Effect.Stop();
                    }
                }
            }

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
                if (i == index)
                {
                    global::UnityEngine.ParticleSystem effect = States[index].Effect;
                    if (effect != null)
                    {
                        global::UnityEngine.ParticleSystem.MainModule main = effect.main;
                        main.loop = true;
                        effect.Play();
                    }
                }
            }
        }

        // PORTED_RVA: 0x4bdc404
        public ThermalBoilerCharacterExtensionContainer()
        {
        }
    }
}
