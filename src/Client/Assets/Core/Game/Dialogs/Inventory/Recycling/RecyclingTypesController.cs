// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Recycling.RecyclingTypesController
namespace Assets.Core.Game.Dialogs.Inventory.Recycling
{
    public class RecyclingTypesController : global::Assets.Core.Game.ControllerBase
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject Root;
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.Recycling.RecyclingItemExperienceBar> ItemExperienceList;

        // PORTED_RVA: 0x50a8370
        public void Init(global::Assets.Core.Manager.GameManager manager)
        {
            int i = 0;
            foreach (var kvp in manager.References.RecyclingView.RecyclingTypes)
            {
                var expRes = manager.Player.Resources.Get<global::Assets.Core.Models.Resources.IExperienceResource>(kvp.Value);
                ItemExperienceList[i].Init(manager, expRes);
                i++;
            }
            while (i < ItemExperienceList.Count)
            {
                ItemExperienceList[i].Dispose();
                i++;
            }
        }

        // PORTED_RVA: 0x50a8d7c
        public void SetActive(bool state)
        {
            if (Root.activeSelf != state)
            {
                Root.SetActive(state);
            }
        }

        // PORTED_RVA: 0x50ac1b8
        public override void Dispose()
        {
            foreach (var bar in ItemExperienceList)
            {
                bar.Dispose();
            }
        }

        // PORTED_RVA: 0x50ac2ec
        public RecyclingTypesController()
        {
        }
    }
}
