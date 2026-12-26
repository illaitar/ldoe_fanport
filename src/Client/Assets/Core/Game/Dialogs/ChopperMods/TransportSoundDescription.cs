// PORTED_CLASS: Assets.Core.Game.Dialogs.ChopperMods.TransportSoundDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.ChopperMods
{
    public class TransportSoundDescription
    {
        public readonly string TransportBrokenSound;
        public readonly string TransportStartSound;
        public readonly string TransportStopSound;
        public readonly string TransportRideSound;
        public readonly string TransportIdleSound;
        public readonly string TransportCollisionHitSound;
        public readonly string TransportPushingSound;
        public readonly string TransportExhaustShot;
        public readonly string AccelerationSound;
        public readonly string BrakingSound;
        public readonly string SpecialIdleSound;
        public readonly string OutOfFuelSound;
        public readonly string ReverseEngineSound;

        // PORTED_RVA: 0x527855c
        public string NitroSound { get; }

        // PORTED_RVA: 0x5278564
        public TransportSoundDescription(IDictionary<string, object> descrNode)
        {
            NitroSound = descrNode.GetString("nitro_sound", "sounds/chopper/nitro");
            TransportCollisionHitSound = descrNode.GetString("collision_hit_sound", "");
            TransportIdleSound = descrNode.GetString("idle_sound", "");
            TransportRideSound = descrNode.GetString("ride_sound", "");
            TransportStopSound = descrNode.GetString("stop_sound", "");
            TransportStartSound = descrNode.GetString("start_sound", "");
            TransportBrokenSound = descrNode.GetString("broken_sound", "");
            TransportPushingSound = descrNode.GetString("ride_fuel_off_sound", "");
            TransportExhaustShot = descrNode.GetString("shoot_sound", "");
            AccelerationSound = descrNode.GetString("acceleration_sound", "");
            BrakingSound = descrNode.GetString("braking_sound", "");
            SpecialIdleSound = descrNode.GetString("special_idle_sound", "");
            OutOfFuelSound = descrNode.GetString("out_of_fuel_sound", "");
            ReverseEngineSound = descrNode.GetString("reverse_engine_sound", "");
        }
    }
}
