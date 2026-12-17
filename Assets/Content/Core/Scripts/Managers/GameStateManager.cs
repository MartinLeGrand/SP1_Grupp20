using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.Events;

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance;
    
    public enum GamePhase
    {
        None,
        Tutorial,
        Shop,
        Game,
        Dialogue,
        Menu,
        Win,
        Lose
    }
    
    private RoundManager _roundManager;
    private ShopManager _shopManager;
    private MusicManager _musicManager;
    private TutorialManager _tutorialManager;
    private DiceManager _diceManager;
    
    
    private PaperUI _paperUI;
    [SerializeField] private LoseUI loseUI;
    
    private GamePhase _gamePhase = GamePhase.None;
    
    // ReadOnly GamePhase for reading outside of this script
    public GamePhase Phase => _gamePhase;

    void Awake()
    {   
        if (Instance == null) Instance = this;
        else Destroy(gameObject); // makes sure only once instance exists
        
        _roundManager = FindFirstObjectByType<RoundManager>();
        _shopManager = FindFirstObjectByType<ShopManager>();
        _musicManager = FindFirstObjectByType<MusicManager>();
        _tutorialManager = FindFirstObjectByType<TutorialManager>();
        _diceManager = FindFirstObjectByType<DiceManager>();
        
        _paperUI = FindFirstObjectByType<PaperUI>();
    }

    private void Start()
    {
        SetPhase(GamePhase.Menu);
    }

    public void SetPhase(GamePhase gamePhase)
    {
        SetGamePhase(gamePhase);
    }

    public void DebugSetGamePhase(int state)
    {
        switch (state)
        {
            case 0:
                SetPhase(GamePhase.Game);
                break;
            case 1:
                SetPhase(GamePhase.Shop);
                break;
            case 2:
                SetPhase(GamePhase.Dialogue);
                break;
            case 3:
                SetPhase(GamePhase.Lose);
                break;
        }
        
    }

    private void SetGamePhase(GamePhase gamePhase)
    {
        if (gamePhase == _gamePhase) return;
        Debug.Log($"SetGamePhase {gamePhase}");
        GamePhase prevGamePhase = _gamePhase;
        _gamePhase = gamePhase;

        switch (gamePhase)
        {
            case GamePhase.Game:
                _roundManager.SetPhase(RoundManager.RoundPhase.Start);
                _musicManager.SetState(MusicManager.MusicState.Game);
                _paperUI.SetPaperState(PaperUI.PaperState.Game);
                _diceManager.ReturnAllDiceToBag();
                if (_tutorialManager.DoTutorial && _tutorialManager.TutorialPhase < 1)
                {
                    _tutorialManager.TutorialPhase++;
                    _tutorialManager.ShowBag(true);
                    _tutorialManager.ShowPaper(true);
                    _tutorialManager.ShowSubmit(true);
                    _tutorialManager.GameTutorial();
                    break;
                }

                if (_tutorialManager.DoTutorial && _tutorialManager.TutorialPhase >= 1 &&
                    !_tutorialManager.PlateTutorialDone)
                {
                    _tutorialManager.TutorialPhase++;
                    _tutorialManager.ShowBag(true);
                    _tutorialManager.ShowPaper(true);
                    _tutorialManager.ShowSubmit(true);
                    _tutorialManager.PlateTutorial();
                }
                _tutorialManager.ShowBag(true);
                _tutorialManager.ShowPaper(true);
                _tutorialManager.ShowSubmit(true);
                _tutorialManager.ShowPlate(true);
                break;
            case GamePhase.Tutorial:
                _musicManager.SetState(MusicManager.MusicState.Menu);
                _paperUI.SetPaperState(PaperUI.PaperState.Empty);
                _tutorialManager.ShowBag(false);
                _tutorialManager.ShowPaper(false);
                _tutorialManager.ShowSubmit(false);
                _tutorialManager.ShowPlate(false);
                break;
            case GamePhase.Shop:
                _musicManager.SetState(MusicManager.MusicState.Shop);
                _paperUI.SetPaperState(PaperUI.PaperState.Shop);
                _tutorialManager.ShowBag(true);
                _tutorialManager.ShowPaper(true);
                _tutorialManager.ShowSubmit(true);
                _tutorialManager.ShowPlate(false);
                AnimationManager.Instance.SetTriggerAnimationState("Shop");
                _shopManager.EnterShop();
                //DialogueManager.Instance.SwitchDialogueData("--- Shop ---");
                //DialogueManager.Instance.SetDialogueType(0);
                break;
            case GamePhase.Dialogue:
                AnimationManager.Instance.SetTriggerAnimationState("Dialog");
                _musicManager.SetState(MusicManager.MusicState.Dialogue);
                _paperUI.SetPaperState(PaperUI.PaperState.Empty);
                _tutorialManager.ShowBag(true);
                _tutorialManager.ShowPaper(true);
                _tutorialManager.ShowSubmit(false);
                _tutorialManager.ShowPlate(false);
                CameraManager.Instance.SetLookDirection(CameraManager.ELookDirection.Up, true);
                CameraManager.Instance.ReportCamSwitchBlock(CameraManager.BlockCameraMovement.Dealer);
                DialogueManager.Instance.SwitchDialogueData("--- Dealer ---");
                DialogueManager.Instance.SetDialogueType(0);
                break;
            case GamePhase.Menu:
                _musicManager.SetState(MusicManager.MusicState.Menu);
                _paperUI.SetPaperState(PaperUI.PaperState.Empty);
                _tutorialManager.ShowBag(false);
                _tutorialManager.ShowPaper(false);
                _tutorialManager.ShowSubmit(false);
                _tutorialManager.ShowPlate(false);
                break;
            case GamePhase.Win:
                _musicManager.SetState(MusicManager.MusicState.None);
                _paperUI.SetPaperState(PaperUI.PaperState.Empty);
                break;
            case GamePhase.Lose:
                _musicManager.SetState(MusicManager.MusicState.None);
                _paperUI.SetPaperState(PaperUI.PaperState.Empty);
                loseUI.gameObject.SetActive(true);
                break;
        }
    }
}
