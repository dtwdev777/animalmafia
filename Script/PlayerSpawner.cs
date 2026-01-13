using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI; // Обязательно для работы с Image
using TMPro;

public class PlayerSpawner : MonoBehaviour
{
    public GameObject playerPrefab; 
    public Transform container;     
    public List<GameObject> spawnedPlayers = new List<GameObject>();
    public TMP_Text LentaText;
   
// Добавляем параметр savedIndex, по умолчанию он равен -1 (никто не спасен)
public void KillRandomPlayer(List<string> roles, string lang, int savedIndex = -1)
{
    Debug.Log($"KillRandomPlayer запущен. Целей доступно: {spawnedPlayers.Count}");
    LentaText.text = "";
    List<int> eligibleTargets = new List<int>();

    for (int i = 0; i < spawnedPlayers.Count; i++)
    {
        if (spawnedPlayers[i] != null && spawnedPlayers[i].activeSelf && roles[i] != "mafia") 
        {
            eligibleTargets.Add(i);
        }
    }

    if (eligibleTargets.Count > 0)
    {
        int randomIndex = eligibleTargets[Random.Range(0, eligibleTargets.Count)];

        // ПРОВЕРКА ДОКТОРА:
        if (randomIndex == savedIndex)
        {
            string savedMsg = Translator.GetText("doctor_saved", lang);
            LentaText.text = savedMsg;
            VoiceManager.Instance.Speak(savedMsg, "narrator", lang);
            return;
        }
        
        TMPro.TMP_Text playerText = spawnedPlayers[randomIndex].GetComponentInChildren<TMPro.TMP_Text>();
        string playerNum = (playerText != null) ? playerText.text : (randomIndex + 1).ToString();

        spawnedPlayers[randomIndex].SetActive(false);

        Debug.Log($"Игрок {playerNum} убит мафией.");
        // --- ЛОКАЛИЗАЦИЯ УБИЙСТВА ---
        string killMsg = Translator.GetText("mafia_kill", lang, playerNum);
        
        LentaText.text = killMsg;
        // Озвучиваем голосом мафии (низким)
        VoiceManager.Instance.Speak(killMsg, "mafia", lang);
    }
}

public void Reset()
  {
    LentaText.text = "";
    foreach (GameObject p in spawnedPlayers) {
        Destroy(p); // Удаляем физические объекты игроков с прошлого раунда
    }
    spawnedPlayers.Clear();
  }


 public void SpawnPlayers(List<PlayerData> playerNames, List<string> roles, List<Sprite> playerSprites)
{
    // 1. Очистка старых объектов
    foreach (Transform child in container) Destroy(child.gameObject);
    spawnedPlayers.Clear();

    // 2. Подготовка рандомных спрайтов
    List<Sprite> randomSprites = new List<Sprite>(playerSprites);
    for (int i = 0; i < randomSprites.Count; i++)
    {
        Sprite temp = randomSprites[i];
        int randomIndex = Random.Range(i, randomSprites.Count);
        randomSprites[i] = randomSprites[randomIndex];
        randomSprites[randomIndex] = temp;
    }

    // 3. Цикл создания игроков
    for (int i = 0; i < playerNames.Count; i++)
    {
        GameObject newPlayer = Instantiate(playerPrefab, container);
        spawnedPlayers.Add(newPlayer);

        // Настройка позиции (UI)
        RectTransform rt = newPlayer.GetComponent<RectTransform>();
        if (rt != null)
        {
            rt.localPosition = Vector3.zero;
            rt.localScale = Vector3.one;
            rt.localRotation = Quaternion.identity;
        }

        // Установка иконки
        Image iconImage = newPlayer.GetComponentInChildren<Image>();
        if (iconImage != null && i < randomSprites.Count)
        {
            iconImage.sprite = randomSprites[i];
        }

        // --- РАСПРЕДЕЛЕНИЕ ТЕКСТА ---
        
        // Устанавливаем НОМЕР игрока (ищем объект NumberText в префабе)
        Transform numTransform = newPlayer.transform.Find("NumberText");
        if (numTransform != null)
        {
            numTransform.GetComponent<TMP_Text>().text = (i + 1).ToString();
        }

        // Устанавливаем НИКНЕЙМ игрока (ищем объект NameText в префабе)
        Transform nameTransform = newPlayer.transform.Find("NameText");
        if (nameTransform != null)
        {
            nameTransform.GetComponent<TMP_Text>().text = playerNames[i].name;
        }
    }
}
}