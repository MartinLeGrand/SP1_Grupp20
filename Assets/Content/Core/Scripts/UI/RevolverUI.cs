using UnityEngine;
using UnityEngine.UI;

public class RevolverUI : MonoBehaviour
{
    [SerializeField] private Sprite[] revolverSprites;
    [SerializeField] private Image revolverImage;

    public void SetRevolverSprite(int bulletsInRevolver)
    {
        revolverImage.sprite = revolverSprites[bulletsInRevolver];
    }
}
