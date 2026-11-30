using UnityEngine;

public class GameStateManager : MonoBehaviour
{
    public enum GamePhase
    {
        Game,
        Shop,
        Dialogue,
        Menu,
        Win,
        Lose
    }
    
    private GamePhase _gamePhase;
    
    // ReadOnly GamePhase for reading outside of this script
    public GamePhase Phase => _gamePhase;


    private void SetGamePhase(GamePhase gamePhase)
    {
        if (gamePhase == _gamePhase) return;
        
        GamePhase prevGamePhase = _gamePhase;
        _gamePhase = gamePhase;

        switch (gamePhase)
        {
            case GamePhase.Game:
                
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
