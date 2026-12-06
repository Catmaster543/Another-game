using UnityEngine;
using UnityEngine.SceneManagement;

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance;

    public StoryManager storyManager;
    public UIManager uiManager;

    public CurrentGameState currentGameState;

    #region Reference center
    //public int gameIndex = 0;
    public bool disableInvisBarier = false;
    public bool openRoomDoor = false;
    #endregion

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void Switch()
    {
        Debug.Log("Switching the world.. - Game state manager");
        if (currentGameState == CurrentGameState.MainWorld)
        {
            SwitchToConsoleWorld();
        }
        else
        {
            SwitchToMainWorld();
        }
    }

    public void SwitchToConsoleWorld()
    {
        SceneManager.LoadScene("ConsoleWorld", LoadSceneMode.Single);
        currentGameState = CurrentGameState.ConsoleWorld;
        storyManager.ReBindReferences();
    }

    public void SwitchToMainWorld()
    {
        SceneManager.LoadScene("Game", LoadSceneMode.Single);
        currentGameState = CurrentGameState.MainWorld;
        storyManager.ReBindReferences();
    }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public enum CurrentGameState
    {
        MainWorld,
        ConsoleWorld
    }
}
