// PORTED_CLASS: Assets.Core.Models.Builder.Building.ServerIntegration.ServerBuildCommandContext
namespace Assets.Core.Models.Builder.Building.ServerIntegration
{
    public struct ServerBuildCommandContext : IServerBuildCommandContext
    {
        // PORTED_RVA: 0x5efb734
        public string BuildingGuid { get; }

        // PORTED_RVA: 0x5efb73c
        public string BuildingId { get; }

        // PORTED_RVA: 0x5efb744
        public int X { get; }

        // PORTED_RVA: 0x5efb74c
        public int Y { get; }

        // PORTED_RVA: 0x5efb754
        public int DestinationX { get; }

        // PORTED_RVA: 0x5efb75c
        public int DestinationY { get; }

        // PORTED_RVA: 0x5efb764
        public int Grade { get; }

        // PORTED_RVA: 0x5efb76c
        public int Rotation { get; }

        // PORTED_RVA: 0x5efb774
        public static IServerBuildCommandContext GetBuildBuildingContext(string buildingId, int x, int y, int rotation, int grade = 0)
        {
            return new ServerBuildCommandContext(string.Empty, buildingId, x, y, rotation, grade);
        }

        // PORTED_RVA: 0x5efb8ac
        public static IServerBuildCommandContext GetRemoveBuildingContext(string buildingId, string guid, int x, int y)
        {
            return new ServerBuildCommandContext(guid, buildingId, x, y);
        }

        // PORTED_RVA: 0x5efb9c0
        public static IServerBuildCommandContext GetUpgradeBuildingContext(string buildingId, string guid, int x, int y)
        {
            return new ServerBuildCommandContext(guid, buildingId, x, y);
        }

        // PORTED_RVA: 0x5efba80
        public static IServerBuildCommandContext GetMoveBuildingContext(int x, int y, string guid, string buildingId, int destinationX, int destinationY, int newRotation)
        {
            return new ServerBuildCommandContext(guid, buildingId, x, y, destinationX, destinationY, newRotation);
        }

        // PORTED_RVA: 0x5efb848
        private ServerBuildCommandContext(string guid, string buildingId, int x, int y, int rotation, int grade)
        {
            BuildingGuid = guid;
            BuildingId = buildingId;
            X = x;
            Y = y;
            DestinationX = -1;
            DestinationY = -1;
            Grade = grade;
            Rotation = rotation;
        }

        // PORTED_RVA: 0x5efb96c
        private ServerBuildCommandContext(string guid, string buildingId, int x, int y)
        {
            BuildingGuid = guid;
            BuildingId = buildingId;
            X = x;
            Y = y;
            DestinationX = -1;
            DestinationY = -1;
            Grade = 0;
            Rotation = -1;
        }

        // PORTED_RVA: 0x5efbb4c
        private ServerBuildCommandContext(string guid, string buildingId, int x, int y, int destinationX, int destinationY, int newRotation)
        {
            BuildingGuid = guid;
            BuildingId = buildingId;
            X = x;
            Y = y;
            DestinationX = destinationX;
            DestinationY = destinationY;
            Grade = 0;
            Rotation = newRotation;
        }
    }
}
