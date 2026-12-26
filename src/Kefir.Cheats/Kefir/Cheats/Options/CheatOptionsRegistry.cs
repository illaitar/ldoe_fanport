// PORTED_CLASS: Kefir.Cheats.Options.CheatOptionsRegistry
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Kefir.Cheats.Values;
using UnityEngine;

namespace Kefir.Cheats.Options
{
    public sealed class CheatOptionsRegistry
    {
        // PORTED_RVA: 0x88a9c78
        public static readonly CheatOptionsRegistry Default = new CheatOptionsRegistry();

        private readonly List<ICheatOptionsProvider> _providers = new List<ICheatOptionsProvider>();
        private readonly List<CheatOption> _options = new List<CheatOption>();
        private readonly Dictionary<string, CheatOption> _optionsById = new Dictionary<string, CheatOption>(StringComparer.Ordinal);
        private readonly List<KeyValuePair<ICheatOptionsProvider, Exception>> _collectFailures = new List<KeyValuePair<ICheatOptionsProvider, Exception>>();
        private bool _isDirty;

        [CompilerGenerated]
        private Action Changed;

        // PORTED_RVA: 0x88a970c
        // PORTED_RVA: 0x88a97a8
        public event Action PersistenceChanged;

        private readonly CheatValueKindRegistry ValueKinds = new CheatValueKindRegistry();

        // PORTED_RVA: 0x88a9844
        // PORTED_RVA: 0x88a984c
        public int Version { get; private set; }

        // PORTED_RVA: 0x88a9854
        // PORTED_RVA: 0x88a985c
        public string NotPersistedReason { get; private set; }

        // PORTED_RVA: 0x88a9864
        public bool PersistChanges => NotPersistedReason == null;

        // PORTED_RVA: 0x88a9a64
        public CheatOptionsRegistry()
        {
        }

        // PORTED_RVA: 0x88a9874
        public void ResumePersistence()
        {
            if (NotPersistedReason != null)
            {
                NotPersistedReason = null;
                PersistenceChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x88a98b4
        public void Clear()
        {
            if (_providers.Count == 0)
            {
                return;
            }

            _providers.Clear();
            _options.Clear();
            _optionsById.Clear();
            MarkChanged();
        }

        // PORTED_RVA: 0x88a99c0
        private void MarkChanged()
        {
            _isDirty = true;
            Version++;
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x88a99f0
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetDefault()
        {
            Default.Clear();
            Default.ResumePersistence();
        }
    }
}
