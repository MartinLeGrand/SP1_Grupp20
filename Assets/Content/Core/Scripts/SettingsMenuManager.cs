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
    private List<Resolution> selectedResolutionList = new List<Resolution>();

    private void Start()
    {
        isFullScreen = true;
        allResolution = Screen.resolutions;

        List<string> resolutionStringList = new List<string>();
        string newRes;
        // puts all the resolutions the monitor supports into a list
        foreach (Resolution res in allResolution)
        {   
            // only writes out the width and height of the resolution and not with the refresh rate
            // good to do this as it normally shows a number like 119.997 hz which is uneccesarry information.
            newRes = res.width.ToString() + " x " + res.height.ToString();
            if (!resolutionStringList.Contains(newRes))
            {
                resolutionStringList.Add(newRes);
                selectedResolutionList.Add(res);
            }
        }
        // puts all the options in the dropdown menu
        ResDropDown.AddOptions(resolutionStringList);
        
    }

    public void ChangeResolution()
    {
        selectedResolution = ResDropDown.value;
        Screen.SetResolution(selectedResolutionList[selectedResolution].width, selectedResolutionList[selectedResolution].height, isFullScreen);
    }

    public void ChangeFullScreen()
    {
        isFullScreen = FullScreenToggle.isOn;
        Screen.SetResolution(selectedResolutionList[selectedResolution].width, selectedResolutionList[selectedResolution].height, isFullScreen);
    }
    
}
