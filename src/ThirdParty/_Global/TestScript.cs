// PORTED_CLASS: TestScript
using UnityEngine;
using UnityEngine.UI.Extensions;

public class TestScript : MonoBehaviour
{
    public string testString = "Hello";
    public GameObject someGameObject;
    public string someGameObject_id;
    public TestClass testClass = new TestClass();
    public TestClass[] testClassArray = new TestClass[2];
    public Transform TransformThatWontBeSaved;

    // PORTED_RVA: 0x954f67c
    public void OnSerialize()
    {
        if (someGameObject != null && (bool)someGameObject.GetComponent<ObjectIdentifier>())
        {
            someGameObject_id = someGameObject.GetComponent<ObjectIdentifier>().id;
        }
        else
        {
            someGameObject_id = null;
        }
        if (testClassArray == null)
        {
            return;
        }
        for (int i = 0; i < testClassArray.Length; i++)
        {
            if (testClassArray[i].go != null && (bool)testClassArray[i].go.GetComponent<ObjectIdentifier>())
            {
                testClassArray[i].go_id = testClassArray[i].go.GetComponent<ObjectIdentifier>().id;
            }
            else
            {
                testClassArray[i].go_id = null;
            }
        }
    }

    // PORTED_RVA: 0x954f854
    public void OnDeserialize()
    {
        ObjectIdentifier[] array = UnityEngine.Object.FindObjectsOfType(typeof(ObjectIdentifier)) as ObjectIdentifier[];
        if (!string.IsNullOrEmpty(someGameObject_id))
        {
            for (int i = 0; i < array.Length; i++)
            {
                if (!string.IsNullOrEmpty(array[i].id) && array[i].id == someGameObject_id)
                {
                    someGameObject = array[i].gameObject;
                    break;
                }
            }
        }
        if (testClassArray == null)
        {
            return;
        }
        for (int j = 0; j < testClassArray.Length; j++)
        {
            if (string.IsNullOrEmpty(testClassArray[j].go_id))
            {
                continue;
            }
            for (int k = 0; k < array.Length; k++)
            {
                if (!string.IsNullOrEmpty(array[k].id) && array[k].id == testClassArray[j].go_id)
                {
                    testClassArray[j].go = array[k].gameObject;
                    break;
                }
            }
        }
    }

    // PORTED_RVA: 0x954fa84
    public TestScript()
    {
    }
}
