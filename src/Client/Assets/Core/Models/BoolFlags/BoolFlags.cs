// PORTED_CLASS: Assets.Core.Models.BoolFlags.BoolFlags
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Models.Description;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;

namespace Assets.Core.Models.BoolFlags
{
    public class BoolFlags : DebugDictionary<string, BoolFlag>, IModel, ISerializableObject
    {
        private readonly BoolFlagsDescription _description;

        // PORTED_RVA: 0x5f383bc
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5f383c4
        public BoolFlags(BoolFlagsDescription description, ICollection<string> flags)
        {
            _description = description;
            foreach (string flag in _description.Flags)
            {
                Add(flag, new BoolFlag(flags.Contains(flag)));
            }
        }

        // PORTED_RVA: 0x5f3879c
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteArrayStart();
            bool hasPrevious = false;
            foreach (string flag in _description.Flags)
            {
                if (this[flag].IsActive)
                {
                    if (hasPrevious)
                    {
                        writer.NextValue();
                    }
                    writer.WriteValue(flag);
                    hasPrevious = true;
                }
            }
            writer.WriteArrayEnd();
        }

        // PORTED_RVA: 0x5f38c3c
        private static void LogFlagsNonExistentInReferences(IEnumerable<string> referencesFlags, IEnumerable<string> playerNodeFlags)
        {
            playerNodeFlags.Where(flag => !referencesFlags.Contains(flag)).ToList().ForEach(flag => { });
        }
    }
}
