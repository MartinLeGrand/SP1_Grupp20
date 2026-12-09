using UnityEngine;

public class RoundHandler : MonoBehaviour
{
   public void SetGamePhase(int state)
   {
      RoundManager.Instance.SetGamePhase(state);
      if (state == 0)
      {
         AnimationManager.Instance.SetBoolAnimationState("SecondTime", true);
      }
   }
   
}
