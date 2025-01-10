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
	TransformOverrideInspector, represents TransformOverride in Inspector
*/
///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

namespace MagicIconCreator
{

[CustomEditor(typeof(TransformOverride))]
    public class TransformOverrideInspector : Editor
    {
//        float lineHeight = EditorGUIUtility.singleLineHeight; //16;


        public override void OnInspectorGUI()
        {
            TransformOverride tOverride = (TransformOverride)target;
            serializedObject.Update();

            EditorGUILayout.PropertyField(serializedObject.FindProperty("docu"), true);

            if (tOverride.enabled)
            {


                string[] array = GetFiles();
                if (array.Length > 0)
                {
                    var defaultOverrideProp = serializedObject.FindProperty("defaultOverwrite");

                    int choiceIndex = Array.IndexOf(array, defaultOverrideProp.stringValue);
                    if (choiceIndex < 0) choiceIndex = 0;

                    int newChoiceIndex = EditorGUILayout.Popup("Default", choiceIndex, array);
                    defaultOverrideProp.stringValue = array[newChoiceIndex];
                    if (choiceIndex != newChoiceIndex)
                    {
                        tOverride.defaultOverwrite = defaultOverrideProp.stringValue; // to get instant switch
                        tOverride.LoadTransform();
                    }
                }

                EditorGUILayout.PropertyField(serializedObject.FindProperty("overwritePosition"), true);
                EditorGUILayout.PropertyField(serializedObject.FindProperty("overwriteRotation"), true);

                if (Application.isPlaying && tOverride.enabled)
                {
                    if (GUILayout.Button("Save Transform", GUILayout.Height(40)))
                    {
                        tOverride.SaveTransform();
                    }

                }
            }

            serializedObject.ApplyModifiedProperties();
        }

        string[] GetFiles()
        {
            var info = new DirectoryInfo(((TransformOverride) target).GetFolder());
            FileInfo[] fileInfos = info.GetFiles();

            List<string> list = new List<string>();

            for (int i = 0; i < fileInfos.Length; i++)
            {
                if (fileInfos[i].Name.EndsWith(".bin"))         list.Add(fileInfos[i].Name);
            }

            return list.ToArray();
        }



    }// class
}// ns
