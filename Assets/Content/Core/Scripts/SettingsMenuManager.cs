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

    private Resolution[] allResolution;
    private bool isFullScreen;
    private int selectedResolution;

    private void Start()
    {
        isFullScreen = true;
        allResolution = Screen.resolutions;

        List<string> resolutionStringList = new List<string>();
        // puts all the resolutions the monitor supports into a list
        foreach (Resolution res in allResolution)
        {
            resolutionStringList.Add(res.ToString());
        }
        // puts all the options in the dropdown menu
        ResDropDown.AddOptions(resolutionStringList);
        
    }
}
