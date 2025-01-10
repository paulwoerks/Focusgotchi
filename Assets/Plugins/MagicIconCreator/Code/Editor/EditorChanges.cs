using UnityEngine;
using System.Collections;
using UnityEditor;

namespace MagicIconCreator
{

    [CustomPropertyDrawer(typeof(DirectoryPicker))]
    public class DirectoryPickerDrawer : PropertyDrawer
    {
        const float buttonWidth = 30f;

        public override void OnGUI(Rect _position, SerializedProperty _property, GUIContent _label)
        {
            float buttonHeight = EditorGUIUtility.singleLineHeight; // 20f;

            float yOffset = 0;
            float xOffset = EditorGUIUtility.labelWidth;

            Rect labelPos = new Rect(_position.x, _position.y, xOffset, buttonHeight);
            Rect txtPos = new Rect(_position.x + xOffset, _position.y + yOffset, _position.width-buttonWidth-xOffset, buttonHeight);
            Rect bpos = new Rect(txtPos.xMax, txtPos.yMin, buttonWidth, buttonHeight);

            DirectoryPicker dirPicker = (DirectoryPicker)attribute;
            dirPicker.path = _property.stringValue;

            EditorGUI.LabelField(labelPos, new GUIContent(_label.text, dirPicker.tooltip));

            if (GUI.Button(bpos, "..."))
            {
                dirPicker.path= EditorUtility.OpenFolderPanel("Folder to search for prefabs", dirPicker.path, "");
            }

            dirPicker.path= EditorGUI.TextField(txtPos, dirPicker.path);//   inTxt);
            dirPicker.RestrictPathToAssets();


            _property.stringValue = dirPicker.path;
            //GUIUtility.ExitGUI();

        }

    }


}