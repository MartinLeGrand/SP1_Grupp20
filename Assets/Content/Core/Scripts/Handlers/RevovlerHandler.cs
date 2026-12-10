using UnityEngine;

public class RevovlerHandler : MonoBehaviour
{
    private RevolverSystem _revovlerSystem;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _revovlerSystem = FindFirstObjectByType<RevolverSystem>();
    }
    public void GetShotResult()
    {
        _revovlerSystem.GetShotResult();
    }

    public void ShootBlank()
    {
        _revovlerSystem.Shoot(false);
    }

    public void ShootShot()
    {
        _revovlerSystem.Shoot(true);
    }

    public void Load()
    {
        _revovlerSystem.LoadRevolver();
    }
}
