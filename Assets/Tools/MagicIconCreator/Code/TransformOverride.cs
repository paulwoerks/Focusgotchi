#if UNITY_EDITOR
using UnityEngine;
using System.IO;
using UnityEngine.UI;
using UnityEditor;
using System.Runtime.Serialization.Formatters.Binary;
using System;


///////////////////////////////////////////////////////////////////////////////////////////////////////////////////
/*
    TransformOverride. Allows user to override Item's transform with saved values.
*/
///////////////////////////////////////////////////////////////////////////////////////////////////////////////////

namespace MagicIconCreator
{
    public static class SaveHelper
    {
        [Serializable]
        public struct Vector3Serializer
        {
            // problem: Vector3, Quaternion cannot be serialized by Binary Formatter
            public float x;
            public float y;
            public float z;

            public void Set(Vector3 v3)
            {
                x = v3.x;
                y = v3.y;
                z = v3.z;
            }

            public Vector3 Get()
            {
                return new Vector3(x, y, z);
            }
        }

        [Serializable]
        public struct QuaternionSerializer
        {
            public float x;
            public float y;
            public float z;
            public float w;

            public void Set(Quaternion q)
            {
                x = q.x;
                y = q.y;
                z = q.z;
                w = q.w;
            }

            public Quaternion Get()
            {
                return new Quaternion(x, y, z, w);
            }
        }

        [Serializable]
        public class TransformSerializer
        {
            public Vector3Serializer pos;
            public QuaternionSerializer rot;

            public void From(Transform t)
            {
                pos.Set(t.position);
                rot.Set(t.rotation);
            }

            public void To(Transform t)
            {
                t.position = pos.Get();
                t.rotation = rot.Get();
            }
        }

    }// SaveHelper


    public class TransformOverride : MonoBehaviour
    {

        static readonly string docuStr =
@"<size=11>Overrides current Item's position and/or rotation relative to the camera with values from saved data. Useful when you re-render a given set of Icons more often. Enable this script to take effect.

Start Play Mode, position your Items as always and click <b>Save Transform</b> button. This will save Transform of current Item to folder: <b>Assets/MagicIconCreator/TransformOverrides</b>.
From now on MIC will use data from this file to place all Items. So if your Item's name is 'BigSword', you will find a 'BigSword.bin' file in <b>Assets/MagicIconCreator/TransformOverrides</b>.
Disable this script to disable this functionality.
To remove saved Transform data, remove files from the folder. <b>Never</b> remove the folder itself.

<b>Default:</b> Default file to use if no matching file (by name) is found.
<b>Overwrite Position:</b> Overwrite current Item's position with saved data.
<b>Overwrite Rotation:</b> Overwrite current Item's rotation with saved data.
</size>";
        public Documentation docu = new Documentation(docuStr);

        public bool overwritePosition;
        public bool overwriteRotation;
        public string defaultOverwrite;

        CaptureIcons captureIcons;


        void OnEnable()
        {
            //
            CaptureIcons.onMeshLoaded += OnMeshLoaded;
        }

        void OnDisable()
        {
            //
            CaptureIcons.onMeshLoaded -= OnMeshLoaded;
        }

        public string GetFolder()
        {
            // folder is labeled (Asset Label). Find it.
            string[] fs = AssetDatabase.FindAssets("l:MiCTransformOverrides", null);
            if (fs.Length > 0) return AssetDatabase.GUIDToAssetPath(fs[0]);
            return "";
        }



        string CreateFilename()
        {
            return GetFolder() + "/" + captureIcons.GetCurMeshPrefab().name + ".bin";
            //return null;
        }

        string CreateDefaultFilename()
        {
            return GetFolder() + "/" + defaultOverwrite;
            //return null;

        }


        public void SaveTransform()
        {
            if (captureIcons == null) return;
            GameObject curMeshPrefab = captureIcons.GetCurMeshPrefab();
            if (curMeshPrefab == null) return;

            BinaryFormatter bf = new BinaryFormatter();
            FileStream file = File.Create(CreateFilename());

            SaveHelper.TransformSerializer transformSerializer = new SaveHelper.TransformSerializer();
            transformSerializer.From(curMeshPrefab.transform);
            bf.Serialize(file, transformSerializer);
            file.Close();
        }

        public void LoadTransform()
        {
            if (captureIcons == null) return;
            GameObject curMeshPrefab = captureIcons.GetCurMeshPrefab();
            if (curMeshPrefab == null) return;

            string fn = CreateFilename();
            if (!File.Exists(fn))
            {
                fn = CreateDefaultFilename();
            }

            if (!File.Exists(fn)) return;

            BinaryFormatter bf = new BinaryFormatter();
            FileStream file = File.Open(fn, FileMode.Open);
            SaveHelper.TransformSerializer transformSerializer = (SaveHelper.TransformSerializer) bf.Deserialize(file);
            file.Close();
            if (transformSerializer == null) return;

            if (overwritePosition) curMeshPrefab.transform.position = transformSerializer.pos.Get();
            if (overwriteRotation) curMeshPrefab.transform.rotation = transformSerializer.rot.Get();
        }



        void OnMeshLoaded()
        {
            // called from CaptureIcons as notification
            LoadTransform();
        }



        void Start()
        {
            captureIcons = GetComponent<CaptureIcons>();


        }


    }//class

}//ns


#endif
