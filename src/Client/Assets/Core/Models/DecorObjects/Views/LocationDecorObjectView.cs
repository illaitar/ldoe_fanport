// PORTED_CLASS: Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DecorObjects.Views
{
    public class LocationDecorObjectView : TypedDescription
    {
        public string Sound { get; private set; }
        public string ActivationSound { get; private set; }
        public string Prefab { get; private set; }
        public string TriggerId { get; private set; }
        public string Addressable { get; private set; }
        public Vector3 TriggerSize { get; private set; }
        public Vector2 RotationRandom { get; private set; }
        public float TranslateRandom { get; private set; }
        public int Damage { get; private set; }
        public HashSet<string> TriggerAvatars { get; private set; }
        public bool UseCombine { get; private set; }

        // PORTED_RVA: 0x5e223ac
        public LocationDecorObjectView(string id, IDictionary<string, object> node) : base(id, node)
        {
            Prefab = node.GetString("prefab", "");
            Sound = node.GetString("sound", "");
            ActivationSound = node.GetString("activation_sound", "");
            TriggerId = node.GetString("trigger_id", "");
            Addressable = node.GetString("addressable", "");
            Damage = node.GetInt("damage", 0);
            RotationRandom = node.GetVector2("rotation_random", default);
            TranslateRandom = node.GetFloat("translate_random", 0f);
            TriggerSize = node.GetVector3("trigger_size", default);
            TriggerAvatars = new HashSet<string>(node.GetStringList("trigger_avatars"));
            UseCombine = node.GetBool("use_combine", false);
        }

        // PORTED_RVA: 0x5e22760
        private void DebugAddressables()
        {
        }
    }
}
