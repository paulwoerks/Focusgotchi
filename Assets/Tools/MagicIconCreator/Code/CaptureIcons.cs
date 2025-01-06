#if (UNITY_EDITOR)

using UnityEngine;
using System.Collections;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine.UI;
using UnityEditor;



////////////////////////////////////////////////////////////////////////////////////////////////////////////////
/*
	CaptureIcons, snapshots icons
*/
////////////////////////////////////////////////////////////////////////////////////////////////////////////////


namespace MagicIconCreator
{

    public class CaptureIcons : MonoBehaviour
    {
        static readonly string docuStr =
@"<size=11>Settings for icon capturing process.

<b>Scale Speed Factor:</b> Speed factor for scaling using mouse wheel. MIC tries to find an optimal speed depending on prefab size. This factor multiplies to it.

Drop a folder where to save Icons in.

<b>Down Scale:</b> Determines Icon size. Dependent on game window size. E.g. if your game window size is 512x512 and you want 128x128 sized icons, set it to 4. Set to 1 for no scaling.

<b>Overwrite:</b> Overwrite or not? Only used on 'Snapshot All'. You won't get a dialog in case the Icon already exists. 'Snapshot' always overwrites.
</size>";
        public Documentation docu = new Documentation(docuStr);

        // notification:
        public delegate void OnMeshLoaded();
        public static OnMeshLoaded onMeshLoaded;
        public GameObject GetCurMeshPrefab() { return curMeshPrefab;}


        public static bool active = false;
        struct TransformData
        {
            public bool dirty;
            public Vector3 pos;
            public Quaternion rot;

            public void Reset()
            {
                pos = Vector3.zero;
                rot = Quaternion.identity;
            }

            public void FromTransform(Transform t)
            {
                pos = t.position;
                rot = t.rotation;
                dirty = true;
            }

            public void ToTransform(Transform t)
            {
                t.position = pos;
                t.rotation = rot;
            }
        }


        [Tooltip("Factor for scale speed (MouseWheel)")]
        public float scaleSpeedFactor = 1f;

        public string savePath = "Assets/MagicIconCreator/Out";


        [Header("---- Capture Settings ----")]
        [Tooltip("Icon size. How much the screen is scaled down. E.g. if your game window size is 512x512 and you want 128x128 sized icons, set it to 4. 1 for no scale")]
        [Range(1, 8)]
        public int downScale = 4;

        [Tooltip("Overwrite or not? Only used on 'Snapshot All'. You won't get a dialog in case the Icon already exists. 'Snapshot' always overwrites")]
        public bool overwrite = true;



        List<string> meshPrefabs;
        int curMeshPrefabIndex = 0;
        GameObject curMeshPrefab;
        float curMeshPrefabSize = 1f;
        TransformData[] curMeshTransformData;
        TransformData lastMeshTransformData = new TransformData(); // only used for rotation
        Vector3 normPos = new Vector3();  // normalized position change
        Transform iconTransform;
        Text curMeshPrefabName;
        Canvas uiCanvas;
        Canvas checkerBoardCanvas;
        Canvas screenspaceCameraCanvas;

        GameObject meshPrefab; // prefab on disk

        bool canMove = true;
        bool dirty = false;
        float mouseWay;
        GameObject errorText;
        GameObject photoOverlay;

        GameObject invisibleBackground;
        GameObject invisibleForeground;

        CreateItems createItems;
        void Awake()
        {
            InputHandler.SetInputModule();

            // all this to find the errortxt...
            active = true;

            Transform[] trs = gameObject.GetComponentsInChildren<Transform>(true);
            foreach (Transform t in trs)
            {
                if (t.name == "ErrorText")
                {
                    errorText = t.gameObject;
                }
                else if (t.name == "PhotoOverlay")
                {
                    photoOverlay = t.gameObject;
                }

            }

            invisibleBackground = transform.Find("CanvasCamera/Background/Invisible").gameObject;
            invisibleForeground = transform.Find("CanvasOverlay/Foreground/Invisible").gameObject;

        }


