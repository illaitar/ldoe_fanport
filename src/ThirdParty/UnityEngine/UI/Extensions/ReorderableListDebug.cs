// PORTED_CLASS: UnityEngine.UI.Extensions.ReorderableListDebug
#pragma warning disable 0618
namespace UnityEngine.UI.Extensions
{
    public class ReorderableListDebug : MonoBehaviour
    {
        public Text DebugLabel;

        // PORTED_RVA: 0x9571bb0
        private void Awake()
        {
            ReorderableList[] array = Object.FindObjectsOfType<ReorderableList>();
            for (int i = 0; i < array.Length; i++)
            {
                array[i].OnElementDropped.AddListener(ElementDropped);
            }
        }

        // PORTED_RVA: 0x9571ce8
        private void ElementDropped(ReorderableList.ReorderableListEventStruct droppedStruct)
        {
            DebugLabel.text = "";
            Text debugLabel = DebugLabel;
            debugLabel.text = debugLabel.text + "Dropped Object: " + droppedStruct.DroppedObject.name + "\n";
            Text debugLabel2 = DebugLabel;
            debugLabel2.text = debugLabel2.text + "Is Clone ?: " + droppedStruct.IsAClone + "\n";
            if (droppedStruct.IsAClone)
            {
                Text debugLabel3 = DebugLabel;
                debugLabel3.text = debugLabel3.text + "Source Object: " + droppedStruct.SourceObject.name + "\n";
            }
            DebugLabel.text += string.Format("From {0} at Index {1} \n", droppedStruct.FromList.name, droppedStruct.FromIndex);
            DebugLabel.text += string.Format("To {0} at Index {1} \n", droppedStruct.ToList.name, droppedStruct.ToIndex);
        }

        // PORTED_RVA: 0x957203c
        public ReorderableListDebug()
        {
        }
    }
}
