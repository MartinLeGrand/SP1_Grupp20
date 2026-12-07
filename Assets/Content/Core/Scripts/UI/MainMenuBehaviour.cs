using System;
using UnityEngine;

public class MainMenuBehaviour : MonoBehaviour
{
    [SerializeField] private Canvas mainMenuCanvas;
    
    private GameStateManager _gameStateManager;

    private void Awake()
    {
        _gameStateManager = FindFirstObjectByType<GameStateManager>();
    }


    public void StartGame(bool tutorial)
    {
        mainMenuCanvas.gameObject.SetActive(false);
        _gameStateManager.SetPhase(tutorial ? GameStateManager.GamePhase.Tutorial : GameStateManager.GamePhase.Game);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
