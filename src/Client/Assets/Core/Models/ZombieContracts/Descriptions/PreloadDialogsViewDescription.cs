// PORTED_CLASS: Assets.Core.Models.ZombieContracts.Descriptions.PreloadDialogsViewDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Extensions;
using Kefir;

namespace Assets.Core.Models.ZombieContracts.Descriptions
{
    public class PreloadDialogsViewDescription : IDescription, IIdentified
    {
        private readonly List<string> _lowMemoryDialogIds;
        private readonly List<string> _highMemoryDialogIds;

        public string Id { get; }

        // PORTED_RVA: 0x5b73f34
        public PreloadDialogsViewDescription(string id, IDictionary<string, object> descrNode)
        {
            _lowMemoryDialogIds = descrNode.GetStringList("low_memory_dialogs_ids");
            _highMemoryDialogIds = descrNode.GetStringList("high_memory_dialogs_ids");
        }

        // PORTED_RVA: 0x5b73fdc
        public IEnumerable<string> GetDialogsIds(DeviceRAMType ramType)
        {
            return ramType < DeviceRAMType.Middle ? _lowMemoryDialogIds : _highMemoryDialogIds;
        }
    }
}
