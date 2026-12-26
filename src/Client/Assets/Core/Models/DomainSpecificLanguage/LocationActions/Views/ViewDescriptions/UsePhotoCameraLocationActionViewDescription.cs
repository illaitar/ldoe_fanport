// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.UsePhotoCameraLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class UsePhotoCameraLocationActionViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x466ef58
        public float VignetteDuration { get; }

        // PORTED_RVA: 0x466ef60
        public Vector3 PhotoPosition { get; }

        // PORTED_RVA: 0x466ef6c
        public Vector3 PhotoRotation { get; }

        // PORTED_RVA: 0x466ef78
        public Vector3 CameraPosition { get; }

        // PORTED_RVA: 0x466ef84
        public Vector3 CameraRotation { get; }

        // PORTED_RVA: 0x466ef90
        public float CameraFow { get; }

        // PORTED_RVA: 0x466ef98
        public string PhotoTrigger { get; }

        // PORTED_RVA: 0x466efa0
        public float ShadowDistance { get; }

        // PORTED_RVA: 0x466efa8
        public string FireplaceSound { get; }

        // PORTED_RVA: 0x466efb0
        public string UiPhotoPrefabBundle { get; }

        // PORTED_RVA: 0x466efb8
        public UsePhotoCameraLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            VignetteDuration = descrNode.GetFloat("vignette_duration");
            PhotoPosition = descrNode.GetVector3("photo_position");
            PhotoRotation = new Vector3(0f, descrNode.GetFloat("photo_rotation"), 0f);
            CameraPosition = descrNode.GetVector3("camera_position");
            CameraRotation = descrNode.GetVector3("camera_rotation");
            CameraFow = descrNode.GetFloat("camera_fow");
            PhotoTrigger = descrNode.GetString("photo_trigger", string.Empty);
            ShadowDistance = descrNode.GetFloat("shadow_distance");
            FireplaceSound = descrNode.GetString("fireplace_sound", string.Empty);
            UiPhotoPrefabBundle = descrNode.GetString("ui_photo_prefab_bundle", string.Empty);
        }

        // PORTED_RVA: 0x466f238
        private void DebugAddressables()
        {
        }
    }
}
