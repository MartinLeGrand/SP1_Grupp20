using TMPro;
using UnityEngine;

public class PaperUI : MonoBehaviour
{
    public enum PaperState
    {
        Empty,
        Shop,
        Game
    }
    
    [SerializeField] private RevolverUI revolverUI;
    
    [SerializeField] private TextMeshProUGUI targetText;
    [SerializeField] private TextMeshProUGUI rollResultText;
    [SerializeField] private TextMeshProUGUI individualRolledText;


    private void SetTarget(string target)
    {
        
    }
    
    private void SetDiceScore(DiceManager.RollResult result)
    {
        
    }

    private void SetRevolverBullets(int bulletsInRevolver)
    {
        revolverUI.SetRevolverSprite(bulletsInRevolver);
    }
}
