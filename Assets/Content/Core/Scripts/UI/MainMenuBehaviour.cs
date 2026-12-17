using System;
using UnityEngine;

public class MainMenuBehaviour : MonoBehaviour
{
    [SerializeField] private Canvas mainMenuCanvas;
    
    private GameStateManager _gameStateManager;
    private CameraManager _cameraManager;
    private DiceManager _diceManager;
    private TutorialManager _tutorialManager;

    private bool _doTutorial = true;

    private void Awake()
    {
        _gameStateManager = FindFirstObjectByType<GameStateManager>();
        _cameraManager = FindFirstObjectByType<CameraManager>();
        _tutorialManager = FindFirstObjectByType<TutorialManager>();
        
        _cameraManager.ReportCamSwitchBlock(CameraManager.BlockCameraMovement.Menu);
    }

    public void SetTutorialBool(bool value)
    {
        _doTutorial = value;
    }

    public void StartGame()
    {
        _tutorialManager.WelcomePlayer(_doTutorial);
        mainMenuCanvas.gameObject.SetActive(false);
        _cameraManager.ReportCamSwitchUnblock(CameraManager.BlockCameraMovement.Menu);
        _gameStateManager.SetPhase(_doTutorial ? GameStateManager.GamePhase.Tutorial : GameStateManager.GamePhase.Game);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
