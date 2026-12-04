using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{   
    [SerializeField] private List<Entity> criticalEntities;
    [SerializeField] private WaveSpawner spawner;

    [SerializeField] private float endDelay = 4f;
    private bool gameEnded;
    private void HandleLoseGame(Entity e)
    {
        if (gameEnded) return;
        spawner.StopWaves();
        gameEnded = true;
        Invoke(nameof(LoadLoseScene), endDelay);//Invocamos la pantalla de perdido con un delay
    }

    void OnEnable()
    {   
        EnableCriticalEntities();

        if(spawner==null)return;
        spawner.WavesCompleted+=LoadWinScene;
    }

    void EnableCriticalEntities()
    {   
        if(criticalEntities==null||criticalEntities.Count<=0)return;

        foreach(Entity e in criticalEntities)
        {
            e.Died+=HandleLoseGame;
        }
    }

    void OnDisable()
    {   
        DisableCriticalEntities();
        if(spawner!=null)spawner.WavesCompleted-=LoadWinScene;
    }
    void DisableCriticalEntities()
    {   
        if(criticalEntities==null||criticalEntities.Count<=0)return;

        foreach(Entity e in criticalEntities)
        {
            e.Died-=HandleLoseGame;
        }
    }


    public void LoadWinScene()
    {
        SceneManager.LoadScene("WinScene");
    }
    public void LoadLoseScene()
    {
        SceneManager.LoadScene("LoseScene");   
    }

    public void LoadMainScene()
    {
     SceneManager.LoadScene("Level01");   
    }

    public void LoadMenuScene()
    {
        SceneManager.LoadScene("MenuScene");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void StartNewGame()
    {
        GameSession.Instance.Wallet.Reset();
        SceneManager.LoadScene("Level01");   // el nombre de tu escena de juego
    }
    
}
