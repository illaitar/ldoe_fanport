// PORTED_CLASS: Assets.Core.Game.Battle.Cats.KittenUiController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Cats
{
    public class KittenUiController : CatUiControllerBase
    {
        // PORTED_RVA: 0x4bec69c
        protected override void GenerateBody(CatGenerationController generator)
        {
            generator.GenerateKittenBody(Renderer, CatViewHelper.GetGenerationData(Manager.Player.Context, CatStack));
        }

        // PORTED_RVA: 0x4bec6f0
        public KittenUiController()
        {
        }
    }
}
