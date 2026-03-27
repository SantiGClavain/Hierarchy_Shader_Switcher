using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System.IO;

[CustomEditor(typeof(HierarchyShaderSwitcher))]
public class HierarchyShaderSwitcherEditor : Editor
{
    private SerializedProperty modelHierarchyProperty;
    private SerializedProperty switchMaterialProperty;

    private void OnEnable()
    {
        modelHierarchyProperty = serializedObject.FindProperty("modelHierarchy");
        switchMaterialProperty = serializedObject.FindProperty("switchMaterial");
    }

    public override void OnInspectorGUI()
    {
        HierarchyShaderSwitcher hierarchyShaderSwitcher = (HierarchyShaderSwitcher)target;

        serializedObject.Update();

        EditorGUILayout.PropertyField(modelHierarchyProperty, new GUIContent("Model_Hierarchy"));
        EditorGUILayout.PropertyField(switchMaterialProperty, new GUIContent("Switch Material"));

        GUILayout.Space(8f);

        Color previousBackgroundColor = GUI.backgroundColor;
        GUI.backgroundColor = new Color(0.55f, 0.8f, 0.55f);

        if (GUILayout.Button("Switch Material"))
        {
            SwitchHierarchyMaterials(hierarchyShaderSwitcher);
        }

        GUI.backgroundColor = previousBackgroundColor;

        GUILayout.Space(8f);

        GUI.backgroundColor = new Color(0.9f, 0.5f, 0.5f);

        if (GUILayout.Button("Self Destruct"))
        {
            SelfDestruct(hierarchyShaderSwitcher);
        }

        GUI.backgroundColor = previousBackgroundColor;

        serializedObject.ApplyModifiedProperties();
    }

    private static void SwitchHierarchyMaterials(HierarchyShaderSwitcher hierarchyShaderSwitcher)
    {
        if (hierarchyShaderSwitcher.modelHierarchy == null || hierarchyShaderSwitcher.switchMaterial == null)
        {
            return;
        }

        List<Renderer> targetRenderers = hierarchyShaderSwitcher.GetTargetRenderers();

        foreach (Renderer targetRenderer in targetRenderers)
        {
            if (targetRenderer == null)
            {
                continue;
            }

            Undo.RecordObject(targetRenderer, "Switch Hierarchy Materials");

            Material[] switchedMaterials = new Material[targetRenderer.sharedMaterials.Length];

            for (int i = 0; i < switchedMaterials.Length; i++)
            {
                switchedMaterials[i] = hierarchyShaderSwitcher.switchMaterial;
            }

            targetRenderer.sharedMaterials = switchedMaterials;
            EditorUtility.SetDirty(targetRenderer);
        }
    }

    private void SelfDestruct(HierarchyShaderSwitcher hierarchyShaderSwitcher)
    {
        if (!EditorUtility.DisplayDialog(
            "Hierarchy Shader Switcher",
            "This will remove the component from the selected object and delete the tool scripts from the project.",
            "Delete",
            "Cancel"))
        {
            return;
        }

        string runtimeScriptPath = AssetDatabase.GetAssetPath(MonoScript.FromMonoBehaviour(hierarchyShaderSwitcher));
        string editorScriptPath = AssetDatabase.GetAssetPath(MonoScript.FromScriptableObject(this));
        string editorFolderPath = Path.GetDirectoryName(editorScriptPath)?.Replace("\\", "/");

        Undo.DestroyObjectImmediate(hierarchyShaderSwitcher);

        if (!string.IsNullOrEmpty(runtimeScriptPath))
        {
            AssetDatabase.DeleteAsset(runtimeScriptPath);
        }

        if (!string.IsNullOrEmpty(editorScriptPath))
        {
            AssetDatabase.DeleteAsset(editorScriptPath);
        }

        if (!string.IsNullOrEmpty(editorFolderPath) && AssetDatabase.IsValidFolder(editorFolderPath))
        {
            string[] remainingAssets = AssetDatabase.FindAssets(string.Empty, new[] { editorFolderPath });

            if (remainingAssets.Length == 0)
            {
                AssetDatabase.DeleteAsset(editorFolderPath);
            }
        }

        AssetDatabase.Refresh();
    }
}
