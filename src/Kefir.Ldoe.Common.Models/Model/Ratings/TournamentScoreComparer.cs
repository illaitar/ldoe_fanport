// PORTED_CLASS: Model.Ratings.TournamentScoreComparer
using System;
using System.Collections.Generic;

namespace Model.Ratings
{
    public class TournamentScoreComparer : IComparer<TournamentScore>
    {
        // PORTED_RVA: 0x8a86c60
        public int Compare(TournamentScore x, TournamentScore y)
        {
            if (x == y)
            {
                return 0;
            }
            int num = y.Score.CompareTo(x.Score);
            if (num == 0)
            {
                return string.Compare(x.MemberId, y.MemberId, StringComparison.Ordinal);
            }
            return num;
        }

        // PORTED_RVA: 0x8a86cec
        public TournamentScoreComparer()
        {
        }
    }
}
