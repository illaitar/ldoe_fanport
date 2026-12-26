// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models.PipeDraftLocationViewComponent
using System;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Descriptions;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models
{
    public class PipeDraftLocationViewComponent : LocationComponentViewBase<SimpleLocationComponentViewDescription>
    {
        private bool _enable;
        private Vector3 _position;
        private PipeType _pipeType;
        private ECheckBuilding _availableState;

        // PORTED_RVA: 0x5d28a4c
        // PORTED_RVA: 0x5d28d34
        public event Action EnableChanged;

        // PORTED_RVA: 0x5d28ae8
        // PORTED_RVA: 0x5d28dd0
        public event Action PositionChanged;

        // PORTED_RVA: 0x5d28b84
        // PORTED_RVA: 0x5d28e6c
        public event Action TypeChanged;

        // PORTED_RVA: 0x5d25330
        // PORTED_RVA: 0x5d26140
        public event Action AvailableStateChanged;

        // PORTED_RVA: 0x5d218d0
        public bool IsAvailable => _availableState == ECheckBuilding.OK;

        public bool Enable
        {
            // PORTED_RVA: 0x5d2d2a0
            get => _enable;
            // PORTED_RVA: 0x5d2d2a8
            set
            {
                if (_enable != value)
                {
                    _enable = value;
                    EnableChanged?.Invoke();
                    CallChanged();
                }
            }
        }

        public Vector3 Position
        {
            // PORTED_RVA: 0x5d2d328
            get => _position;
            // PORTED_RVA: 0x5d2d334
            set
            {
                _position = value;
                PositionChanged?.Invoke();
                CallChanged();
            }
        }

        public PipeType PipeType
        {
            // PORTED_RVA: 0x5d2d3b8
            get => _pipeType;
            // PORTED_RVA: 0x5d2d3c0
            set
            {
                _pipeType = value;
                TypeChanged?.Invoke();
                CallChanged();
            }
        }

        public ECheckBuilding AvailableState
        {
            // PORTED_RVA: 0x5d2d428
            get => _availableState;
            // PORTED_RVA: 0x5d2d430
            set
            {
                if (_availableState != value)
                {
                    _availableState = value;
                    AvailableStateChanged?.Invoke();
                    CallChanged();
                }
            }
        }

        // PORTED_RVA: 0x5d2d4b0
        // PORTED_RVA: 0x5d2d4b8
        public int DraftGrade { get; set; }

        // PORTED_RVA: 0x5d2d4c0
        public PipeDraftLocationViewComponent(SimpleLocationComponentViewDescription description, LocationModelView location)
            : base(description, location)
        {
        }
    }
}
