using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Junior Programmer — Unit 7 (Manage Scene Flow and Data).
/// Scene-flow helpers (load next scene / restart) plus best-score persistence
/// with a JSON save file — the capstone pattern from the pathway.
/// </summary>
public class MainManager : MonoBehaviour
{
    public static MainManager Instance;

    [Serializable]
    public class SaveData
    {
        public string playerName;
        public int bestScore;
    }

    public SaveData data = new SaveData();
    private string SavePath => Path.Combine(Application.persistentDataPath, "savefile.json");

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadSave();
    }

    public void StartNewGame() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    public void RestartLevel() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

    public void SaveBestScore(string playerName, int score)
    {
        if (score <= data.bestScore) return;
        data.playerName = playerName;
        data.bestScore = score;
        File.WriteAllText(SavePath, JsonUtility.ToJson(data));
    }

    public void LoadSave()
    {
        if (File.Exists(SavePath))
            data = JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath));
    }
}
