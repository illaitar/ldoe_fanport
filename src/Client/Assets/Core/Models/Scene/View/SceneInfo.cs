// PORTED_CLASS: Assets.Core.Models.Scene.View.SceneInfo
namespace Assets.Core.Models.Scene.View
{
    public class SceneInfo
    {
        // PORTED_RVA: 0x5c0a908
        public string Name { get; }

        // PORTED_RVA: 0x5c0a910
        public string ControllerName { get; }

        // PORTED_RVA: 0x5c0a8c0
        public SceneInfo(string name, string controllerName)
        {
            Name = name;
            ControllerName = controllerName;
        }
    }
}
