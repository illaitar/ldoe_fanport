// PORTED_CLASS: Assets.Core.Game.Battle.Character.CharacterControllerEffects
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Effect;
using Assets.Core.Models.Effect.Views;
using Assets.Core.Models.Effect.Views.ViewDescriptions;
using Assets.Core.Models.Effects;

namespace Assets.Core.Game.Battle.Character
{
    public class CharacterControllerEffects : IDisposable
    {
        private readonly IList<IEffect> _effectsToAdd;
        private readonly HashSet<IEffect> _effectsToRemove;
        private readonly IList<IEffectView> _effectViews;
        private GameManager _manager;
        private CharacterController _characterController;
        private Effects _modelEffects;

        // PORTED_RVA: 0x4bb1b30
        public void Init(GameManager manager, CharacterController characterController)
        {
            _manager = manager;
            _characterController = characterController;
            _modelEffects = _characterController.Model.Effects;
            foreach (IEffect effect in _modelEffects.EffectsData)
            {
                OnEffectAdded(effect);
            }
            _modelEffects.OnAdded += OnEffectAdded;
            _modelEffects.OnRemoved += OnEffectRemoved;
        }

        // PORTED_RVA: 0x4bb1d60
        private void OnEffectAdded(IEffect effect)
        {
            if (effect.Description.CreateView)
            {
                _effectsToAdd.Add(effect);
            }
        }

        // PORTED_RVA: 0x4bb1f04
        private void OnEffectRemoved(IEffect effect)
        {
            if (effect.Description.CreateView)
            {
                _effectsToRemove.Add(effect);
            }
        }

        // PORTED_RVA: 0x4bb2054
        private void AddEffectView(IEffect effect)
        {
            if (!effect.Description.CreateView)
            {
                return;
            }
            IEffectViewDescription description = _manager.References.EffectViews.Get<IEffectViewDescription>(effect.Description.Id);
            IEffectView view = FactoryManager.Factory.Build<IEffectView>(description.Type, description, _manager, _characterController, effect);
            _effectViews.Add(view);
        }

        // PORTED_RVA: 0x4bb2504
        public void Update(float deltaTime)
        {
            if (_effectsToAdd.Count > 0)
            {
                for (int i = 0; i < _effectsToAdd.Count; i++)
                {
                    AddEffectView(_effectsToAdd[i]);
                }
                _effectsToAdd.Clear();
            }
            if (_effectsToRemove.Count > 0)
            {
                for (int i = 0; i < _effectViews.Count; )
                {
                    IEffectView view = _effectViews[i];
                    IEffect effect = view.GetEffect();
                    if (_effectsToRemove.Contains(effect) && view.CanBeRemovedRightNow)
                    {
                        view.Dispose();
                        _effectViews.RemoveAt(i);
                        _effectsToRemove.Remove(effect);
                    }
                    else
                    {
                        i++;
                    }
                }
            }
            for (int i = 0; i < _effectViews.Count; i++)
            {
                _effectViews[i].Update(deltaTime);
            }
        }

        // PORTED_RVA: 0x4bb2ba0
        public void Dispose()
        {
            if (_characterController != null)
            {
                _modelEffects.OnAdded -= OnEffectAdded;
                _modelEffects.OnRemoved -= OnEffectRemoved;
                for (int i = 0; i < _effectViews.Count; i++)
                {
                    _effectViews[i].Dispose();
                }
                _effectViews.Clear();
            }
            _characterController = null;
        }

        // PORTED_RVA: 0x4bb2eac
        public CharacterControllerEffects()
        {
            _effectsToAdd = new List<IEffect>();
            _effectsToRemove = new HashSet<IEffect>();
            _effectViews = new List<IEffectView>();
        }
    }
}
