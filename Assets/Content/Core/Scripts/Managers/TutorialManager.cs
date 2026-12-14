using System;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    
    [SerializeField] ToggleVisibility _bagVisibility;
    [SerializeField] ToggleVisibility _paperVisibility;
    [SerializeField] ToggleVisibility _submitVisibility;


    private GameStateManager _gameStateManager;
    
    private void Awake()
    {
        _gameStateManager = FindAnyObjectByType<GameStateManager>();
    }

    public void ShowBag(bool show)
    {
        _bagVisibility.SetVisibility(show);
    }

    public void ShowPaper(bool show)
    {
        _paperVisibility.SetVisibility(show);
    }

    public void ShowSubmit(bool show)
    {
        _submitVisibility.SetVisibility(show);
    }

    public void MultipleDiceHeld()
    {
        _bagVisibility.SetVisibility(true);
    }

    public void LeaveTutorial()
    {
        _gameStateManager.SetPhase(GameStateManager.GamePhase.Game);
    }
}
