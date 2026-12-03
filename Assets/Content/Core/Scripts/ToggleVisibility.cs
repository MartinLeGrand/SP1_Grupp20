using UnityEngine;

public class ToggleVisibility : MonoBehaviour
{
    [SerializeField] MeshRenderer[] _meshRenderers;
    
    public bool isVisible;

    public void TOGGLEVISIBILITY()
    {
        SetVisibility(!isVisible);
    }
    
    public void SetVisibility(bool visible)
    {
        foreach (MeshRenderer meshRenderer in _meshRenderers)
        {
            meshRenderer.enabled = visible;
        }
        isVisible = visible;
    }
}
