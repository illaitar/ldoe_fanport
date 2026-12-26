namespace Client.Game.Battle.Location.Roads.Grid
{
    public struct Trace
    {
        public int Id;
        public byte Mask;
        private ushort _count;

        public ushort Count
        {
            get => _count;
            set
            {
                if (value != ushort.MaxValue)
                {
                    _count = value;
                }
            }
        }
    }
}
