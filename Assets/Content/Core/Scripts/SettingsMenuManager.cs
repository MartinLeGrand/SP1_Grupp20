using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsMenuManager : MonoBehaviour
{
    public TMP_Dropdown ResDropDown;
    public Toggle FullScreenToggle;

    private Resolution[] AllResolution;
    private bool IsFullScreen;
    private int SelectedResolution;

    private void Start()
    {
        IsFullScreen = true;
        AllResolution = Screen.resolutions;

        List<string> resolutionStringList = new List<string>();
        foreach (Resolution res in AllResolution)
        {
            resolutionStringList.Add(res.ToString());
        }
        
        ResDropDown.AddOptions(resolutionStringList);
        
    }
}
