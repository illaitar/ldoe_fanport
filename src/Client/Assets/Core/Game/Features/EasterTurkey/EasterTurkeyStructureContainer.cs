// PORTED_CLASS: Assets.Core.Game.Features.EasterTurkey.EasterTurkeyStructureContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Features.AnimalFarm;
using UnityEngine;

namespace Assets.Core.Game.Features.EasterTurkey
{
    public class EasterTurkeyStructureContainer : AnimalFarmStructureContainerBase
    {
        [Header("Optional visuals (can be null)")]
        public GameObject WaitingVisual;

        public GameObject WorkingVisual;
        public GameObject ReadyVisual;

        [Header("Pen turkey visual")]
        public Transform PenTurkeyRoot;

        public Transform PenTurkeySpawnPoint;
        public Transform[] PenTurkeyMovePoints;
        public Animator PenTurkeyAnimator;

        [Header("Pen turkey movement")]
        public Transform PenTurkeyFavoritePoint;

        public Transform AwayTurkeyPoint;

        [Range(0f, 1f)]
        public float PenTurkeyFavoritePointChance = 0.6f;

        public float PenTurkeyMoveSpeed = 1.25f;

        [Header("Pen turkey away movement")]
        public float PenTurkeyAwayMoveSpeed = 4.5f;

        public float PenTurkeyAwayWaitDuration = 2f;

        [Header("Pen turkey timings")]
        public float PenTurkeyPeckDurationMin = 0.8f;

        public float PenTurkeyPeckDurationMax = 1.6f;

        // PORTED_RVA: 0x486a9a4
        public Transform GetPenTurkeySpawnPointOrDefault()
        {
            if (PenTurkeySpawnPoint != null)
            {
                return PenTurkeySpawnPoint;
            }

            return PenTurkeyRoot != null ? PenTurkeyRoot : transform;
        }

        // PORTED_RVA: 0x486bd5c
        public EasterTurkeyStructureContainer()
        {
        }
    }
}
