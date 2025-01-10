#if UNITY_EDITOR
using UnityEngine;
using System.IO;
using UnityEngine.UI;
using UnityEditor;


///////////////////////////////////////////////////////////////////////////////////////////////////////////////////
/*
    CreateItems. Creates Sprites and Item Prefabs
*/
///////////////////////////////////////////////////////////////////////////////////////////////////////////////////

namespace MagicIconCreator
{
    public enum AddPhysicsSettings
    {
        DoNotTouch,
        WeAreAsOne,
        SplitMeshesOnly,
        TrySplitMeshesAndUI
    }

    public enum AddScriptSettings
    {
        KeepOnlyConnection,
        DefaultImplementation
    }

    public class CreateItems : MonoBehaviour
    {
        static readonly string docuStr =
@"<size=11>Creates Items automatically and connects them to Icons. See manual on how this works. Does only work in Unity versions prior to 2018.3. Enable script to make it work.
With increasing Unity experience over the years my recommendation is to not use this system, but instead go for Scriptable Objects or buy a specialized package from Asset Store to create Items. So this only exists for backward compatibility reasons.

<b>UI Prefab:</b> Item Representation in UI. This will copy the prefab to /ItemsInUI, copy the mesh prefab to /ItemsInWorld and connect them. Will also change Icon to Sprite and connect it to UI Prefab.

<b>Image Name:</b> Game object name of Image to connect to Sprite. Use path for perfect control, name to search in all children or leave blank to find the first Image in all children. See manual.

<b>Add Physics Settings:</b> Please refer to manual.

<b>Add Script Settings:</b> Adds connection data only or add a default implementation for the Item (Drag&Drop, Pickup). Please refer to manual.
</size>";
        public Documentation docu = new Documentation(docuStr);

        [Header("---- Create Settings ----")]
        [Tooltip("Item Representation in UI. This will copy the prefab to /ItemsInUI, copy the mesh prefab to /ItemsInWorld and connect them. Will also change Icon to Sprite and connect it to UI Prefab.")]
        public GameObject uiPrefab;
        [Tooltip("Game object name of Image to connect to Sprite. Use path for perfect control, name to search in all children or leave blank to find the first Image in all children")]
        public string imageName;    // name of GO where image can be found
        [Tooltip("Adds physics or not, please refer to the manual")]
        public AddPhysicsSettings addPhysicsSettings;
        [Tooltip("Adds connection data only or add a default implementation for the Item (Drag&Drop, Pickup)")]
        public AddScriptSettings addScriptSettings;

        CaptureIcons captureIcons;

        void Start()
        {
            if (uiPrefab == null) return;

            captureIcons = GetComponent<CaptureIcons>();
            Directory.CreateDirectory(captureIcons.savePath + "/ItemsInWorld");
            Directory.CreateDirectory(captureIcons.savePath + "/ItemsInUI");

        }

        public void Run(string iconPath, GameObject meshPrefab, byte[] bytes)
        {
            if (uiPrefab == null) return;
            if (!enabled) return;

            //
            string outUIPath = captureIcons.savePath + "/ItemsInUI/" + meshPrefab.name  + "_UI.prefab";
            string outMeshPath = captureIcons.savePath + "/ItemsInWorld/" + meshPrefab.name + ".prefab";

#if UNITY_2018_3_OR_NEWER
            GameObject curMeshPrefabOnDisk = PrefabUtility.SaveAsPrefabAsset(meshPrefab, outMeshPath);
            GameObject curUIPrefabOnDisk = PrefabUtility.SaveAsPrefabAsset(uiPrefab, outUIPath);
#else
            GameObject curMeshPrefabOnDisk = PrefabUtility.CreatePrefab(outMeshPath, meshPrefab);
            GameObject curUIPrefabOnDisk = PrefabUtility.CreatePrefab(outUIPath, uiPrefab);
#endif


            ConnectAndAddPhysics(curMeshPrefabOnDisk, curUIPrefabOnDisk);

            // set image:
            ConvertTextureToSprite(iconPath); // must do that
            ConnectSpriteToUIPrefab(curUIPrefabOnDisk, iconPath);
        }


        void ConnectSpriteToUIPrefab(GameObject curUIPrefabOnDisk, string iconPath)
        {
            // search image and set it
            Image img = null;
            if (string.IsNullOrEmpty(imageName)) img = curUIPrefabOnDisk.GetComponentInChildren<Image>();
            else
            {
                GameObject go = curUIPrefabOnDisk.FindChildDeep(imageName);
                if (go != null) img = GetComponent<Image>();
            }

            if (img != null)
            {
                Sprite s= (Sprite)AssetDatabase.LoadAssetAtPath(iconPath, typeof(Sprite));
                img.sprite = s;
            }
        }

        MICItemData CreateOn(GameObject curPrefabOnDisk)
        {
            if (addScriptSettings == AddScriptSettings.KeepOnlyConnection)
            {
                MICItemData item = curPrefabOnDisk.GetComponent<MICItemData>();
                if (item == null) item = curPrefabOnDisk.AddComponent<MICItemData>();
                return item;
            }
            else
            {
                MICItem item = curPrefabOnDisk.GetComponent<MICItem>();
                if (item == null) item = curPrefabOnDisk.AddComponent<MICItem>();
                return item;
            }
        }


