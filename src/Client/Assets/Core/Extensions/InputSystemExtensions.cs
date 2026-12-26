// PORTED_CLASS: Assets.Core.Extensions.InputSystemExtensions
namespace Assets.Core.Extensions
{
    public static class InputSystemExtensions
    {
        // PORTED_RVA: 0x5b5cdd4
        public static bool UsedWithDevice(this global::UnityEngine.InputSystem.InputBinding binding, string device)
        {
            if (string.IsNullOrEmpty(device))
            {
                return false;
            }
            if (device.Contains("/"))
            {
                string[] parts = device.Split('/');
                for (int i = 0; i < parts.Length; i++)
                {
                    if (binding.path != null && binding.path.IndexOf(parts[i], global::System.StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        return true;
                    }
                }
                return false;
            }
            return binding.path != null && binding.path.IndexOf(device, global::System.StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // PORTED_RVA: 0x5b5cf68
        public static global::System.Collections.Generic.List<global::UnityEngine.InputSystem.InputBinding> FindCompositeParts(this global::UnityEngine.InputSystem.Utilities.ReadOnlyArray<global::UnityEngine.InputSystem.InputBinding> actionBindings, int indexOfComposite)
        {
            global::System.Collections.Generic.List<global::UnityEngine.InputSystem.InputBinding> result = new global::System.Collections.Generic.List<global::UnityEngine.InputSystem.InputBinding>();
            for (int i = indexOfComposite + 1; i < actionBindings.Count; i++)
            {
                global::UnityEngine.InputSystem.InputBinding binding = actionBindings[i];
                if (binding.isComposite || !binding.isPartOfComposite)
                {
                    break;
                }
                result.Add(binding);
            }
            return result;
        }

        // PORTED_RVA: 0x5b5d138
        public static int FindCompositePartsCount(this global::UnityEngine.InputSystem.Utilities.ReadOnlyArray<global::UnityEngine.InputSystem.InputBinding> actionBindings, int indexOfComposite)
        {
            int count = 0;
            for (int i = indexOfComposite + 1; i < actionBindings.Count; i++)
            {
                global::UnityEngine.InputSystem.InputBinding binding = actionBindings[i];
                if (binding.isComposite || !binding.isPartOfComposite)
                {
                    break;
                }
                count++;
            }
            return count;
        }
    }
}
