// PORTED_CLASS: Assets.Core.Models.Companions.CompanionCampPickTask
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Characters;
using LocalPackages.Producer.Runtime;
using LocalPackages.Producer.Tasks;
using UnityEngine;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionCampPickTask : ProducerTask<CompanionCampPickTaskDescription>
    {
        private readonly CompanionCampFurniture _furniture = new CompanionCampFurniture();
        private readonly List<CompanionCampActivityDescription> _available = new List<CompanionCampActivityDescription>();
        private readonly Dictionary<string, float> _readyAt = new Dictionary<string, float>();
        private readonly Dictionary<string, CompanionCampSpot> _spots = new Dictionary<string, CompanionCampSpot>();
        private CharacterModel _character;
        private string _previous;
        private string _handOff;

        // PORTED_RVA: 0x450135c
        public override bool IsInstant => true;

        // PORTED_RVA: 0x4501364
        public override bool NeedsTick => false;

        // PORTED_RVA: 0x44fe388
        public float Radius => Description.Radius.Read(Values);

        // PORTED_RVA: 0x450136c
        private float Now => Context.Clock?.Now ?? 0f;

        // PORTED_RVA: 0x45011cc
        public CompanionCampPickTask(CompanionCampPickTaskDescription description, IProducerContext context)
            : base(description, context)
        {
        }

        // PORTED_RVA: 0x44fb988
        public static CompanionCampPickTask Find(Producer producer)
        {
            return producer?.Tasks.OfType<CompanionCampPickTask>().FirstOrDefault();
        }

        // PORTED_RVA: 0x44fe2c0
        internal bool TryTakeSpot(string activityId, CompanionCampSpot spot)
        {
            if (_handOff != activityId)
            {
                return false;
            }
            if (!_spots.TryGetValue(activityId, out CompanionCampSpot cached) || cached.Target == null)
            {
                return false;
            }
            _handOff = null;
            spot.CopyFrom(cached);
            return true;
        }

        // PORTED_RVA: 0x4501494
        protected override void OnStart()
        {
            StartPreviousCooldown();
            _character = null;
            _handOff = null;

            CompanionCampActivityDescription picked = Choose(true) ?? Choose(false);
            if (picked == null)
            {
                _previous = null;
                Context.Set(CompanionBlackboard.CampActivityKey, string.Empty);
            }
            else
            {
                _previous = picked.Id;
                if (picked.NeedsTarget)
                {
                    _handOff = picked.Id;
                }
                Context.Set(CompanionBlackboard.CampActivityKey, picked.Id ?? string.Empty);
            }
            Complete();
        }

        // PORTED_RVA: 0x450163c
        private void StartPreviousCooldown()
        {
            if (Description.TryGetActivity(_previous, out CompanionCampActivityDescription previous))
            {
                _readyAt[previous.Id] = Now + previous.RollCooldown();
            }
        }

        // PORTED_RVA: 0x4501714
        private CompanionCampActivityDescription Choose(bool skipCoolingDown)
        {
            _available.Clear();
            float totalWeight = 0f;
            foreach (CompanionCampActivityDescription activity in Description.Activities)
            {
                if (activity.Weight > 0f && (!skipCoolingDown || !IsCoolingDown(activity)) && IsAvailable(activity))
                {
                    _available.Add(activity);
                    totalWeight += activity.Weight;
                }
            }

            if (_available.Count == 0)
            {
                return null;
            }

            float roll = totalWeight * Random.value;
            foreach (CompanionCampActivityDescription activity in _available)
            {
                roll -= activity.Weight;
                if (roll < 0f)
                {
                    return activity;
                }
            }
            return _available[_available.Count - 1];
        }

        // PORTED_RVA: 0x4501aa8
        private bool IsCoolingDown(CompanionCampActivityDescription activity)
        {
            return _readyAt.TryGetValue(activity.Id, out float readyAt) && Now < readyAt;
        }

        // PORTED_RVA: 0x4501b38
        private bool IsAvailable(CompanionCampActivityDescription activity)
        {
            if (!activity.NeedsTarget)
            {
                return true;
            }
            if (_character == null)
            {
                string trackingKey = Description.TrackingKey.Read(Values);
                _character = ProducerAvatars.Resolve(Context, trackingKey, Description.Id, "CampPick");
            }
            if (!_spots.TryGetValue(activity.Id, out CompanionCampSpot spot))
            {
                spot = new CompanionCampSpot();
                _spots[activity.Id] = spot;
            }
            Vector3 campCenter = Context.Get(CompanionBlackboard.CampCenterKey, Vector3.zero);
            return _furniture.TryFind(Context.Location, _character, activity, campCenter, Radius, spot);
        }

        // PORTED_RVA: 0x4501ea8
        protected override void OnReset()
        {
            _character = null;
            _handOff = null;
        }
    }
}
