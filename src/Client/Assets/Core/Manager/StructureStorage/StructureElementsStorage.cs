// PORTED_CLASS: Assets.Core.Manager.StructureStorage.StructureElementsStorage
namespace Assets.Core.Manager.StructureStorage
{
    public static class StructureElementsStorage
    {
        // PORTED_RVA: 0x57d5768
        private static readonly global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.HashSet<global::Assets.Core.Manager.StructureStorage.StructureElementObject>> Dictionary =
            new global::Assets.Core.Models.Description.Descriptions<global::System.Collections.Generic.HashSet<global::Assets.Core.Manager.StructureStorage.StructureElementObject>>();

        // PORTED_RVA: 0x57d50bc
        // PORTED_RVA: 0x57d51ac
        public static event global::System.Action<global::Assets.Core.Manager.StructureStorage.StructureElementObject> OnElementsAdd;

        // PORTED_RVA: 0x57d529c
        // PORTED_RVA: 0x57d5390
        public static event global::System.Action<global::Assets.Core.Manager.StructureStorage.StructureElementObject> OnElementsRemove;

        // PORTED_RVA: 0x57d4e3c
        public static void Register(global::Assets.Core.Manager.StructureStorage.StructureElementObject buildingElement)
        {
            if (!Dictionary.TryGetValue(buildingElement.Id, out global::System.Collections.Generic.HashSet<global::Assets.Core.Manager.StructureStorage.StructureElementObject> set))
            {
                set = new global::System.Collections.Generic.HashSet<global::Assets.Core.Manager.StructureStorage.StructureElementObject>();
                Dictionary.Add(buildingElement.Id, set);
            }

            set.Add(buildingElement);
            OnElementsAdd?.Invoke(buildingElement);
        }

        // PORTED_RVA: 0x57d4fb8
        public static void UnRegister(global::Assets.Core.Manager.StructureStorage.StructureElementObject buildingElement)
        {
            if (Dictionary.TryGetValue(buildingElement.Id, out global::System.Collections.Generic.HashSet<global::Assets.Core.Manager.StructureStorage.StructureElementObject> set))
            {
                set.Remove(buildingElement);
                OnElementsRemove?.Invoke(buildingElement);
            }
        }

        // PORTED_RVA: 0x57d5484
        public static global::System.Collections.Generic.IReadOnlyCollection<global::Assets.Core.Manager.StructureStorage.StructureElementObject> Get(string key)
        {
            if (!Dictionary.TryGetValue(key, out global::System.Collections.Generic.HashSet<global::Assets.Core.Manager.StructureStorage.StructureElementObject> set))
            {
                set = new global::System.Collections.Generic.HashSet<global::Assets.Core.Manager.StructureStorage.StructureElementObject>();
                Dictionary.Add(key, set);
            }

            ValidateUIElements(set);
            return set;
        }

        // PORTED_RVA: 0x57d55c0
        private static void ValidateUIElements(global::System.Collections.Generic.HashSet<global::Assets.Core.Manager.StructureStorage.StructureElementObject> hashSet)
        {
            hashSet.RemoveWhere(item => item == null);
        }

        // PORTED_RVA: 0x57d56c0
        [global::UnityEngine.RuntimeInitializeOnLoadMethod(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            OnElementsAdd = null;
            OnElementsRemove = null;
            Dictionary.Clear();
        }
    }
}