        void Start()
        {
            // find all MeshPrefabs according to settings in Inspector
            if (string.IsNullOrEmpty(savePath))
            {
                savePath = "Assets/MagicIconCreator/Out";
            }

            Directory.CreateDirectory(savePath + "/Icons");
            curMeshPrefabName = GameObject.Find("InfoText").GetComponent<Text>();
            uiCanvas = GameObject.Find("UI").GetComponent<Canvas>();
            checkerBoardCanvas = GameObject.Find("Checkerboard").GetComponent<Canvas>();
            screenspaceCameraCanvas = GameObject.Find("CanvasCamera").GetComponent<Canvas>();
            iconTransform = GameObject.Find("Icon").transform;

            createItems = GetComponent<CreateItems>();
#if UNITY_2018_3_OR_NEWER
            if (createItems != null) createItems.enabled= false;
#endif



            GameObject.Find("LoadingScreen").GetComponent<LoadingScreen>().StartLoading();
            GetComponent<SearchPrefabs>().FindPrefabs(OnFindFinished);
        }


        public void OnFindFinished(List<string> prefabPathes)
        {
            GameObject.Find("LoadingScreen").GetComponent<LoadingScreen>().StopLoading();

            meshPrefabs = prefabPathes;
            if (meshPrefabs.Count == 0)
            {
                errorText.SetActive(true);
            }
            else
            {
                curMeshTransformData = new TransformData[meshPrefabs.Count];
                CreateCurMeshPrefab();
            }
        }


        public void Next()
        {
            Step(1);
        }

        public void NextFF()
        {
            Step(Math.Max(meshPrefabs.Count / 8, 1));
        }

        public void Prev()
        {
            Step(-1);
        }

        public void PrevFF()
        {
            Step(-Math.Max(meshPrefabs.Count / 8, 1));
        }



        void PlaceCurMeshPrefab()
        {
            //
            if (curMeshPrefab == null) return;
            curMeshPrefab.transform.SetParent(iconTransform); // to cam

            Bounds meshBounds= Extensions.CalcEnclosingBounds(curMeshPrefab);

            curMeshPrefabSize = Mathf.Max(meshBounds.extents.magnitude, 0.01f);
            float sizeFactor = 1.5f;

            if (curMeshPrefabSize > 20f) // big mesh.. try to compensate
            {
                Camera.main.nearClipPlane = 0.5f;
                Camera.main.farClipPlane = curMeshPrefabSize * 2.1f;
                sizeFactor = 3f;
            }
            else
            {
                Camera.main.nearClipPlane = 0.01f;
                Camera.main.farClipPlane = 50f;
                sizeFactor = 1.5f; // nearer
            }


            screenspaceCameraCanvas.planeDistance = Camera.main.farClipPlane - 0.1f;


            if (!curMeshTransformData[curMeshPrefabIndex].dirty)
            {
                // not yet touched by user, calculate a fitting position
                float z = curMeshPrefabSize * sizeFactor;
                if (z > Camera.main.farClipPlane) z = Camera.main.farClipPlane - 5f;
                Vector3 delta = new Vector3(0f, -meshBounds.extents.y, z);
                curMeshPrefab.transform.position = delta;

                if (lastMeshTransformData.dirty) // first set
                {
                    curMeshPrefab.transform.position += normPos * curMeshPrefabSize;
                    curMeshPrefab.transform.rotation = lastMeshTransformData.rot;
                }

            }
            else
            {
                // already touched, copy saved data
                curMeshTransformData[curMeshPrefabIndex].ToTransform(curMeshPrefab.transform);
            }

            // notify to allow transform override:
            if (onMeshLoaded != null) onMeshLoaded();
        }


