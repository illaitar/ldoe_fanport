// PORTED_CLASS: Assets.Core.Game.Battle.Gui.SlotMachine.CombinationVariantController
namespace Assets.Core.Game.Battle.Gui.SlotMachine
{
    public class CombinationVariantController : global::Assets.Core.Game.ControllerBase
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Gui.SlotMachine.CombinationVariantContainer _container;

        // PORTED_RVA: 0x4c9a41c
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.Gui.SlotMachine.CombinationVariantDescription combinationVariant)
        {
            int i = 0;
            for (; i < combinationVariant.ItemImages.Count && i < _container.ItemImages.Count; i++)
            {
                _container.ItemImages[i].sprite = manager.LoadManager.GetSprite(combinationVariant.ItemImages[i]);
            }
            for (; i < _container.ItemImages.Count; i++)
            {
                global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_container.ItemImages[i].gameObject, false);
            }
            double percent = global::System.Math.Round(combinationVariant.DropChance * 100f, 2);
            _container.DropChance.text = percent.ToString(global::System.Globalization.CultureInfo.InvariantCulture) + "%";
        }

        // PORTED_RVA: 0x4c9a694
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x4c9a698
        public CombinationVariantController()
        {
        }
    }
}
