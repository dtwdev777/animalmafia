using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Эти классы остаются СНАРУЖИ основного класса, но в том же файле


[System.Serializable]
public class SaveData
{
    public List<PlayerData> allPlayers = new List<PlayerData>();
}

// ОСНОВНОЙ КЛАСС
public class SaveSystem : MonoBehaviour
{
    private string filePath;
    public SaveData data = new SaveData();

  private void Awake()
{
    // Application.dataPath указывает на папку Assets внутри вашего проекта
    filePath = Path.Combine(Application.dataPath, "players_stats.json");
    
    Debug.Log("Путь к базе данных: " + filePath);
    LoadGame();
}

void Update()
{
    // Если нажмешь клавишу L (Load/Log) в игре
    if (Input.GetKeyDown(KeyCode.L))
    {
        Debug.Log("Проверка пути: " + filePath);
    }

    // Если нажмешь клавишу S (Save) в игре
    if (Input.GetKeyDown(KeyCode.S))
    {
        AddWin("TestPlayer", "https://test.url");
        Debug.Log("Тестовый игрок добавлен и файл должен быть создан!");
    }
}
    public void SaveGame()
    {
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(filePath, json);
        // Эта команда заставляет Unity обновить окно Project и показать новый файл
    #if UNITY_EDITOR
    UnityEditor.AssetDatabase.Refresh();
    #endif
    }

    public void LoadGame()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            data = JsonUtility.FromJson<SaveData>(json);
        }
    }

    // Этот метод вы вызываете, когда кто-то победил
    public void AddWin(string nick, string avatarUrl = "")
{
    // Ищем игрока в загруженном списке по имени
    PlayerData player = data.allPlayers.Find(p => p.name == nick);

    if (player != null) 
    {
        // Если нашли — просто увеличиваем счетчик
        player.winsCount++;
        
        // Если пришла новая ссылка на аватар, обновляем её
        if (!string.IsNullOrEmpty(avatarUrl)) {
            player.avatarUrl = avatarUrl;
        }
    } 
    else 
    {
        // Если не нашли — создаем нового через ваш конструктор
        // Передаем: имя, ссылку на аватар (если есть) и 1 победу
        data.allPlayers.Add(new PlayerData(nick, avatarUrl, 1));
    }

    // Сохраняем обновленный список в JSON файл
    SaveGame();
}
}