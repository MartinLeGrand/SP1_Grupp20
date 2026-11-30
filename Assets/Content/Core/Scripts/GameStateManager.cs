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
        SetGamePhase(GamePhase.Game);
    }

    public void SetPhase(GamePhase gamePhase)
    {
        SetGamePhase(gamePhase);
    }

    private void SetGamePhase(GamePhase gamePhase)
    {
        if (gamePhase == _gamePhase) return;
        
        GamePhase prevGamePhase = _gamePhase;
        _gamePhase = gamePhase;

        switch (gamePhase)
        {
            case GamePhase.Game:
                _roundManager.SetPhase(RoundManager.RoundPhase.Start);
                break;
            case GamePhase.Shop:
                SetGamePhase(GamePhase.Game); //its send back to phase game as there is no shop right now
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
