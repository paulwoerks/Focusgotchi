#if (UNITY_EDITOR)

using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;



////////////////////////////////////////////////////////////////////////////////////////////////////////////////
/*
	SearchPrefabs, searches prefabs for the MagicItemCreater, returns list of strings (pathes).
    Searches for: Prefabs, must have Mesh, must have script file (if any)
*/
////////////////////////////////////////////////////////////////////////////////////////////////////////////////


namespace MagicIconCreator
{

    public class SearchPrefabs : MonoBehaviour
    {
        static readonly string docuStr =
@"<size=11>Set which prefabs you want to find and iconize.
Drop a root Folder to search for prefabs to iconize, e.g 'Assets/Prefabs/Items'.

<b>Script Name To Find:</b> Optional. Leave blank to ignore. Use this to identify prefabs more accurately. Prefabs must have a script of this name attached to be iconized, e.g. <b>ItemInWorls.cs</b>.
</size>";
        public Documentation docu = new Documentation(docuStr);

        //[Header("---- Search Settings ----")]
        public string searchPath;
        public string scriptNameToFind;


        public delegate void OnFindFinished(List<string> prefabPathes);

        public void FindPrefabs(OnFindFinished onFindFinished)
        {
            //
            //Debug.Log(searchPath);

            IEnumerator coFind = CoFindPrefabs(onFindFinished);
            StartCoroutine(coFind);
        }


        IEnumerator CoFindPrefabs(OnFindFinished onFindFinished)
        {
            //
            List<string> prefabPathes = new List<string>();

            string[] guids;
            if (string.IsNullOrEmpty(searchPath))
            {
                guids = AssetDatabase.FindAssets("t:prefab"); // search over ALL assets
            }
            else
            {
                string[] pathes = { searchPath };
                guids = AssetDatabase.FindAssets("t:prefab", pathes); // search path only
            }

            int count = 0;
            for (int i = 0; i < guids.Length; i++)
            {
                string prefabPath = AssetDatabase.GUIDToAssetPath(guids[i]);
                if (string.IsNullOrEmpty(prefabPath)) continue;

                if (IsValidPrefab(prefabPath, scriptNameToFind))
                {
                    //Debug.Log(prefabPath);
                    prefabPathes.Add(prefabPath);
                }

                count++;
                if (count % 10 == 0) yield return null;
            }

            yield return new WaitForSeconds(0.5f); // test

            // finished, call client
            onFindFinished(prefabPathes);
        }


        bool HasValidMesh(GameObject meshPrefab)
        {
            //
            MeshFilter[] mfs = meshPrefab.GetComponentsInChildren<MeshFilter>();
            if (mfs.Length == 0) return false;
            for (int i=0; i< mfs.Length; i++)
            {
                if (mfs[i].sharedMesh != null) return true; // found at least one valid Mesh
            }

            return false;
        }

        bool HasValidSkinnedMesh(GameObject meshPrefab)
        {
            //
            SkinnedMeshRenderer[] smr = meshPrefab.GetComponentsInChildren<SkinnedMeshRenderer>();
            if (smr.Length == 0) return false;
            for (int i = 0; i < smr.Length; i++)
            {
                if (smr[i].sharedMesh != null) return true; // found at least one valid skinnedMesh
            }

            return false;
        }




        bool IsValidPrefab(string prefabPath, string scriptNameToFind)
        {
            // are all assets used in this prefab?
            GameObject meshPrefab = AssetDatabase.LoadAssetAtPath(prefabPath, typeof(GameObject)) as GameObject;
            if (meshPrefab == null) return false;

            if (!HasValidMesh(meshPrefab) && !HasValidSkinnedMesh(meshPrefab))
            {
                return false;
            }


            if (!string.IsNullOrEmpty(scriptNameToFind))
            {
                string[] dep = AssetDatabase.GetDependencies(prefabPath, false);
                for (int i = 0; i < dep.Length; i++)
                {
                    if (dep[i].EndsWith(scriptNameToFind)) return true;
                }

                return false;
            }

            return true;
        }

        /*
        public List<string> FindPrefabs(string searchPath, string scriptNameToFind)
        {
            //
            List<string> prefabPathes = new List<string>();

            string[] guids;
            if (string.IsNullOrEmpty(searchPath))
            {
                guids = AssetDatabase.FindAssets("t:prefab"); // search over ALL assets
            }
            else
            {
                string[] pathes = { searchPath };
                guids = AssetDatabase.FindAssets("t:prefab", pathes); // search path only
            }

            for (int i = 0; i < guids.Length; i++)
            {
                string prefabPath = AssetDatabase.GUIDToAssetPath(guids[i]);
                if (string.IsNullOrEmpty(prefabPath)) continue;

                if (IsValidPrefab(prefabPath, scriptNameToFind))
                {
                    //Debug.Log(prefabPath);
                    prefabPathes.Add(prefabPath);
                }
            }

            return prefabPathes;
        }
        */



        void Update()
        {

            if (InputHandler.EscPressed())
            {
                EditorApplication.ExecuteMenuItem("Edit/Play");
            }

        }

    }
}

#endif
