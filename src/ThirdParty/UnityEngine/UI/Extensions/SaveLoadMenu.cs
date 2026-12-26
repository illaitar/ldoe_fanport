// PORTED_CLASS: UnityEngine.UI.Extensions.SaveLoadMenu
#pragma warning disable 0618
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace UnityEngine.UI.Extensions
{
    public class SaveLoadMenu : MonoBehaviour
    {
        public bool showMenu;
        public bool usePersistentDataPath = true;
        public string savePath;
        public Dictionary<string, GameObject> prefabDictionary;

        // PORTED_RVA: 0x957c248
        private void Start()
        {
            if (usePersistentDataPath)
            {
                savePath = Application.persistentDataPath + "/Saved Games/";
            }
            prefabDictionary = new Dictionary<string, GameObject>();
            GameObject[] array = Resources.LoadAll<GameObject>("");
            foreach (GameObject gameObject in array)
            {
                if ((bool)gameObject.GetComponent<ObjectIdentifier>())
                {
                    prefabDictionary.Add(gameObject.name, gameObject);
                    Debug.Log("Added GameObject to prefabDictionary: " + gameObject.name);
                }
            }
        }

        // PORTED_RVA: 0x957c4c0
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                showMenu = !showMenu;
            }
            if (Input.GetKeyDown(KeyCode.F5))
            {
                SaveGame();
            }
            if (Input.GetKeyDown(KeyCode.F9))
            {
                LoadGame();
            }
        }

        // PORTED_RVA: 0x957c5b0
        private void OnGUI()
        {
            if (showMenu)
            {
                GUILayout.BeginHorizontal();
                GUILayout.FlexibleSpace();
                GUILayout.BeginVertical();
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Exit to Windows"))
                {
                    Application.Quit();
                    return;
                }
                if (GUILayout.Button("Save Game"))
                {
                    SaveGame();
                    return;
                }
                if (GUILayout.Button("Load Game"))
                {
                    LoadGame();
                    return;
                }
                GUILayout.FlexibleSpace();
                GUILayout.EndVertical();
                GUILayout.FlexibleSpace();
                GUILayout.EndHorizontal();
            }
        }

        // PORTED_RVA: 0x957c8b8
        // PORTED_RVA: 0x957c920
        // PORTED_RVA: 0x957ea34
        // PORTED_RVA: 0x957ea38
        // PORTED_RVA: 0x957eadc
        // PORTED_RVA: 0x957eae4
        // PORTED_RVA: 0x957eb1c
        private IEnumerator wait(float time)
        {
            yield return new WaitForSeconds(time);
        }

        // PORTED_RVA: 0x957c520
        public void SaveGame()
        {
            SaveGame("QuickSave");
        }

        // PORTED_RVA: 0x957c948
        public void SaveGame(string saveGameName)
        {
            if (string.IsNullOrEmpty(saveGameName))
            {
                Debug.Log("SaveGameName is null or empty!");
                return;
            }
            SaveLoad.saveGamePath = savePath;
            SaveGame saveGame = new SaveGame();
            saveGame.savegameName = saveGameName;
            List<GameObject> list = new List<GameObject>();
            ObjectIdentifier[] array = Object.FindObjectsOfType(typeof(ObjectIdentifier)) as ObjectIdentifier[];
            foreach (ObjectIdentifier objectIdentifier in array)
            {
                if (objectIdentifier.dontSave)
                {
                    Debug.Log("GameObject " + objectIdentifier.gameObject.name + " is set to dontSave = true, continuing loop.");
                    continue;
                }
                if (string.IsNullOrEmpty(objectIdentifier.id))
                {
                    objectIdentifier.SetID();
                }
                list.Add(objectIdentifier.gameObject);
            }
            foreach (GameObject item in list)
            {
                item.SendMessage("OnSerialize", SendMessageOptions.DontRequireReceiver);
            }
            foreach (GameObject item2 in list)
            {
                saveGame.sceneObjects.Add(PackGameObject(item2));
            }
            SaveLoad.Save(saveGame);
        }

        // PORTED_RVA: 0x957c568
        public void LoadGame()
        {
            LoadGame("QuickSave");
        }

        // PORTED_RVA: 0x957d52c
        public void LoadGame(string saveGameName)
        {
            ClearScene();
            SaveGame saveGame = SaveLoad.Load(saveGameName);
            if (saveGame == null)
            {
                Debug.Log("saveGameName " + saveGameName + "couldn't be found!");
                return;
            }
            List<GameObject> list = new List<GameObject>();
            foreach (SceneObject sceneObject in saveGame.sceneObjects)
            {
                GameObject gameObject = UnpackGameObject(sceneObject);
                if (gameObject != null)
                {
                    list.Add(gameObject);
                }
            }
            foreach (GameObject item in list)
            {
                string idParent = item.GetComponent<ObjectIdentifier>().idParent;
                if (string.IsNullOrEmpty(idParent))
                {
                    continue;
                }
                foreach (GameObject item2 in list)
                {
                    if (item2.GetComponent<ObjectIdentifier>().id == idParent)
                    {
                        item.transform.parent = item2.transform;
                    }
                }
            }
            foreach (GameObject item3 in list)
            {
                item3.SendMessage("OnDeserialize", SendMessageOptions.DontRequireReceiver);
            }
        }

        // PORTED_RVA: 0x957dbb8
        public void ClearScene()
        {
            object[] array = Object.FindObjectsOfType(typeof(GameObject));
            for (int i = 0; i < array.Length; i++)
            {
                GameObject gameObject = (GameObject)array[i];
                if (gameObject.CompareTag("DontDestroy"))
                {
                    Debug.Log("Keeping GameObject in the scene: " + gameObject.name);
                }
                else
                {
                    Object.Destroy(gameObject);
                }
            }
        }

        // PORTED_RVA: 0x957cf2c
        public SceneObject PackGameObject(GameObject go)
        {
            ObjectIdentifier component = go.GetComponent<ObjectIdentifier>();
            SceneObject sceneObject = new SceneObject();
            sceneObject.name = go.name;
            sceneObject.prefabName = component.prefabName;
            sceneObject.id = component.id;
            if (go.transform.parent != null && (bool)go.transform.parent.GetComponent<ObjectIdentifier>())
            {
                sceneObject.idParent = go.transform.parent.GetComponent<ObjectIdentifier>().id;
            }
            else
            {
                sceneObject.idParent = null;
            }
            List<string> list = new List<string>();
            list.Add("UnityEngine.MonoBehaviour");
            List<object> list2 = new List<object>();
            Component[] components = go.GetComponents<Component>();
            foreach (object obj in components)
            {
                if (list.Contains(obj.GetType().BaseType.FullName))
                {
                    list2.Add(obj);
                }
            }
            foreach (object item in list2)
            {
                sceneObject.objectComponents.Add(PackComponent(item));
            }
            sceneObject.position = go.transform.position;
            sceneObject.localScale = go.transform.localScale;
            sceneObject.rotation = go.transform.rotation;
            sceneObject.active = go.activeSelf;
            return sceneObject;
        }

        // PORTED_RVA: 0x957e100
        public ObjectComponent PackComponent(object component)
        {
            ObjectComponent objectComponent = new ObjectComponent();
            objectComponent.fields = new Dictionary<string, object>();
            Type type = component.GetType();
            FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            objectComponent.componentName = type.ToString();
            foreach (FieldInfo fieldInfo in fields)
            {
                if (!(fieldInfo != null) || !fieldInfo.FieldType.IsSerializable || ((TypeSystem.IsEnumerableType(fieldInfo.FieldType) || TypeSystem.IsCollectionType(fieldInfo.FieldType)) && !TypeSystem.GetElementType(fieldInfo.FieldType).IsSerializable))
                {
                    continue;
                }
                object[] customAttributes = fieldInfo.GetCustomAttributes(typeof(DontSaveField), true);
                bool flag = false;
                foreach (Attribute attribute in customAttributes)
                {
                    if (attribute.GetType() == typeof(DontSaveField))
                    {
                        flag = true;
                        break;
                    }
                }
                if (!flag)
                {
                    objectComponent.fields.Add(fieldInfo.Name, fieldInfo.GetValue(component));
                }
            }
            return objectComponent;
        }

        // PORTED_RVA: 0x957dd90
        public GameObject UnpackGameObject(SceneObject sceneObject)
        {
            if (!prefabDictionary.ContainsKey(sceneObject.prefabName))
            {
                Debug.Log("Can't find key " + sceneObject.prefabName + " in SaveLoadMenu.prefabDictionary!");
                return null;
            }
            GameObject go = Object.Instantiate(prefabDictionary[sceneObject.prefabName], sceneObject.position, sceneObject.rotation);
            go.name = sceneObject.name;
            go.transform.localScale = sceneObject.localScale;
            go.SetActive(sceneObject.active);
            if (!go.GetComponent<ObjectIdentifier>())
            {
                go.AddComponent<ObjectIdentifier>();
            }
            ObjectIdentifier component = go.GetComponent<ObjectIdentifier>();
            component.id = sceneObject.id;
            component.idParent = sceneObject.idParent;
            UnpackComponents(ref go, sceneObject);
            ObjectIdentifier[] componentsInChildren = go.GetComponentsInChildren<ObjectIdentifier>();
            foreach (ObjectIdentifier objectIdentifier in componentsInChildren)
            {
                if (objectIdentifier.transform != go.transform && string.IsNullOrEmpty(objectIdentifier.id))
                {
                    Object.Destroy(objectIdentifier.gameObject);
                }
            }
            return go;
        }

        // PORTED_RVA: 0x957e61c
        public void UnpackComponents(ref GameObject go, SceneObject sceneObject)
        {
            foreach (ObjectComponent objectComponent in sceneObject.objectComponents)
            {
                if (!go.GetComponent(objectComponent.componentName))
                {
                    go.AddComponent(Type.GetType(objectComponent.componentName));
                }
                object component = go.GetComponent(objectComponent.componentName);
                Type type = component.GetType();
                foreach (KeyValuePair<string, object> field in objectComponent.fields)
                {
                    FieldInfo field2 = type.GetField(field.Key, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.SetField);
                    if (field2 != null)
                    {
                        field2.SetValue(component, field.Value);
                    }
                }
            }
        }

        // PORTED_RVA: 0x957ea24
        public SaveLoadMenu()
        {
        }
    }
}
