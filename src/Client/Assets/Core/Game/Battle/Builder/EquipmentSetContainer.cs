// PORTED_CLASS: Assets.Core.Game.Battle.Builder.EquipmentSetContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class EquipmentSetContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject Root;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _hatGameObject;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _shirtGameObject;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _pantsGameObject;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _bootsGameObject;
        // PORTED_RVA: 0x4c343ac
        [field: global::UnityEngine.SerializeField]
        public string EquipSetId { get; private set; }

        // PORTED_RVA: 0x4c343bc
        public void SetActive(bool isActive)
        {
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(Root, isActive);
        }

        // PORTED_RVA: 0x4c343c8
        public void SetView(bool showHat, bool showShirt, bool showPants, bool showBoots)
        {
            if (_hatGameObject != null)
            {
                global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_hatGameObject, showHat);
            }

            if (_shirtGameObject != null)
            {
                global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_shirtGameObject, showShirt);
            }

            if (_pantsGameObject != null)
            {
                global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_pantsGameObject, showPants);
            }

            if (_bootsGameObject != null)
            {
                global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_bootsGameObject, showBoots);
            }
        }

        // PORTED_RVA: 0x4c34518
        public EquipmentSetContainer()
        {
        }
    }
}
