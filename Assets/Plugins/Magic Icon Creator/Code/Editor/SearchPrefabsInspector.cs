using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System;
using UnityEditor.SceneManagement;
using UnityEditor.Animations;
using UnityEngine.AI;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
/*
	SearchPrefabsInspector, represents SearchPrefabs in Inspector
*/
///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

namespace MagicIconCreator
{

[CustomEditor(typeof(SearchPrefabs))]
    public class SearchPrefabsInspector : Editor
    {
        //        float lineHeight = EditorGUIUtility.singleLineHeight; //16;


        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.PropertyField(serializedObject.FindProperty("docu"), true);

            var searchPathProp = serializedObject.FindProperty("searchPath");
            EditorGUILayout.LabelField("Drop Root Folder here:");
            searchPathProp.stringValue = DropAreaGUI(searchPathProp.stringValue);

            EditorGUILayout.PropertyField(serializedObject.FindProperty("scriptNameToFind"), true);





            serializedObject.ApplyModifiedProperties();
        }


        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /*
            Drag&Drop folders
        */
        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        static bool IsFolder(UnityEngine.Object o)
        {
            string path = AssetDatabase.GetAssetPath(o);
            if (string.IsNullOrEmpty(path)) return false;

            return Directory.Exists(path);
        }

        static bool FolderDragOk()
        {
            // check if dragged Obj(s) are ok
            if (DragAndDrop.objectReferences.Length > 1) return false;
            return IsFolder(DragAndDrop.objectReferences[0]);
        }



        static public string DropAreaGUI(string startPath)
        {
            Event evt = Event.current;
            Rect drop_area = GUILayoutUtility.GetRect(0.0f, 40.0f, GUILayout.ExpandWidth(true));

            GUI.Box(drop_area, startPath);

            switch (evt.type) // only getting events if Drag is over UI
            {
                case EventType.DragUpdated:
                case EventType.DragPerform:
                    if (!drop_area.Contains(evt.mousePosition))
                        return startPath;

                    DragAndDrop.visualMode = FolderDragOk() ? DragAndDropVisualMode.Copy : DragAndDropVisualMode.Rejected;


                    if (evt.type == EventType.DragPerform)
                    {
                        DragAndDrop.AcceptDrag();
                        if (FolderDragOk())
                        {
                            return AssetDatabase.GetAssetPath(DragAndDrop.objectReferences[0]);
                            //Debug.Log(folderStringProp.stringValue);
                        }
                    }
                    break;
            }

            return startPath;
        }


    }// class
}// ns
