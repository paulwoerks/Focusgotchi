using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
/*
	DocumentationAttributeDrawer
*/
///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

namespace MagicIconCreator
{

    [CustomPropertyDrawer(typeof(Documentation))]
    public class DocumentationAttributeDrawer : PropertyDrawer
    {

        const float lineHeight = 16f;
        float rectHeight = 200f;


        Documentation GetDocumentation(SerializedProperty _prop)
        {
            // gets Obj from prop
            var obj = fieldInfo.GetValue(_prop.serializedObject.targetObject);
            return obj as Documentation;
        }

        public override float GetPropertyHeight(SerializedProperty _prop, GUIContent label)
        {
            SerializedProperty showProp = _prop.FindPropertyRelative("show");

            Documentation documentation = GetDocumentation(_prop);
            var content = new GUIContent(documentation.text);
            var style = GUI.skin.GetStyle("helpbox");
            style.richText = true;

            var height = style.CalcHeight(content, EditorGUIUtility.currentViewWidth - 50f) + lineHeight * 0.2f; //
            rectHeight = height;

            return showProp.boolValue ? rectHeight + lineHeight : lineHeight;
        }


        public override void OnGUI(Rect _position, SerializedProperty _prop, GUIContent _label)
        {

            SerializedProperty showProp = _prop.FindPropertyRelative("show");

            Documentation documentation = GetDocumentation(_prop);

            EditorGUI.BeginChangeCheck();

            Rect foldOutRect = _position;
            foldOutRect.height = lineHeight;
            showProp.boolValue = EditorGUI.Foldout(foldOutRect, showProp.boolValue, "More Information...");
            if (showProp.boolValue)
            {
                Rect textareaPos = _position;
                textareaPos.yMin += lineHeight;
                textareaPos.height = rectHeight;


                EditorGUI.HelpBox(textareaPos, documentation.text, MessageType.Info);
            }
            EditorGUI.EndChangeCheck();
        }


        public static void Draw(Documentation docu)
        {
            // version for EditorWindow
            docu.show = EditorGUILayout.Foldout(docu.show, "More Information...");
            if (docu.show)
            {
                var style = GUI.skin.GetStyle("helpbox");
                style.richText = true;
                EditorGUILayout.LabelField(docu.text, style);

                //EditorGUILayout.HelpBox(docu.text, MessageType.Info, true);
            }
        }


    }


}// ns
