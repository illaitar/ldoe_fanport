// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.EmptyWorkbenchFreeSkipsHandler
using Assets.Core.Any;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Common.ReactCore;

namespace Assets.Core.Models.Builder.Workbench
{
    public class EmptyWorkbenchFreeSkipsHandler : IWorkbenchFreeSkipsHandler, IController, IModel, ISerializableObject
    {
        // PORTED_RVA: 0x5e7d78c
        public bool IsSerializable => false;

        // PORTED_RVA: 0x5e7d794
        public void Activate()
        {
        }

        // PORTED_RVA: 0x5e7d798
        public bool FreeSkipAvailable(string recipeId)
        {
            return false;
        }

        // PORTED_RVA: 0x5e7d7a0
        public int GetFreeSkipsCount(string recipeId)
        {
            return 0;
        }

        // PORTED_RVA: 0x5e7d7a8
        public void ConsumeSkip(string recipeId)
        {
        }

        // PORTED_RVA: 0x5e7d7ac
        public void Serialize(ISerializeWriter writer)
        {
        }

        // PORTED_RVA: 0x5e7d7b0
        public void Deactivate()
        {
        }

        // PORTED_RVA: 0x5e7d7b4
        public EmptyWorkbenchFreeSkipsHandler()
        {
        }
    }
}