        void ConnectToUI(GameObject curMeshPrefabOnDisk, GameObject curUIPrefabOnDisk)
        {
            //
            MICItemData data = CreateOn(curMeshPrefabOnDisk);
            data.itemPrefabInUI = curUIPrefabOnDisk;
        }

        void ConnectToWorld(GameObject curMeshPrefabOnDisk, GameObject curUIPrefabOnDisk)
        {
            //
            MICItemData data = CreateOn(curUIPrefabOnDisk);
            data.itemPrefabInWorld = curMeshPrefabOnDisk;
        }

        bool HasActiveCollider(GameObject meshPrefab)
        {
            Collider[] coll = meshPrefab.GetComponentsInChildren<Collider>();
            for (int i = 0; i < coll.Length; i++)
            {
                if (coll[i].enabled && !coll[i].isTrigger) return true; // already has Collider
            }

            return false;
        }

        void DeleteAllCollider(GameObject meshPrefab)
        {
            // delete all collider in the mesh if they are not triggers and all RB. This is to replace them
            Collider[] coll = meshPrefab.GetComponentsInChildren<Collider>();
            for (int i = 0; i < coll.Length; i++)
            {
                if (!coll[i].isTrigger)
                {
                    DestroyImmediate(coll[i], true);
                }
            }

            Rigidbody[] rb = meshPrefab.GetComponentsInChildren<Rigidbody>();
            for (int i = 0; i < rb.Length; i++)
            {
                DestroyImmediate(rb[i], true);
            }


        }

        void ConnectAndAddPhysics(GameObject meshPrefab, GameObject uIPrefab)
        {
            //
            if (addPhysicsSettings == AddPhysicsSettings.DoNotTouch)
            {
                // just connect, don't change prefabs in any other way besides adding script
                ConnectToUI(meshPrefab, uIPrefab);
                ConnectToWorld(meshPrefab, uIPrefab);
                return;
            }

            DeleteAllCollider(meshPrefab);


            // set MeshCollider to all Meshes (needed by all other modes):
            MeshFilter[] meshes = meshPrefab.GetComponentsInChildren<MeshFilter>();
            for (int i = 0; i < meshes.Length; i++)
            {
                // add collider to all Meshes:
                MeshCollider mc = meshes[i].gameObject.AddComponent<MeshCollider>();
                mc.convex = true;
            }


            if (addPhysicsSettings == AddPhysicsSettings.WeAreAsOne)
            {
                // one Rigidbody and script for all
                meshPrefab.AddComponent<Rigidbody>();
                ConnectToWorld(meshPrefab, uIPrefab);
                ConnectToUI(meshPrefab, uIPrefab);
                return;
            }

            if (addPhysicsSettings == AddPhysicsSettings.SplitMeshesOnly)
            {
                // makes every Mesh clickable and reactive to physics, pickup will pickup the whole thing
                ConnectToWorld(meshPrefab, uIPrefab);

                for (int i = 0; i < meshes.Length; i++)
                {
                    meshes[i].gameObject.AddComponent<Rigidbody>();
                    ConnectToUI(meshes[i].gameObject, null); // add script to every mesh, but keep UI connection to null (this is tested in MICItem.ToUI())
                }

                ConnectToUI(meshPrefab, uIPrefab);
                return;
            }

            if (addPhysicsSettings == AddPhysicsSettings.TrySplitMeshesAndUI)
            {
                // try to find an UI for every mesh, this will decouple meshes, UIs  must be present in save path
                ConnectToWorld(meshPrefab, uIPrefab);

                for (int i = 0; i < meshes.Length; i++)
                {
                    meshes[i].gameObject.AddComponent<Rigidbody>();

                    string curUIPath = captureIcons.savePath + "/ItemsInUI/" + meshes[i].gameObject.name + "_UI.prefab";
                    GameObject curUIPrefab = AssetDatabase.LoadAssetAtPath(curUIPath, typeof(GameObject)) as GameObject;
                    ConnectToUI(meshes[i].gameObject, curUIPrefab); // null or valid
                }//for

                ConnectToUI(meshPrefab, uIPrefab); // will pickup all Items that did not find a prefab
                return;
            }
        }


        void ConvertTextureToSprite(string fileName)
        {
            // loads png, converts it metadata, so that it is a Sprite, very slow because of importing twice
            AssetDatabase.ImportAsset(fileName, ImportAssetOptions.Default);

            TextureImporter importer = (TextureImporter)TextureImporter.GetAtPath(fileName); // add to database
            if (importer == null) return;

            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureType = TextureImporterType.Sprite;
            importer.mipmapEnabled = false;
            importer.anisoLevel = -1;
            importer.spriteImportMode = SpriteImportMode.Single;

            AssetDatabase.ImportAsset(fileName, ImportAssetOptions.ForceUpdate); // re-import with changed settings
        }

    }//class

}//ns


#endif
