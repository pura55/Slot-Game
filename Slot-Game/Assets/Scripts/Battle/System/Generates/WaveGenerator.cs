using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// ウェーブジェネレーター
/// 
/// ウェーブ生成を行います
/// </summary>
public class WaveGenerator : MonoBehaviour
{
    #region Config
    [SerializeField] private Stage_DataAccessor dataAccessor;
    
    [SerializeField] private GameObject wave; // ウェーブ
    [SerializeField] private float waveDistance = 2f; // ウェーブ間の距離
    [SerializeField] private Vector3 firstGeneratePosition = new Vector3(10,0,0);
    #endregion

    #region State
    private Vector3 generatePosition = new Vector3(0f,0f,0f);
    private const string fixedWaveName = "wave"; // ウェーブの名前
    private string currentWaveName = fixedWaveName; // 現在のウェーブ名
    #endregion

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GenerateWaves();
    }

    /// @brief 1ウェーブを生成します
    private void GenerateWaves()
    {
        generatePosition = firstGeneratePosition;

        Vector3 generateDistance = new Vector3(waveDistance, 0f, 0f);

        //foreach(GameObject wave in waves)
        //{
        //    GameObject generatedWave = Instantiate(wave, generatePosition, Quaternion.identity, transform);
        //    WaveManager waveManager = generatedWave.GetComponent<WaveManager>();
        //    //waveManager.Buttle = battleManager;
        //    generatePosition += generateDistance;
        //}

        for(int i = 0; i < dataAccessor.WaveCount; i++)
        {
            GameObject generatedWave = Instantiate(wave, generatePosition, Quaternion.identity, transform);
            WaveManager waveManager = generatedWave.GetComponent<WaveManager>();

            int waveFirstEnemy = 0;
            int waveSecondEnemy = 0;

            currentWaveName = fixedWaveName + $"{i + 1}";

            dataAccessor.TryGetStage(currentWaveName, out waveFirstEnemy);

            waveManager.SetWaveEnemy(waveFirstEnemy, waveSecondEnemy);

            generatePosition += generateDistance;
        }
    }
}
