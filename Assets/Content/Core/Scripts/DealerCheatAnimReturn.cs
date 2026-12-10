using System;
using System.Collections;
using UnityEngine;

public class DealerCheatAnimReturn : MonoBehaviour
{
    public static DealerCheatAnimReturn Instance;
    
    private bool _animationDone = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject); // makes sure only once instance exists
    }

    public IEnumerator ReactToCheat()
    {
        _animationDone = false;
        AnimationManager.Instance.SetBoolAnimationState("Cheated", true);
        yield return new WaitUntil(() => _animationDone);
    }
    
    public void CheatAnimationDone() => _animationDone = true;
}
