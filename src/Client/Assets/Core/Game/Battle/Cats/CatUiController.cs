// PORTED_CLASS: Assets.Core.Game.Battle.Cats.CatUiController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Cats
{
    public class CatUiController : CatUiControllerBase
    {
        // PORTED_RVA: 0x4bec3c0
        protected override void GenerateBody(CatGenerationController generator)
        {
            generator.GenerateCatBody(Renderer, CatViewHelper.GetGenerationData(Manager.Player.Context, CatStack));
        }

        // PORTED_RVA: 0x4bec414
        public CatUiController()
        {
        }
    }
}
