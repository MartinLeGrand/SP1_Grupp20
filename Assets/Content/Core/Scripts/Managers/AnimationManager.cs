using UnityEngine;

public class AnimationManager : MonoBehaviour
{
    public static AnimationManager Instance;
    [SerializeField]
    private Animator _animator;

    public bool GetBoolStatement(string name) => _animator.GetBool(name);
    
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject); // makes sure only once instance exists
    }

    public void SetBoolAnimationState(string name, bool state)
    {
        _animator.SetBool(name, state);
    }

    public void SetTriggerAnimationState(string name)
    {
        _animator.SetTrigger(name);
    }
}
