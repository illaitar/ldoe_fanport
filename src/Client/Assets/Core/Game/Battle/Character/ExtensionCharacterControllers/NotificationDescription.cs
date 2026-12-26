// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.NotificationDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers
{
    public class NotificationDescription
    {
        // PORTED_RVA: 0x4bd3e50
        // PORTED_RVA: 0x4bd3e5c
        public global::UnityEngine.Color Color { get; private set; }

        // PORTED_RVA: 0x4bd3e68
        // PORTED_RVA: 0x4bd3e70
        public global::UnityEngine.Vector2 Offset { get; private set; }

        // PORTED_RVA: 0x4bd3e78
        // PORTED_RVA: 0x4bd3e80
        public bool Arrow { get; private set; }

        // PORTED_RVA: 0x4bd3e88
        public NotificationDescription(global::System.Collections.Generic.IDictionary<string, object> node)
        {
            Offset = node.GetVector2("offset", global::UnityEngine.Vector2.zero);
            Arrow = node.GetBool("arrow", false);
            Color = node.GetColor("color", new global::UnityEngine.Color(174f / 255f, 174f / 255f, 174f / 255f, 1f));
        }
    }
}
