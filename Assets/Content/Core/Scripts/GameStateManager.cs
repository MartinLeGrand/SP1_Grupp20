using Unity.VisualScripting;
using UnityEngine;

public class GameStateManager : MonoBehaviour
{
    public enum GamePhase
    {
        Shop,
        Game,
        Dialogue,
        Menu,
        Win,
        Lose
    }
    
    private RoundManager _roundManager;
    private GamePhase _gamePhase;
    
    // ReadOnly GamePhase for reading outside of this script
    public GamePhase Phase => _gamePhase;

    void Awake()
    {
        _roundManager = FindFirstObjectByType<RoundManager>();
        
    }

    void Start()
    {
        SetGamePhase(GamePhase.Game);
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
                break;
            case GamePhase.Shop:
                break;
            case GamePhase.Dialogue:
                
                break;
            case GamePhase.Menu:
                
                break;
            case GamePhase.Win:
                
                break;
            case GamePhase.Lose:
                
                break;
        }
    }
}
