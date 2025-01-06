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
	CaptureIconsInspector, represents CaptureIcons in Inspector
*/
///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

namespace MagicIconCreator
{

[CustomEditor(typeof(CaptureIcons))]
    public class CaptureIconsInspector : Editor
    {
        //        float lineHeight = EditorGUIUtility.singleLineHeight; //16;


        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.PropertyField(serializedObject.FindProperty("docu"), true);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("scaleSpeedFactor"), true);


            var savePathProp = serializedObject.FindProperty("savePath");
            EditorGUILayout.LabelField("Drop Save Folder for Icons here:");
            savePathProp.stringValue = SearchPrefabsInspector.DropAreaGUI(savePathProp.stringValue);


            EditorGUILayout.PropertyField(serializedObject.FindProperty("downScale"), true);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("overwrite"), true);



            serializedObject.ApplyModifiedProperties();
        }




    }// class
}// ns
