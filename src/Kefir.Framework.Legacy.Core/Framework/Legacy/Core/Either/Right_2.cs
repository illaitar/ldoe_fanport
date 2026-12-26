// PORTED_CLASS: Framework.Legacy.Core.Either.Right`2
using System;

namespace Framework.Legacy.Core.Either
{
    public class Right<TLeft, TRight> : Either<TLeft, TRight>
    {
        public override TLeft AsLeft
        {
            // PORTED_RVA: 0x7a70a0c
            get => throw new InvalidCastException();
        }

        // PORTED_RVA: 0x7a70a40
        public override TRight AsRight { get; }

        public override bool IsLeft
        {
            // PORTED_RVA: 0x7a70a4c
            get => false;
        }

        public override bool IsRight
        {
            // PORTED_RVA: 0x7a70a54
            get => true;
        }

        // PORTED_RVA: 0x7a709cc
        public Right(TRight right)
        {
            AsRight = right;
        }
    }
}
