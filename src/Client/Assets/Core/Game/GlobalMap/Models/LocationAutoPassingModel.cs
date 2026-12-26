// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.LocationAutoPassingModel
using Extensions;

namespace Assets.Core.Game.GlobalMap.Models
{
    public class LocationAutoPassingModel : global::Assets.Core.Models.Model.IModel, global::Assets.Core.Models.SerializableModels.ISerializableObject
    {
        // PORTED_RVA: 0x48477a0
        // PORTED_RVA: 0x48477a8
        public string LastLocation { get; private set; }

        // PORTED_RVA: 0x48477b0
        // PORTED_RVA: 0x48477b8
        public double Experience { get; private set; }

        // PORTED_RVA: 0x48477c0
        // PORTED_RVA: 0x48477c8
        public double QuestExperience { get; private set; }

        // PORTED_RVA: 0x48477d0
        // PORTED_RVA: 0x48477d8
        public global::System.Collections.Generic.IDictionary<string, double> DifLocationsCurrency { get; private set; }

        public bool IsSerializable
        {
            // PORTED_RVA: 0x48477e0
            get => true;
        }

        // PORTED_RVA: 0x48477e8
        public LocationAutoPassingModel(global::System.Collections.Generic.IDictionary<string, object> initNode)
        {
            LastLocation = initNode.GetString("last_location", "");
            Experience = initNode.GetDouble("experience", 0.0);
            QuestExperience = initNode.GetDouble("quest_experience", 0.0);
            DifLocationsCurrency = initNode.GetDictionaryStringDouble("dif_locations_currency");
        }

        // PORTED_RVA: 0x4847910
        public void SetAutoPass(string location, double experience, double questExperience, global::System.Collections.Generic.Dictionary<string, double> difLocationsCurrency)
        {
            LastLocation = location;
            Experience = experience;
            QuestExperience = questExperience;
            DifLocationsCurrency = difLocationsCurrency;
            global::Assets.Core.Manager.CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x4847a20
        public void Clear()
        {
            LastLocation = string.Empty;
            Experience = 0.0;
            QuestExperience = 0.0;
            DifLocationsCurrency.Clear();
            global::Assets.Core.Manager.CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x4847b8c
        public void Serialize(global::Assets.Core.Any.ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            if (!string.IsNullOrEmpty(LastLocation))
            {
                writer.WriteKeyValue("last_location", LastLocation);
                writer.NextValue();
                writer.WriteKeyValue("experience", Experience);
                writer.NextValue();
                writer.WriteKeyValue("quest_experience", QuestExperience);
                writer.NextValue();
                writer.WriteKeyValue("dif_locations_currency", DifLocationsCurrency);
            }
            writer.WriteDictionaryEnd();
        }
    }
}
