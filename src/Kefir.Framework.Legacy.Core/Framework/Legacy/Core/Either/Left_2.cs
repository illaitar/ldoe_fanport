// PORTED_CLASS: Framework.Legacy.Core.Either.Left`2
using System;

namespace Framework.Legacy.Core.Either
{
    public class Left<TLeft, TRight> : Either<TLeft, TRight>
    {
        // PORTED_RVA: 0x6f26430
        public override TLeft AsLeft { get; }

        public override TRight AsRight
        {
            // PORTED_RVA: 0x6f2643c
            get => throw new InvalidCastException();
        }

        public override bool IsLeft
        {
            // PORTED_RVA: 0x6f26470
            get => true;
        }

        public override bool IsRight
        {
            // PORTED_RVA: 0x6f26478
            get => false;
        }

        // PORTED_RVA: 0x6f263f0
        public Left(TLeft left)
        {
            AsLeft = left;
        }
    }
}
