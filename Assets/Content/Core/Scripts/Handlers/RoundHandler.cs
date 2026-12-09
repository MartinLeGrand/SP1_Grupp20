using UnityEngine;

public class RoundHandler : MonoBehaviour
{
   public void SetGamePhase(int state)
   {
      RoundManager.Instance.SetGamePhase(state);
   }
   
}
