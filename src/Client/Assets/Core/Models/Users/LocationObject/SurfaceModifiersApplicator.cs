// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.SurfaceModifiersApplicator
using System;
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Resources.DynamicResource;
using Assets.Core.Models.Transport;
using Client.Game.Battle.Location.Roads;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Pool;

namespace Assets.Core.Models.Users.LocationObject
{
    public sealed class SurfaceModifiersApplicator
    {
        private readonly IEntityContext _context;
        private readonly LocationObjectModel _parent;
        private readonly IResourceCollection _parentResources;
        private bool _surfaceModifiersApplied;

        // PORTED_RVA: 0x6080984
        public event Action<SurfaceDescription> SurfaceChanged;

        // PORTED_RVA: 0x6080ae4
        [CanBeNull]
        public SurfaceDescription SurfaceDescription { get; private set; }

        // PORTED_RVA: 0x6080af4
        public SurfaceModifiersApplicator(IEntityContext context, LocationObjectModel parent, IResourceCollection parentResources)
        {
            _context = context;
            _parent = parent;
            _parentResources = parentResources;
        }

        // PORTED_RVA: 0x6080b54
        public void UpdateSurface(IRoadsController roadsController)
        {
            string surfaceId = roadsController.GetTraceIdInPosition(_parent.Position);
            InnerUpdateSurface(surfaceId);
        }

        // PORTED_RVA: 0x6080de8
        public void UpdateSurfaceByPositions(IRoadsController roadsController, IEnumerable<Vector3> positions)
        {
            using (CollectionPool<Dictionary<string, int>, KeyValuePair<string, int>>.Get(out Dictionary<string, int> counts))
            {
                foreach (Vector3 position in positions)
                {
                    string traceId = roadsController.GetTraceIdInPosition(position);
                    counts.TryAdd(traceId, 0);
                    counts[traceId] = counts[traceId] + 1;
                }

                string bestSurfaceId = string.Empty;
                int maxCount = 0;
                foreach (KeyValuePair<string, int> pair in counts)
                {
                    if (pair.Value > maxCount)
                    {
                        maxCount = pair.Value;
                        bestSurfaceId = pair.Key;
                    }
                }

                InnerUpdateSurface(bestSurfaceId);
            }
        }

        // PORTED_RVA: 0x6080c44
        private void InnerUpdateSurface(string newSurfaceId)
        {
            if (!string.IsNullOrEmpty(newSurfaceId) && SurfaceDescription?.Id != newSurfaceId)
            {
                if (_context.References.SurfaceDescriptions.TryGetValue(newSurfaceId, out SurfaceDescription surfaceDescription))
                {
                    SetSurface(surfaceDescription);
                    return;
                }
            }

            if (string.IsNullOrEmpty(newSurfaceId) && SurfaceDescription != null)
            {
                ResetSurface();
            }
        }

        // PORTED_RVA: 0x6081660
        public void UpdateSurfaceModifiers()
        {
            if (SurfaceDescription == null)
            {
                return;
            }

            bool shouldApply = SurfaceDescription.GetSurfaceApplyRequirementById(_parent.Id).Check(_parent, _context.Arguments);
            if (_surfaceModifiersApplied == shouldApply)
            {
                return;
            }

            _surfaceModifiersApplied = shouldApply;
            if (shouldApply)
            {
                AddSurfaceModifiers(SurfaceDescription);
            }
            else
            {
                RemoveSurfaceModifiers(SurfaceDescription);
            }
        }

        // PORTED_RVA: 0x6081414
        private void SetSurface(SurfaceDescription newSurfaceDescription)
        {
            if (newSurfaceDescription.Id == SurfaceDescription?.Id)
            {
                return;
            }

            if (_surfaceModifiersApplied && SurfaceDescription != null)
            {
                RemoveSurfaceModifiers(SurfaceDescription);
            }

            _surfaceModifiersApplied = newSurfaceDescription.GetSurfaceApplyRequirementById(_parent.Id).Check(_parent, _context.Arguments);
            if (_surfaceModifiersApplied)
            {
                AddSurfaceModifiers(newSurfaceDescription);
            }

            SurfaceDescription = newSurfaceDescription;
            CallSurfaceChanged(newSurfaceDescription);
        }

        // PORTED_RVA: 0x6081604
        private void ResetSurface()
        {
            if (_surfaceModifiersApplied && SurfaceDescription != null)
            {
                RemoveSurfaceModifiers(SurfaceDescription);
                _surfaceModifiersApplied = false;
            }

            SurfaceDescription = null;
            CallSurfaceChanged(null);
        }

        // PORTED_RVA: 0x60817f0
        private void AddSurfaceModifiers(SurfaceDescription surfaceDescription)
        {
            foreach (KeyValuePair<string, DynamicResourceModifier> pair in surfaceDescription.GetSurfaceCustomModifiersById(_parent.Id))
            {
                if (_parentResources.TryGetValue(pair.Key, out IResource resource) && resource is DynamicResource dynamicResource)
                {
                    dynamicResource.AddModifier(pair.Value);
                }
            }
        }

        // PORTED_RVA: 0x6081a6c
        private void RemoveSurfaceModifiers(SurfaceDescription surfaceDescription)
        {
            foreach (KeyValuePair<string, DynamicResourceModifier> pair in surfaceDescription.GetSurfaceCustomModifiersById(_parent.Id))
            {
                if (_parentResources.TryGetValue(pair.Key, out IResource resource) && resource is DynamicResource dynamicResource)
                {
                    dynamicResource.RemoveModifier(pair.Value);
                }
            }
        }

        // PORTED_RVA: 0x6081ce8
        private void CallSurfaceChanged(SurfaceDescription surface)
        {
            SurfaceChanged?.Invoke(surface);
        }
    }
}
