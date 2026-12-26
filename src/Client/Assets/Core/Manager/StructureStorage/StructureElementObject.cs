// PORTED_CLASS: Assets.Core.Manager.StructureStorage.StructureElementObject
namespace Assets.Core.Manager.StructureStorage
{
    public class StructureElementObject : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private string _id;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Gui.UIHighlightTips.StructureHighlightType _structureHighlightType;

        // PORTED_RVA: 0x57d4d08
        public string Id => _id;

        // PORTED_RVA: 0x57d4d10
        public global::Assets.Core.Game.Battle.Gui.UIHighlightTips.StructureHighlightType StructureHighlightType => _structureHighlightType;

        // PORTED_RVA: 0x57d4d18
        // PORTED_RVA: 0x57d4d20
        public global::Assets.Core.Models.Builder.Building.IBuilding Building { get; private set; }

        // PORTED_RVA: 0x57d4d28
        // PORTED_RVA: 0x57d4d30
        public bool IsInited { get; private set; }

        // PORTED_RVA: 0x57d4d38
        private void Awake()
        {
            Register();
        }

        // PORTED_RVA: 0x57d4d90
        public void ChangeUIId(string newId)
        {
            UnRegister();
            _id = newId;
            Register();
        }

        // PORTED_RVA: 0x57d4e18
        public void Init(global::Assets.Core.Models.Builder.Building.IBuilding building)
        {
            Building = building;
            IsInited = true;
        }

        // PORTED_RVA: 0x57d4d3c
        private void Register()
        {
            global::Assets.Core.Manager.StructureStorage.StructureElementsStorage.Register(this);
        }

        // PORTED_RVA: 0x57d4dc4
        private void UnRegister()
        {
            global::Assets.Core.Manager.StructureStorage.StructureElementsStorage.UnRegister(this);
        }

        // PORTED_RVA: 0x57d50b0
        private void OnDestroy()
        {
            UnRegister();
        }

        // PORTED_RVA: 0x57d50b4
        public StructureElementObject()
        {
        }
    }
}
