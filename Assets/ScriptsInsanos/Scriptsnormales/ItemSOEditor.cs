#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(ItemSO))]
public class ItemSOEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.PropertyField(serializedObject.FindProperty("itemName"), new GUIContent("Nombre"));

        SerializedProperty type = serializedObject.FindProperty("type");
        EditorGUILayout.PropertyField(type, new GUIContent("Tipo"));

        EditorGUILayout.Space();

        if (type.enumValueIndex == (int)ItemType.Weapon)
        {
            EditorGUILayout.LabelField("Arma", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("damage"), new GUIContent("Daño"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("attackSpeed"), new GUIContent("Velocidad de ataque"));
        }
        else
        {
            EditorGUILayout.LabelField("Equipamiento", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("extraLife"), new GUIContent("Vida extra"));
        }

        serializedObject.ApplyModifiedProperties();
    }
}
#endif
