using System;
using Unity.VisualScripting;
using UnityEngine;

public class GameStateManager : MonoBehaviour
{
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
    
    private PaperUI _paperUI;
    private LoseUI _loseUI;
    
    private GamePhase _gamePhase = GamePhase.None;
    
    // ReadOnly GamePhase for reading outside of this script
    public GamePhase Phase => _gamePhase;

    void Awake()
    {
        _roundManager = FindFirstObjectByType<RoundManager>();
        _shopManager = FindFirstObjectByType<ShopManager>();
        _musicManager = FindFirstObjectByType<MusicManager>();
        _tutorialManager = FindFirstObjectByType<TutorialManager>();
        
        _paperUI = FindFirstObjectByType<PaperUI>();
        _loseUI = FindFirstObjectByType<LoseUI>();
    }

    private void Start()
    {
        SetPhase(GamePhase.Tutorial);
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
                _tutorialManager.ShowBag(true);
                _tutorialManager.ShowPaper(true);
                break;
            case GamePhase.Tutorial:
                _musicManager.SetState(MusicManager.MusicState.Menu);
                _paperUI.SetPaperState(PaperUI.PaperState.Empty);
                _tutorialManager.ShowBag(false);
                _tutorialManager.ShowPaper(false);
                break;
            case GamePhase.Shop:
                _musicManager.SetState(MusicManager.MusicState.Shop);
                _paperUI.SetPaperState(PaperUI.PaperState.Shop);
                _tutorialManager.ShowBag(true);
                _tutorialManager.ShowPaper(true);
                AnimationManager.Instance.SetTriggerAnimationState("Shop");
                _shopManager.EnterShop();
                break;
            case GamePhase.Dialogue:
                _musicManager.SetState(MusicManager.MusicState.Dialogue);
                _paperUI.SetPaperState(PaperUI.PaperState.Empty);
                _tutorialManager.ShowBag(false);
                _tutorialManager.ShowPaper(false);
                break;
            case GamePhase.Menu:
                _musicManager.SetState(MusicManager.MusicState.Menu);
                _paperUI.SetPaperState(PaperUI.PaperState.Empty);
                _tutorialManager.ShowBag(false);
                _tutorialManager.ShowPaper(false);
                
                break;
            case GamePhase.Win:
                _musicManager.SetState(MusicManager.MusicState.None);
                _paperUI.SetPaperState(PaperUI.PaperState.Empty);
                break;
            case GamePhase.Lose:
                _musicManager.SetState(MusicManager.MusicState.None);
                _paperUI.SetPaperState(PaperUI.PaperState.Empty);
                _loseUI.gameObject.SetActive(true);
                break;
        }
    }
}
