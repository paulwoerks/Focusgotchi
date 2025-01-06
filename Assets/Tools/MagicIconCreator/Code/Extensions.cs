using UnityEngine;
using System.Collections;
using System.Reflection;
using System;
using System.IO;


#if UNITY_EDITOR
using UnityEditor;
#endif



namespace MagicIconCreator
{

    public class DirectoryPicker : PropertyAttribute
    {
        const string defaultFolder = "Assets";
        public string path = defaultFolder;
        public string tooltip = "";
        string lastValidPath= defaultFolder;
        string wholePath;
        bool pathMustExist = true;

        public DirectoryPicker(string tooltip="", bool pathMustExist=true)
        {
            wholePath = Environment.CurrentDirectory + "/" + defaultFolder;
            wholePath= wholePath.Replace('\\', '/');
            this.tooltip = tooltip;
            this.pathMustExist = pathMustExist;
        }

        public void RestrictPathToAssets()
        {
            //return;
            if (string.IsNullOrEmpty(path))
            {
                path = lastValidPath;
                return;
            }

            path= path.Replace('\\', '/');
            if (path.EndsWith("/"))
            {
                path= path.Remove(path.Length - 1);
            }

            if (path.StartsWith(defaultFolder)) //relative path
            {
                if (pathMustExist && !Directory.Exists(path))
                {
                    path = lastValidPath;
                    return;
                }
            }
            else // absolute path
            {
                if (!path.StartsWith(wholePath))
                {
                    // somewhere outside project
                    path = lastValidPath;
                    return;
                }

                // whole path, cut it
                path = path.Replace(wholePath, defaultFolder);
            }

            // valid path:
            lastValidPath = path;
        }
    }





    public static class Extensions
    {

        public static GameObject FindChildDeep(this GameObject goFrom, string name)
        {
            // in case user tried: gameObj/subObj
            Transform t = goFrom.transform.Find(name);
            if (t != null) return t.gameObject;

            Transform[] ts = goFrom.GetComponentsInChildren<Transform>();
            for (int i = 0; i < ts.Length; i++)
            {
                if (ts[i].gameObject.name == name) return ts[i].gameObject;
            }

            return null;
        }

        /*
        public static Bounds CalcEnclosingBounds(GameObject goFrom)
        {
            Bounds meshBounds = new Bounds();

            MeshFilter[] mfs = goFrom.GetComponentsInChildren<MeshFilter>();
            for (int i = 0; i < mfs.Length; i++)
            {
                if (mfs[i].mesh != null)
                {
                    meshBounds.Encapsulate(mfs[i].mesh.bounds);
                }
            }

            SkinnedMeshRenderer[] sk = goFrom.GetComponentsInChildren<SkinnedMeshRenderer>();
            for (int i = 0; i < sk.Length; i++)
            {
                if (sk[i].sharedMesh != null)
                {
                    meshBounds.Encapsulate(sk[i].sharedMesh.bounds);
                }
            }

            return meshBounds;
        }
        */

        public static Bounds CalcEnclosingBounds(GameObject goFrom)
        {
            Bounds meshBounds = new Bounds();
            goFrom.transform.position = Vector3.zero;


            Renderer[] mfs = goFrom.GetComponentsInChildren<Renderer>();
            for (int i = 0; i < mfs.Length; i++)
            {
                meshBounds.Encapsulate(mfs[i].bounds);
            }

            SkinnedMeshRenderer[] sk = goFrom.GetComponentsInChildren<SkinnedMeshRenderer>();
            for (int i = 0; i < sk.Length; i++)
            {
                if (sk[i].sharedMesh != null)
                {
                    meshBounds.Encapsulate(sk[i].sharedMesh.bounds);
                }
            }

            return meshBounds;
        }

    }
}