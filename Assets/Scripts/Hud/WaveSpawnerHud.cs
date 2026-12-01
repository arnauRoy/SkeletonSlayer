using UnityEngine;
using TMPro;

public class WaveSpawnerHud : MonoBehaviour
{
     //----------------InfoWave----------------
    [SerializeField] private WaveSpawner waveSpawner;

    [SerializeField] private TMP_Text totalEnemiesText;
    [SerializeField] private TMP_Text actualWaveText;

    [SerializeField] private TMP_Text totalWavesText;

    void OnEnable()
    {
        //Eventos del spawner
        if(waveSpawner==null)return;

        waveSpawner.EnemiesAliveChanged+=UpdateEnemiesWave;
        waveSpawner.WaveStarted+=UpdateWaves;
    }
    void OnDisable()
    {
        if(waveSpawner==null)return;
        // darse de baja spawner
        waveSpawner.EnemiesAliveChanged-=UpdateEnemiesWave;
        waveSpawner.WaveStarted-=UpdateWaves;
    }

    private void UpdateEnemiesWave(int enemiesInWave)
    {   

        if(totalEnemiesText!=null)totalEnemiesText.text=enemiesInWave.ToString();

    }

    private void UpdateWaves(int actualWave,int maxWave)
    {
        if(actualWaveText!=null)actualWaveText.text=actualWave.ToString();
        if(totalWavesText!=null)totalWavesText.text=maxWave.ToString();
    }

}
