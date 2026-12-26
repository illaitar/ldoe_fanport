// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.States.EmptyGoToState
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Common.ReactCore;

namespace Assets.Core.Game.Dialogs.GoToLocation.States
{
    public class EmptyGoToState : IGoToLocationViewState, IController
    {
        // PORTED_RVA: 0x500ee48
        // PORTED_RVA: 0x500ee88
        public event Action Closed = delegate { };

        // PORTED_RVA: 0x500edc8
        public EmptyGoToState()
        {
        }

        // PORTED_RVA: 0x500ef20
        public void Activate()
        {
        }

        // PORTED_RVA: 0x500ef24
        public void Deactivate()
        {
        }

        // PORTED_RVA: 0x500ef28
        public void UpdateView()
        {
        }
    }
}
