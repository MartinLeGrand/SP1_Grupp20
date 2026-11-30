using UnityEngine;

public class TargetHandler : MonoBehaviour
{
    private TargetManager _targetManager;
    
    void Awake()
    {
        _targetManager = FindFirstObjectByType<TargetManager>();
    }

    public void AddToDiceTotal(int total)
    {
        _targetManager.SubmitDiceTotal(total);
    }

    public void GenerateTarget(int difficulty)
    {
        _targetManager.GenerateTarget(difficulty);
    }

    public void GetToSubmitState()
    {
        _targetManager.GetToSubmitState();
    }

    public void CompareDiceTotalToTarget()
    {
        _targetManager.CompareDiceTotalToTarget();
    }

}
