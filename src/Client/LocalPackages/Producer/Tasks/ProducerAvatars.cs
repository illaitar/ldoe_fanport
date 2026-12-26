// PORTED_CLASS: LocalPackages.Producer.Tasks.ProducerAvatars
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.LocationObjectChecker;
using Assets.Core.Models.Users.Reasoner;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace LocalPackages.Producer.Tasks
{
    internal static class ProducerAvatars
    {
        // PORTED_RVA: 0x4791308
        public static CharacterModel Resolve(IProducerContext context, string trackingKey, string nodeId, string nodeType)
        {
            if (string.IsNullOrEmpty(trackingKey) || context == null)
            {
                return null;
            }

            LocationModel location = context.Location;
            if (location == null)
            {
                return null;
            }

            HashSet<string> tracked = context.EntityTracker?.GetAll(trackingKey);
            if (tracked == null)
            {
                return null;
            }

            foreach (string uid in tracked)
            {
                CharacterModel item = location.Characters.GetItem(uid);
                if (item != null && !item.IsDead && !item.IsDisposed)
                {
                    return item;
                }
            }

            return null;
        }

        // PORTED_RVA: 0x47a2c5c
        public static CharacterModel Reacquire(CharacterModel cached, IProducerContext context, string trackingKey, string nodeId, string nodeType)
        {
            if (cached != null && !cached.IsDead && !cached.IsDisposed)
            {
                return cached;
            }

            return Resolve(context, trackingKey, nodeId, nodeType);
        }

        // PORTED_RVA: 0x47aa578
        public static Vector3 PoiPosition(IProducerContext context, Vector3 position, string poiId)
        {
            if (context == null)
            {
                _ = string.IsNullOrEmpty(poiId);
                return position;
            }

            LocationModel location = context.Location;
            if (!string.IsNullOrEmpty(poiId) && location != null)
            {
                return location.AdjustPositionRelativeToPointOfInterest(position, poiId, true);
            }

            return position;
        }

        // PORTED_RVA: 0x4795efc
        public static bool IsAlive(CharacterModel character)
        {
            return character != null && !character.IsDead && !character.IsDisposed;
        }

        // PORTED_RVA: 0x47aa698
        public static bool IsRegistered(CharacterModel character)
        {
            return character.Behaviour != null && character.Behaviour.Inited;
        }

        // PORTED_RVA: 0x47aa750
        public static bool IsIdle(CharacterModel character)
        {
            return character.States["default"].Activated;
        }

        // PORTED_RVA: 0x47aa88c
        public static bool IsRunning(ILocationAction action)
        {
            return action != null && action.CurrentStatus == LocationActionStatus.Running;
        }

        // PORTED_RVA: 0x47aa938
        public static string BlockedReason(CharacterModel character)
        {
            if (character == null || character.IsDead || character.IsDisposed)
            {
                return "Ждёт: нет аватара";
            }

            if (!IsRegistered(character))
            {
                return "Ждёт: нет вьюхи";
            }

            return IsIdle(character) ? null : "Ждёт: занят";
        }

        // PORTED_RVA: 0x4791594
        public static float Share(IResource stat)
        {
            if (stat is IMaximizedResource maximized && maximized.Maximum > 0f)
            {
                return (float)maximized.GetAmount() / maximized.Maximum;
            }

            return 0f;
        }

        // PORTED_RVA: 0x47a7c98
        public static BattleContext BattleContextOf(IProducerContext context)
        {
            if (context == null)
            {
                return null;
            }

            BattleContext battleContext = context.EntityContext?.BattleContext;
            if (battleContext != null)
            {
                return battleContext;
            }

            return context.Location?.BattleContext;
        }

        // PORTED_RVA: 0x47aa408
        public static bool IsHostileToPlayer(IProducerContext context, CharacterModel character)
        {
            if (context == null)
            {
                return false;
            }

            CharacterModel playerAvatar = context.EntityContext?.Player?.Character;
            if (playerAvatar == null || playerAvatar == character)
            {
                return false;
            }

            if (character.Attitude != Attitude.Aggressive)
            {
                return false;
            }

            BattleContext battleContext = BattleContextOf(context);
            if (battleContext == null)
            {
                return false;
            }

            List<string> checkers = battleContext.References.LocationObjectDescriptions[character.LocationObjectId].AttackSelectCheckers;
            Dictionary<string, ILocationObjectChecker> checkerMap = battleContext.References.LocationObjectCheckers;
            foreach (string key in checkers)
            {
                if (!checkerMap[key].Check(battleContext, playerAvatar, character, EmptyReasoner.Default))
                {
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x47aa9f0
        public static void CancelActions(CharacterModel character, IProducerContext context)
        {
            if (context == null)
            {
                return;
            }

            LocationModel location = context.Location;
            if (character == null || location == null || character.IsDead || character.IsDisposed || !IsRegistered(character))
            {
                return;
            }

            var references = context.EntityContext?.References;
            if (references?.LocationActions != null
                && references.LocationActions.TryGetValue("cancel_character_action", out LocationActionDescriptionBase desc)
                && desc is CharacterStateChangeLocationActionDescription stateChangeDesc)
            {
                var action = new CharacterStateActivateLocationAction(stateChangeDesc, BattleContextOf(context), character, null);
                location.Actions.AddAction(action);
            }
        }

        // PORTED_RVA: 0x47aaca4
        public static void CancelActionsExceptStrike(CharacterModel character, IProducerContext context)
        {
            if (character != null && !character.IsDead && !character.IsDisposed && character.States["attacking"].Activated)
            {
                return;
            }

            CancelActions(character, context);
        }
    }
}
