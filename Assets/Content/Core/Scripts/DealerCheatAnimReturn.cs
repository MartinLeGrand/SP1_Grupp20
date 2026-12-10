using System.Collections;
using UnityEngine;

public class DealerCheatAnimReturn : MonoBehaviour
{
    private bool _animationDone = false;

    public IEnumerator ReactToCheat()
    {
        _animationDone = false;
        AnimationManager.Instance.SetTriggerAnimationState("Cheated");
        yield return new WaitUntil(() => _animationDone);
    }
    
    public void CheatAnimationDone() => _animationDone = true;
}
