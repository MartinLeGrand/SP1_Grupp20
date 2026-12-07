using UnityEngine;

public class ShopDieUI : MonoBehaviour
{
    [SerializeField] private GameObject checkMark;

    public void BuyDie(bool buy)
    {
        checkMark.SetActive(buy);
    }
}
