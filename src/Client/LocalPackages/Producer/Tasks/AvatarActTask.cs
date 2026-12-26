// PORTED_CLASS: LocalPackages.Producer.Tasks.AvatarActTask
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Runtime;
using UnityEngine;

namespace LocalPackages.Producer.Tasks
{
    public class AvatarActTask : ProducerTask<AvatarActTaskDescription>
    {
        private float _duration;
        private float _startedAt;

        // PORTED_RVA: 0x4628ba4
        public override bool IsInstant => Description.Duration.FallbackValue <= 0f;

        // PORTED_RVA: 0x4628c10
        public override bool NeedsTick => !IsInstant;

        // PORTED_RVA: 0x4629888
        private float Elapsed => (Context.Clock?.Now ?? 0f) - _startedAt;

        // PORTED_RVA: 0x4628b44
        public AvatarActTask(AvatarActTaskDescription description, IProducerContext context) : base(description, context)
        {
        }

        // PORTED_RVA: 0x4628c30
        protected override void OnStart()
        {
            _duration = Description.Duration.Read(Values);
            _startedAt = Context.Clock?.Now ?? 0f;

            string trackingKey = Description.TrackingKey.Read(Values);
            CharacterModel character = ProducerAvatars.Resolve(Context, trackingKey, Description.Id, "AvatarAct");
            if (character != null)
            {
                Look(character);
                Animate(character);
                Speak(character);
                Sound(character);
                if (_duration > 0f)
                {
                    return;
                }
            }

            Complete();
        }

        // PORTED_RVA: 0x4629854
        protected override bool CanComplete()
        {
            if (_duration > 0f)
            {
                return Elapsed >= _duration;
            }

            return true;
        }

        // PORTED_RVA: 0x46299b4
        public override string GetRuntimeDisplayValue()
        {
            if (TaskState != ProducerTaskState.Running || _duration <= 0f)
            {
                return null;
            }

            float elapsed = Math.Min(Elapsed, _duration);
            return FormattableString.Invariant($"Действует: {elapsed:F1} с / {_duration:F1} с");
        }

        // PORTED_RVA: 0x462900c
        private void Animate(CharacterModel character)
        {
            if (!string.IsNullOrEmpty(Description.AnimatorInteger))
            {
                character.CallAnimatorSetInteger(Description.AnimatorInteger, Description.AnimatorIntegerValue);
            }

            string animation = Description.Animation.Read(Values);
            if (!string.IsNullOrEmpty(animation))
            {
                int index = Description.AnimationIndex.Read(Values);
                character.CallAnimation(animation, index, null, -1);
            }
        }

        // PORTED_RVA: 0x4629188
        private void Speak(CharacterModel character)
        {
            string phrase = PickPhrase();
            if (string.IsNullOrEmpty(phrase))
            {
                return;
            }

            float duration = _duration > 0f ? _duration : 2f;
            if (!Description.PhrasePlayerName)
            {
                character.CallPhrase(phrase, Description.PhraseHud, duration, true);
                return;
            }

            var player = Context.EntityContext?.Player;
            var formatNode = new Dictionary<string, object>
            {
                ["label"] = new Dictionary<string, object>
                {
                    ["type"] = "translate",
                    ["term"] = phrase
                },
                ["params"] = new List<object>
                {
                    new Dictionary<string, object>
                    {
                        ["type"] = "player_name_label"
                    }
                }
            };

            ILabel label = FactoryManager.Factory.Build<ILabel>("format", new object[] { formatNode });
            string text = label.GetLabel(player, Context.Arguments);
            character.CallPhrase(text, Description.PhraseHud, duration, false);
        }

        // PORTED_RVA: 0x4629b1c
        private string PickPhrase()
        {
            List<string> variants = Description.PhraseVariants;
            if (variants != null && variants.Count > 0)
            {
                return variants[UnityEngine.Random.Range(0, variants.Count)];
            }

            return Description.Phrase.Read(Values);
        }

        // PORTED_RVA: 0x462978c
        private void Sound(CharacterModel character)
        {
            string sound = Description.Sound.Read(Values);
            if (!string.IsNullOrEmpty(sound))
            {
                character.CallPlaySound(sound);
            }
        }

        // PORTED_RVA: 0x4628ebc
        private void Look(CharacterModel character)
        {
            if (!TryResolveLookPoint(character, out Vector3 point))
            {
                return;
            }

            Vector3 dir = point - character.Position;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.0001f)
            {
                return;
            }

            character.SetRotation(dir.normalized.RotationVector());
        }

        // PORTED_RVA: 0x4629c20
        private bool TryResolveLookPoint(CharacterModel character, out Vector3 point)
        {
            point = Vector3.zero;
            switch (Description.LookAt)
            {
                case AvatarLookAtMode.Target:
                {
                    CharacterModel target = null;
                    if (character.TargetPlayer)
                    {
                        target = Context.EntityContext?.Player?.Character;
                    }
                    else
                    {
                        if (character.CurrentTarget.Item is LocationObjectModel obj)
                        {
                            point = obj.Position;
                            return true;
                        }

                        if (!string.IsNullOrEmpty(character.TargetIndex))
                        {
                            target = Context.Location.Characters.GetItem(character.TargetIndex);
                        }
                    }

                    if (ProducerAvatars.IsAlive(target))
                    {
                        point = target.Position;
                        return true;
                    }

                    return false;
                }
                case AvatarLookAtMode.Player:
                {
                    CharacterModel playerAvatar = Context.EntityContext?.Player?.Character;
                    if (ProducerAvatars.IsAlive(playerAvatar))
                    {
                        point = playerAvatar.Position;
                        return true;
                    }

                    return false;
                }
                case AvatarLookAtMode.Position:
                {
                    Vector3 lookPos = Values.Read("look_position", Description.LookPosition);
                    point = ProducerAvatars.PoiPosition(Context, lookPos, Description.LookPoiId);
                    return true;
                }
                case AvatarLookAtMode.Tracked:
                {
                    string lookKey = Description.LookTrackingKey.Read(Values);
                    CharacterModel tracked = ProducerAvatars.Resolve(Context, lookKey, Description.Id, "AvatarAct");
                    if (tracked != null)
                    {
                        point = tracked.Position;
                        return true;
                    }

                    return false;
                }
                default:
                    return false;
            }
        }
    }
}
