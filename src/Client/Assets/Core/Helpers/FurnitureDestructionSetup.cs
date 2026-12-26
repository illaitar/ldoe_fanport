// PORTED_CLASS: Assets.Core.Helpers.FurnitureDestructionSetup
namespace Assets.Core.Helpers
{
    public class FurnitureDestructionSetup : global::UnityEngine.MonoBehaviour
    {
        private bool _broken;

        // PORTED_RVA: 0x5b5071c
        public void Update()
        {
            if (global::UnityEngine.Input.GetKeyDown(global::UnityEngine.KeyCode.F))
            {
                GetComponent<global::Assets.Core.Game.Battle.Builder.BreakingFurnitureController>().SetBroken(_broken, false);
                _broken = !_broken;
            }
        }

        // PORTED_RVA: 0x5b5079c
        public FurnitureDestructionSetup()
        {
        }
    }
}
