using System;
using Unity.VisualScripting;
using UnityEngine;

public class GameStateManager : MonoBehaviour
{
    public enum GamePhase
    {
        None,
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
    
    private PaperUI _paperUI;
    
    private GamePhase _gamePhase = GamePhase.None;
    
    // ReadOnly GamePhase for reading outside of this script
    public GamePhase Phase => _gamePhase;

    void Awake()
    {
        _roundManager = FindFirstObjectByType<RoundManager>();
        _shopManager = FindFirstObjectByType<ShopManager>();
        _musicManager = FindFirstObjectByType<MusicManager>();
        
        _paperUI = FindFirstObjectByType<PaperUI>();
    }

    private void Start()
    {
        SetPhase(GamePhase.Game);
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
                break;
            case GamePhase.Shop:
                _musicManager.SetState(MusicManager.MusicState.Shop);
                _paperUI.SetPaperState(PaperUI.PaperState.Shop);
                _shopManager.EnterShop();
                break;
            case GamePhase.Dialogue:
                _musicManager.SetState(MusicManager.MusicState.Dialogue);
                _paperUI.SetPaperState(PaperUI.PaperState.Empty);
                break;
            case GamePhase.Menu:
                _paperUI.SetPaperState(PaperUI.PaperState.Empty);
                _musicManager.SetState(MusicManager.MusicState.Menu);
                break;
            case GamePhase.Win:
                _paperUI.SetPaperState(PaperUI.PaperState.Empty);
                _musicManager.SetState(MusicManager.MusicState.None);
                break;
            case GamePhase.Lose:
                _paperUI.SetPaperState(PaperUI.PaperState.Empty);
                _musicManager.SetState(MusicManager.MusicState.None);
                break;
        }
    }
}