        void CreateCurMeshPrefab()
        {
            // create Mesh and place and initialize it
            if (curMeshPrefabIndex >= meshPrefabs.Count) return;
            string meshPrefabPath = meshPrefabs[curMeshPrefabIndex];

            meshPrefab = AssetDatabase.LoadAssetAtPath(meshPrefabPath, typeof(GameObject)) as GameObject;
            if (meshPrefab == null) return;
            if (curMeshPrefab != null) GameObject.Destroy(curMeshPrefab);

            dirty = false;

            bool wasActive = meshPrefab.activeSelf;
            meshPrefab.SetActive(false);
            curMeshPrefab = Instantiate(meshPrefab) as GameObject; //disabling the prefab beforehand is the only way to avoid calling Awake() on all scripts on the newly created GO
            meshPrefab.SetActive(wasActive);

            if (curMeshPrefab == null) return;


            curMeshPrefab.name = meshPrefab.name; // don't forget!  Unity changes from 'Dagger' to 'Dagger(Clone)'
            curMeshPrefabName.text = curMeshPrefab.name + "<b><color=green>" + " (" + (curMeshPrefabIndex+1) + "/" + meshPrefabs.Count + ")" + "</color></b>";

            DisablePrefab(curMeshPrefab);

            // place Mesh:
            PlaceCurMeshPrefab();

        }



        void DisablePrefab(GameObject goMesh)
        {
            // enable/disable prefab instance
            // This is because scripts may have references to objects not existing in this map. Disabling helps to avoids  'not existing reference' errors

            // goMesh should be inActive now

            MonoBehaviour[] scripts = goMesh.GetComponentsInChildren<MonoBehaviour>(true);
            for (int i = 0; i < scripts.Length; i++)
            {
                //if (scripts[i] != null) scripts[i].enabled = false;
                if (scripts[i] != null)            GameObject.DestroyImmediate(scripts[i]); // Destroy() without immediate does not work
            }

            // avoid falling:
            Rigidbody[] rb = goMesh.GetComponentsInChildren<Rigidbody>(true);
            for (int i = 0; i < rb.Length; i++)
            {
                rb[i].useGravity = false;
            }

            Collider[] coll = goMesh.GetComponentsInChildren<Collider>(true);
            for (int i = 0; i < coll.Length; i++)
            {
                coll[i].enabled = false;
            }

            goMesh.SetActive(true);
        }


        public void Snapshot()
        {
            // snapshot current
            IEnumerator cor = CoRenderScreenToTexture(1);
            StartCoroutine(cor);

        }


        public void SnapshotAll()
        {
            // snapshot all
            IEnumerator cor = CoRenderScreenToTexture(meshPrefabs.Count);
            StartCoroutine(cor);
        }


        bool CanWriteFile(string fn, int howMany)
        {
            if (overwrite) return true;
            if (howMany == 1) return true; // always overwrite one snapshot

            return !File.Exists(fn);
        }

        IEnumerator CoRenderScreenToTexture(int howMany)
        {
            canMove = false;

            for (int i = 0; i < howMany; i++)
            {
                if (howMany == 1)
                {
                    photoOverlay.SetActive(true);
                    GetComponent<AudioSource>().Play();
                    yield return new WaitForSeconds( createItems.enabled && createItems.uiPrefab!=null? 0.1f : 0.5f);

                    photoOverlay.SetActive(false);
                }

                checkerBoardCanvas.enabled = false;
                uiCanvas.enabled = false;
                invisibleBackground.SetActive(false);
                invisibleForeground.SetActive(false);
                yield return new WaitForEndOfFrame();

                int width = Screen.width;
                int height = Screen.height;
                Texture2D tex = new Texture2D(width, height, TextureFormat.ARGB32, false);

                // Read screen contents into the texture
                tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                tex.Apply();

                if (downScale != 1)
                {
                    TextureScale.Bilinear(tex, width/downScale, height/downScale);
                }


                // Encode texture into PNG
                byte[] bytes = tex.EncodeToPNG();
                GameObject.Destroy(tex);

                string name = curMeshPrefab == null ? "CouldNotCreate" : curMeshPrefab.name;
                string iconFileName = savePath + "/Icons/" + name + ".png";
                if (CanWriteFile(iconFileName, howMany))
                {
                    File.WriteAllBytes(iconFileName, bytes);
#if (!UNITY_2018_3_OR_NEWER)
                    if (createItems != null && createItems.enabled)    createItems.Run(iconFileName, meshPrefab, bytes);
#endif
                }

                if (howMany > 1) Next();
            }

            AssetDatabase.Refresh();
            uiCanvas.enabled = true;
            checkerBoardCanvas.enabled = true;
            invisibleBackground.SetActive(true);
            invisibleForeground.SetActive(true);


            canMove = true;
        }


