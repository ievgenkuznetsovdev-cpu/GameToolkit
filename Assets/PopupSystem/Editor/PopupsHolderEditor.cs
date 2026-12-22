using UnityEditor;
using UnityEngine;

namespace IKDev.Core.PopupSystem.Editor
{
    [CustomEditor(typeof(Runtime.PopupsHolder))]
    public class PopupsHolderEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            GUILayout.Space(10);

            if (GUILayout.Button("Populate Dictionary"))
            {
                var holder = (Runtime.PopupsHolder)target;
                holder.PopulateDictionary();
                EditorUtility.SetDirty(holder);
            }
        }
    }
}
