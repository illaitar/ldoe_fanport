// PORTED_CLASS: Assets.Core.Models.PaintPatterns.TransportPatterns
using System;
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.PaintPatterns.View;

namespace Assets.Core.Models.PaintPatterns
{
    public class TransportPatterns
    {
        private EntityContext _context;
        private readonly Dictionary<string, TransportPattern> _patterns;

        // PORTED_RVA: 0x5e3455c
        // PORTED_RVA: 0x5e3460c
        public event Action<TransportPattern> NewSkinOpened;

        // PORTED_RVA: 0x5e346bc
        public TransportPatterns(EntityContext context)
        {
            _context = context;
            _patterns = new Dictionary<string, TransportPattern>();
            foreach (string transportId in _context.References.Transport.Keys)
            {
                foreach (string patternId in _context.References.Transport[transportId].PaintPatterns.Keys)
                {
                    PaintPatternDescription descr = _context.References.Transport[transportId].PaintPatterns[patternId];
                    PaintPatternView view = _context.References.TransportViews[transportId].PaintPatternViews[patternId];
                    TransportPattern pattern = new TransportPattern(_context.Player, transportId, descr, view);
                    pattern.Changed += OnSkinChanged;
                    _patterns.Add(patternId, pattern);
                }
            }
        }

        // PORTED_RVA: 0x5e34c78
        public TransportPattern GetPattern(string patternId)
        {
            return _patterns[patternId];
        }

        // PORTED_RVA: 0x5e34cd0
        public bool TryGetPattern(string patternId, out TransportPattern pattern)
        {
            return _patterns.TryGetValue(patternId, out pattern);
        }

        // PORTED_RVA: 0x5e34d38
        private void OnSkinChanged(TransportPattern skin)
        {
            if (skin.IsAvailable)
            {
                NewSkinOpened?.Invoke(skin);
            }
        }
    }
}
