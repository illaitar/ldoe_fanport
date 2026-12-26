// PORTED_CLASS: Assets.Core.Models.Effects.RespawnEffectsTransfer
using System.Linq;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Effect;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.Effects
{
    public static class RespawnEffectsTransfer
    {
        // PORTED_RVA: 0x5de2a90
        public static void Transfer(CharacterModel from, CharacterModel to)
        {
            foreach (IEffect effect in from.Effects)
            {
                if (effect.Description.SurviveDeath
                    && !effect.IsOver
                    && effect is IRestartableEffect
                    && effect is ITimeEffect timeEffect
                    && !to.Effects.Any(existing => existing.Description.Id == effect.Description.Id))
                {
                    IEffect added = to.Effects.Add(effect.Description.Id);
                    if (added is IRestartableEffect restartable)
                    {
                        restartable.SetElapsedTime(timeEffect.Progress);
                    }
                }
            }

            LimitedResource health = to.Stats.Get<LimitedResource>("health");
            health.SetAmount(health.Maximum);
        }
    }
}
