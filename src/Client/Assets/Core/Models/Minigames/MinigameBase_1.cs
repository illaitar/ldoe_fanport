// PORTED_CLASS: Assets.Core.Models.Minigames.MinigameBase`1
using System;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.Minigames
{
    public abstract class MinigameBase<T> : IMinigame, IIdentified where T : MinigameDescription
    {
        protected BattleContext Context;

        // PORTED_RVA: 0x746cc6c
        public event Action<float> ScoreEarned;

        // PORTED_RVA: 0x746cc44
        public string Id => Description.Id;

        public T Description { get; private set; }
        public bool Completed { get; private set; }
        public bool Inited { get; protected set; }

        // PORTED_RVA: 0x746cdec
        public MinigameBase(BattleContext context, T description)
        {
            Context = context;
            Description = description;
        }

        public abstract void Init(BattleContext battleContext, Arguments.Arguments minigameArguments);
        public abstract void Update(float delta);

        // PORTED_RVA: 0x746ce30
        public void Complete(float score = 0f)
        {
            if (!Completed)
            {
                Completed = true;
                ScoreEarned?.Invoke(score);
            }
        }

        // PORTED_RVA: 0x746ce5c
        public void Interrupt()
        {
            Complete(0f);
        }

        public abstract void Dispose();
    }
}
