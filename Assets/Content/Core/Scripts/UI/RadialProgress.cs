using System;
using UnityEngine;
using UnityEngine.UIElements;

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
