// PORTED_CLASS: Assets.Core.Game.Dialogs.Craft.Controllers.DescriptionResourceCostsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Manager;
using Assets.Core.Game.Dialogs.Craft.Containers;

namespace Assets.Core.Game.Dialogs.Craft.Controllers
{
    public class DescriptionResourceCostsController : ControllerBase
    {
        public DescriptionResourceCostsContainer Container;

        // PORTED_RVA: 0x521c188
        public void Init(GameManager manager)
        {
            Container.Init(manager);
        }

        // PORTED_RVA: 0x521de6c
        public override void Dispose()
        {
            Container.Dispose();
        }

        // PORTED_RVA: 0x521dfb4
        public DescriptionResourceCostsController()
        {
        }
    }
}
