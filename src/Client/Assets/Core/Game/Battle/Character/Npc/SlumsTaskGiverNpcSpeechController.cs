// PORTED_CLASS: Assets.Core.Game.Battle.Character.Npc.SlumsTaskGiverNpcSpeechController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Linq;

namespace Assets.Core.Game.Battle.Character.Npc
{
    public class SlumsTaskGiverNpcSpeechController : global::Assets.Core.Game.Battle.Character.Npc.BaseNpcSpeechController
    {
        private readonly global::System.Collections.Generic.List<string> _phrases;
        private int _index;
        private float _lastBubbleShowTs;

        // PORTED_RVA: 0x4bcda90
        public SlumsTaskGiverNpcSpeechController(global::Assets.Core.Any.SpeechHud.SpeechController speechController, float duration, long cooldown, global::System.Collections.Generic.List<string> phrases, global::Assets.Core.Sync.TargetSystem.Views.TargetFinderView playerUseFinder, global::Assets.Core.Sync.TargetSystem.Views.TargetTriggerView npcTrigger, global::Framework.Legacy.Core.Now.INow now)
            : base(playerUseFinder, npcTrigger, speechController, npcTrigger.Transform, cooldown, duration, now)
        {
            _phrases = phrases.Select(x => global::I2.Loc.LocalizationManager.GetTermTranslation(x, true, 0, true, false, null, null, true)).ToList();
            _index = new global::System.Random().Next(_phrases.Count);
        }

        // PORTED_RVA: 0x4bcdc84
        protected override string GetPhrase()
        {
            if (_phrases.Count <= 0)
            {
                return "";
            }

            _index++;
            return _phrases[_index % _phrases.Count];
        }
    }
}
