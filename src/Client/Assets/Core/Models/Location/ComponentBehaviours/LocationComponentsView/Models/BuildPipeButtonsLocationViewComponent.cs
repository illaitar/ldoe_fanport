// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models.BuildPipeButtonsLocationViewComponent
using System;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Descriptions;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models
{
    public class BuildPipeButtonsLocationViewComponent : LocationComponentViewBase<SimpleLocationComponentViewDescription>
    {
        private bool _buildPipeButtonEnabled;
        private bool _repairPipeButtonEnabled;
        private bool _deletePipeButtonEnabled;
        private bool _closeButtonEnabled;

        // PORTED_RVA: 0x5d2c764
        // PORTED_RVA: 0x5d2c800
        public event Action OnBuildPipeButtonClicked;

        // PORTED_RVA: 0x5d2c89c
        // PORTED_RVA: 0x5d2c938
        public event Action OnDeletePipeButtonClicked;

        // PORTED_RVA: 0x5d2c9d4
        // PORTED_RVA: 0x5d2ca70
        public event Action OnRepairPipeButtonClicked;

        // PORTED_RVA: 0x5d2cb0c
        // PORTED_RVA: 0x5d2cba8
        public event Action OnCloseButtonClicked;

        // PORTED_RVA: 0x5d25294
        // PORTED_RVA: 0x5d260a4
        public event Action OnDeletionIncomplete;

        // PORTED_RVA: 0x5d25084
        // PORTED_RVA: 0x5d25e94
        public event Action<bool> OnBuildPipeButtonChanged;

        // PORTED_RVA: 0x5d251e4
        // PORTED_RVA: 0x5d25ff4
        public event Action<bool> OnDeletePipeButtonChanged;

        // PORTED_RVA: 0x5d25134
        // PORTED_RVA: 0x5d25f44
        public event Action<bool> OnRepairPipeButtonChanged;

        // PORTED_RVA: 0x5d24fd4
        // PORTED_RVA: 0x5d25de4
        public event Action<bool> OnCloseButtonChanged;

        public bool BuildPipeButtonEnabled
        {
            // PORTED_RVA: 0x5d2cc44
            get => _buildPipeButtonEnabled;
            // PORTED_RVA: 0x5d2cc4c
            set
            {
                if (_buildPipeButtonEnabled != value)
                {
                    _buildPipeButtonEnabled = value;
                    OnBuildPipeButtonChanged?.Invoke(value);
                }
            }
        }

        public bool RepairPipeButtonEnabled
        {
            // PORTED_RVA: 0x5d2cc80
            get => _repairPipeButtonEnabled;
            // PORTED_RVA: 0x5d2cc88
            set
            {
                if (_repairPipeButtonEnabled != value)
                {
                    _repairPipeButtonEnabled = value;
                    OnRepairPipeButtonChanged?.Invoke(value);
                }
            }
        }

        public bool DeletePipeButtonEnabled
        {
            // PORTED_RVA: 0x5d2ccbc
            get => _deletePipeButtonEnabled;
            // PORTED_RVA: 0x5d2ccc4
            set
            {
                if (_deletePipeButtonEnabled != value)
                {
                    _deletePipeButtonEnabled = value;
                    OnDeletePipeButtonChanged?.Invoke(value);
                }
            }
        }

        public bool CloseButtonEnabled
        {
            // PORTED_RVA: 0x5d2ccf8
            get => _closeButtonEnabled;
            // PORTED_RVA: 0x5d2cd00
            set
            {
                if (_closeButtonEnabled != value)
                {
                    _closeButtonEnabled = value;
                    OnCloseButtonChanged?.Invoke(value);
                }
            }
        }

        // PORTED_RVA: 0x5d2cd34
        public BuildPipeButtonsLocationViewComponent(SimpleLocationComponentViewDescription description, LocationModelView location)
            : base(description, location)
        {
        }

        // PORTED_RVA: 0x5d2cd94
        public void BuildPipeButtonClicked()
        {
            OnBuildPipeButtonClicked?.Invoke();
        }

        // PORTED_RVA: 0x5d2cdb0
        public void RepairPipeButtonClicked()
        {
            OnRepairPipeButtonClicked?.Invoke();
        }

        // PORTED_RVA: 0x5d2cdcc
        public void DeletePipeButtonClicked()
        {
            OnDeletePipeButtonClicked?.Invoke();
        }

        // PORTED_RVA: 0x5d2cde8
        public void CloseButtonClicked()
        {
            OnCloseButtonClicked?.Invoke();
        }

        // PORTED_RVA: 0x5d2ce04
        public void DeletionIncomplete()
        {
            OnDeletionIncomplete?.Invoke();
        }
    }
}
