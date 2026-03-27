using UnityEngine;
using Unity.Collections;
using System.Collections.Generic;

public class HierarchyShaderSwitcher : MonoBehaviour
{
    public GameObject modelHierarchy;
    public Material switchMaterial;

    private void Start()
    {
    }

    private void Update()
    {
    }

    public List<Renderer> GetTargetRenderers()
    {
        List<Renderer> targetRenderers = new List<Renderer>();

        if (modelHierarchy == null)
        {
            return targetRenderers;
        }

        MeshRenderer[] meshRenderers = modelHierarchy.GetComponentsInChildren<MeshRenderer>(true);
        SkinnedMeshRenderer[] skinnedMeshRenderers = modelHierarchy.GetComponentsInChildren<SkinnedMeshRenderer>(true);

        targetRenderers.AddRange(meshRenderers);
        targetRenderers.AddRange(skinnedMeshRenderers);

        return targetRenderers;
    }
}
