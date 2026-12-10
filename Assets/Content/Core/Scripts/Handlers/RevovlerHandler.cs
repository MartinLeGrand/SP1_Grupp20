using UnityEngine;

public class RevovlerHandler : MonoBehaviour
{
    private RevolverSystem _revovlerSystem;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _revovlerSystem = FindFirstObjectByType<RevolverSystem>();
    }

    public void Shot()
    {
        _revovlerSystem.Shoot();
    }

    public void Load()
    {
        _revovlerSystem.LoadRevolver();
    }
}
