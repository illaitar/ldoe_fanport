// PORTED_CLASS: Assets.Core.Game.PlatformDependencySystems.Sharing.SocialSharing
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.IO;
using UnityEngine;

namespace Assets.Core.Game.PlatformDependencySystems.Sharing
{
    public abstract class SocialSharing : ISocialSharing
    {
        // PORTED_RVA: 0x482a078
        public virtual void Share(string subject, string message, byte[] bytes)
        {
            string filePath = Path.Combine(Application.temporaryCachePath, "shared_img.png");
            File.WriteAllBytes(filePath, bytes);
            new NativeShare().AddFile(filePath).SetSubject(subject).SetText(message).Share();
            Print(subject, message, bytes.Length);
        }

        // PORTED_RVA: 0x482a1bc
        protected void Print(string subject, string message, int length)
        {
        }

        // PORTED_RVA: 0x482a068
        protected SocialSharing()
        {
        }
    }
}
