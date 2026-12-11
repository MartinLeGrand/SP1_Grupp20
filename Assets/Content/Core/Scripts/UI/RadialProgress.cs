using System;
using UnityEngine;

public class RadialProgress : MonoBehaviour
{
    private UnityEngine.UI.Image radialImage;

    private void Awake()
    {
        radialImage = GetComponent<UnityEngine.UI.Image>();
        SetRadialFill(0);
    }

    public void SetRadialFill(float fill)
    {
        radialImage.fillAmount = fill;
    }
}