        void Update()
        {
            if (curMeshPrefab == null) return;
            if (!canMove) return;

            if (InputHandler.GetMouseButton(0))
            {
                //
                float x = InputHandler.GetMouseDeltaX();
                float y = InputHandler.GetMouseDeltaY();

                mouseWay += new Vector2(x, y).magnitude;
                if (mouseWay > 1.5f)
                {
                    dirty = true;
                    bool leftControl = InputHandler.LeftCtrlPressed();
                    bool leftShift = InputHandler.LeftShiftPressed();

                    if (leftControl && leftShift)
                    {
                        // find axis to rotate around and rotate stepwise (15°)
                        float anglePerWay = 20f;
                        float xRot = Mathf.Abs(y) > Mathf.Abs(x)?  y*anglePerWay:0f;
                        float yRot = Mathf.Abs(x) > Mathf.Abs(y)?  x*anglePerWay:0f; // x * anglePerWay;
                        Vector3 deltaRot = new Vector3(xRot, yRot*-1f, 0f);

                        if (mouseWay > 3f)
                        {
                            // step 15 degrees
                            mouseWay = 0f;
                            deltaRot.Normalize();
                            deltaRot *= 15f;
                            curMeshPrefab.transform.Rotate(deltaRot, Space.World);
                        }

                        //curMeshPrefab.transform.Rotate(new Vector3(xRot, yRot, 0f), Space.World);
                        //curMeshPrefab.transform.Rotate(new Vector3(0f, yRot, xRot), Space.Self);

                    }
                    else if (leftControl)
                    {
                        // rotate
                        float anglePerWay = 20f;
                        float xRot = y * anglePerWay;
                        float yRot = x * anglePerWay*-1f;

                        curMeshPrefab.transform.Rotate(new Vector3(xRot, yRot, 0f), Space.World);
                    }
                    else
                    {
                        // translate
                        float distPerWay = curMeshPrefabSize * 0.08f;
                        float xTranslation = x * distPerWay;
                        float yTranslation = y * distPerWay;
                        normPos += new Vector3(xTranslation, yTranslation, 0f) / curMeshPrefabSize;

                        curMeshPrefab.transform.Translate(new Vector3(xTranslation, yTranslation, 0), Space.World);
                    }


                } // mouseWay
            }
            else //MB up
            {
                mouseWay = 0f;
            }

            float scaleSpeed = InputHandler.LeftShiftPressed()?  curMeshPrefabSize * 0.05f : curMeshPrefabSize * 0.01f;
            scaleSpeed *= scaleSpeedFactor;

            if (InputHandler.GetMouseWheel() < 0) // back
            {
                dirty = true;
                normPos.z += scaleSpeed / curMeshPrefabSize;
                curMeshPrefab.transform.Translate(new Vector3(0, 0, scaleSpeed), Space.World);
            }
            else if (InputHandler.GetMouseWheel() > 0) // back
            {
                dirty = true;
                normPos.z += -scaleSpeed / curMeshPrefabSize;
                curMeshPrefab.transform.Translate(new Vector3(0, 0, -scaleSpeed), Space.World);
            }
        }


        void Step(int howMuch)
        {
            if (dirty)
            {
                curMeshTransformData[curMeshPrefabIndex].FromTransform(curMeshPrefab.transform);
                lastMeshTransformData.FromTransform(curMeshPrefab.transform);
            }

            curMeshPrefabIndex = ((curMeshPrefabIndex + howMuch) % meshPrefabs.Count);
            if (curMeshPrefabIndex < 0) curMeshPrefabIndex = meshPrefabs.Count + curMeshPrefabIndex;

            CreateCurMeshPrefab();
        }


        }

    }


#endif
