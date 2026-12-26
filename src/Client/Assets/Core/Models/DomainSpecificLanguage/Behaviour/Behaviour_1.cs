// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.Behaviour`1
using System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public abstract class Behaviour<T> : IBehaviour where T : class, IBehaviourDescription
    {
        // PORTED_RVA: 0x7fa07a8
        public event Action BehaviourInited;

        // PORTED_RVA: 0x7fa08e0
        public bool Inited { get; private set; }

        // PORTED_RVA: 0x7fa08f0
        public T Description { get; }

        public abstract bool RunOnPlayerDeath { get; }

        // PORTED_RVA: 0x7fa08f8
        protected CharacterModel Owner { get; private set; }

        // PORTED_RVA: 0x7fa0908
        protected Behaviour(T description)
        {
            Description = description;
        }

        public abstract void Update(double dt, Player player, LocationModel location, CharacterModel character, BattleContext battleContext);

        // PORTED_RVA: 0x7fa0938
        public IBehaviourDescription GetDescription()
        {
            return Description;
        }

        // PORTED_RVA: 0x7fa0940
        public virtual void Reset()
        {
        }

        // PORTED_RVA: 0x7fa0944
        public virtual void Skip()
        {
        }

        // PORTED_RVA: 0x7fa0948
        public virtual void UnSkip()
        {
        }

        // PORTED_RVA: 0x7fa094c
        public void Init(CharacterModel behaviourOwner)
        {
            if (Inited)
            {
                return;
            }

            Inited = true;
            Owner = behaviourOwner;
            Bind(behaviourOwner);
            OnInit();
            BehaviourInited?.Invoke();
        }

        // PORTED_RVA: 0x7fa09cc
        protected virtual void Bind(CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x7fa09d0
        public void Dispose(CharacterModel characterModel)
        {
            if (!Inited)
            {
                return;
            }

            Inited = false;
            Description.DisposeReward.Award(characterModel, characterModel.Context.Arguments);
            OnDispose(characterModel);
            Owner = null;
        }

        // PORTED_RVA: 0x7fa0b5c
        protected virtual void OnInit()
        {
        }

        // PORTED_RVA: 0x7fa0b60
        protected virtual void OnDispose(CharacterModel characterModel)
        {
        }
    }
}
