using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Networking; // Нужно для загрузки аватаров
using WebP;
using UnityEngine.Video;

[System.Serializable]
public class PlayerData
{
    public string name;
    public string avatarUrl;
   
    public int winsCount;
    [System.NonSerialized]
    public Texture2D avatarTexture; 

    public PlayerData(string name, string avatarUrl , int winCount=0)
    {
        this.name = name;
        this.avatarUrl = avatarUrl;
        this.winsCount = winCount;
    }
}

public class GameManager : MonoBehaviour
{
    public SaveSystem saveSystem;
    public PlayerSpawner spawner; 
    public GameTimer timer; 
    public List<Sprite> allAvatars;

    [Header("UI Panels")]
    public GameObject waitingPopup;    
    public TMP_Text counterText;     
    public GameObject tableBackground; 
    public TMP_Text WinnerTable;       
    public TMP_Text Votelenta;         

    [Header("Settings")]
    public Image backgroundImage;
    public VideoClip introVideo; // Сюда перетяни вступительный ролик
    public Sprite dayBackground, nightBackground; 
    public VideoPlayer backgroundVideoPlayer; // Ссылка на компонент VideoPlayer
    public VideoClip dayVideo, nightVideo;
    public float dayDuration = 60f, nightDuration = 60f; 
    public int minPlayers = 3, maxPlayers = 8;
    

    [Header("Lobby UI Settings")]
    public Transform namesContainer; 
    public GameObject namePrefab;    
    private List<GameObject> lobbyNameObjects = new List<GameObject>();
    private int roundCounter = 3;
    private string[] languages = { "ru", "lv", "en" };
    public List<PlayerData> joinedPlayers = new List<PlayerData>();
    private HashSet<string> playerNames = new HashSet<string>();
    private List<string> roles; 
    public bool gameStarted = false, isNight = false, isGameOver = false;
    private Dictionary<int, int> votes = new Dictionary<int, int>();
    
    private int savedPlayerIndex = -1; 
    private Coroutine restartCoroutine;

    void Start()
  {
     backgroundVideoPlayer.Prepare();
        ResetToLobby();
      //SetDayPhase();
     // SetNightPhase();
    
  }

 private string GetCurrentLang() 
{
    string[] langs = { "ru", "lv", "en" };
    // Если раунды начинаются с 1, используем (roundCounter - 1)
    return langs[Mathf.Max(0, roundCounter - 1) % langs.Length];
}

    public void AddPlayerFromLive(string playerName, string avatar) 
    {
        if (string.IsNullOrEmpty(playerName)) return;

        if (gameStarted) {
            Debug.LogWarning($"[Join System] {playerName}, игра уже идет.");
            return;
        }

        if (!playerNames.Contains(playerName)) {
            if (joinedPlayers.Count < maxPlayers) {
                // Ищем в базе данных сразу
        var savedStats = saveSystem.data.allPlayers.Find(s => s.name == playerName);
        int initialWins = (savedStats != null) ? savedStats.winsCount : 0;

        PlayerData newPlayer = new PlayerData(playerName, avatar, initialWins);
                joinedPlayers.Add(newPlayer);
                playerNames.Add(playerName);

                UpdateLobbyUI();
                 string lang = GetCurrentLang();
                    // Передаем ключ "welcome", текущий язык и имя игрока (подставится вместо {0})
                 string msg = Translator.GetText("welcome", lang, playerName);
                if (VoiceManager.Instance != null)
                   
                    VoiceManager.Instance.Speak(msg, "welcome" , lang);
            }
        }
    }

    public void ForceStartGame() 
    {
        if (!gameStarted && !isGameOver && joinedPlayers.Count >= minPlayers) 
        {
            StartGame();
        } 
    }

    void StartGame() {
        if (joinedPlayers.Count < minPlayers) {
            UpdateLobbyUI();
            return;
        }
        roundCounter++;
        gameStarted = true;
        isGameOver = false;
        spawner.Reset(); 
        // 1. Запускаем вступительное видео
    // 1. Настройка и запуск вступительного видео
    float waitTime = 0.1f;
    if (backgroundVideoPlayer != null && introVideo != null) {
        backgroundVideoPlayer.Stop();
        backgroundVideoPlayer.clip = introVideo;
        
        // ВАЖНО: Отключаем повтор ПЕРЕД игрой
        backgroundVideoPlayer.isLooping = false; 
        
        backgroundVideoPlayer.Play();
        waitTime = (float)introVideo.length;
    }

        if (VoiceManager.Instance) VoiceManager.Instance.ClearQueue();
        if (tableBackground) tableBackground.SetActive(false);
        if (waitingPopup) waitingPopup.SetActive(false);
        
        roles = AssignRoles(joinedPlayers.Count);
        
        // Передаем весь список объектов PlayerData в спавнер
        spawner.SpawnPlayers(joinedPlayers, roles, allAvatars);
        string lang = GetCurrentLang();
        string startMsg = Translator.GetText("start", lang);
        if (VoiceManager.Instance) {
            VoiceManager.Instance.Speak(startMsg, "mafia" ,lang);
        }
        
        if (PhraseManager.Instance) PhraseManager.Instance.ShowStartPhrase(GetCurrentLang());
        
       StartCoroutine(WaitAndStartPreparation((float)introVideo.length));
       
    }

    void Awake() {
    // Вместо определения языка системы, просто пишем:
   // roundCounter = 3;
}

IEnumerator WaitAndStartPreparation(float introDuration) {
    // Ждем, пока проиграет интро (например, 5-10 секунд)
    yield return new WaitForSeconds(introDuration);
    
    // Возвращаем зацикливание для игровых фонов
    backgroundVideoPlayer.isLooping = true;
    
    // Переходим к фазе подготовки (твоя корутина с отсчетом 20 сек)
    StartCoroutine(DelayedStartPhase(20f));
}

   IEnumerator DelayedStartPhase(float delay) {
    float timeLeft = delay;
    string lang = GetCurrentLang();

    while (timeLeft > 0) {
        // ПРОВЕРКА: Если игроков стало меньше минимума, отменяем старт
        if (joinedPlayers.Count < minPlayers) {
            string cancelMsg = Translator.GetText("waiting_for_players", lang); // Добавь такой ключ в транслятор
            Votelenta.text = $"<color=red>{cancelMsg}</color>";
            
            // Сбрасываем игру обратно в лобби
            ResetToLobby(); 
            yield break; // Выход из корутины
        }

        // Обновляем текст отсчета
        string msg = Translator.GetText("preparing", lang, Mathf.CeilToInt(timeLeft).ToString());
        Votelenta.text = $"<color=orange>{msg}</color>";
        
      

        yield return new WaitForSeconds(1f);
        timeLeft -= 1f;
    }

    SetDayPhase();
}

    // public void SetDayPhase() {
    //     if (isGameOver) return;
    //     isNight = false;
    //     if (backgroundImage) backgroundImage.sprite = dayBackground;
    //     if (PhraseManager.Instance) PhraseManager.Instance.ShowDayPhrase(GetCurrentLang());
    //     timer.StartTimer(dayDuration);
    //     string lang = GetCurrentLang();
    //     string startMsg = Translator.GetText("morning", lang);
    //     Votelenta.text = startMsg;
    // }
public void SetDayPhase() {
        if (isGameOver) return;
        isNight = false;
        
        // Внедряем видео дня
        if (backgroundVideoPlayer != null && dayVideo != null) {
            backgroundVideoPlayer.clip = dayVideo;
            backgroundVideoPlayer.isLooping = true;
            backgroundVideoPlayer.Play();
        }

        if (PhraseManager.Instance) PhraseManager.Instance.ShowDayPhrase(GetCurrentLang());
        timer.StartTimer(dayDuration);
        string lang = GetCurrentLang();
        string startMsg = Translator.GetText("morning", lang);
        Votelenta.text = startMsg;
    }
    // public void SetNightPhase() {
    //     if (isGameOver) return;
    //     isNight = true;
    //     if (backgroundImage) backgroundImage.sprite = nightBackground;
    //     if (PhraseManager.Instance) PhraseManager.Instance.ShowNightPhrase(GetCurrentLang());
    //     timer.StartTimer(nightDuration);
    //     string lang = GetCurrentLang();
    //     string startMsg = Translator.GetText("night", lang);
    //     Votelenta.text = startMsg;
    // }

    public void SetNightPhase() {
        if (isGameOver) return;
        isNight = true;

        // Внедряем видео ночи
        if (backgroundVideoPlayer != null && nightVideo != null) {
          
            backgroundVideoPlayer.clip = nightVideo;
            backgroundVideoPlayer.isLooping = true;
            backgroundVideoPlayer.Play();
        }

        if (PhraseManager.Instance) PhraseManager.Instance.ShowNightPhrase(GetCurrentLang());
        timer.StartTimer(nightDuration);
        string lang = GetCurrentLang();
        string startMsg = Translator.GetText("night", lang);
        Votelenta.text = startMsg;
    }

    public void OnTimerFinished() {
        if (isGameOver || !gameStarted) return;
        if (isNight) {
            PoliceCheck();
            DoctorAction(); 
            if (spawner != null) {
                 string currentLang = GetCurrentLang();
                spawner.KillRandomPlayer(roles, currentLang, savedPlayerIndex);
            }
            savedPlayerIndex = -1; 
            if (!CheckGameOver()) SetDayPhase();
        } else {
            ExecuteVoted();
            if (!CheckGameOver()) SetNightPhase();
        }
    }

    private void PoliceCheck() {
        int policeIdx = roles.IndexOf("police");
        if (policeIdx != -1 && spawner.spawnedPlayers[policeIdx].activeSelf) {
            List<int> targets = new List<int>();
            for (int i = 0; i < roles.Count; i++)
                if (spawner.spawnedPlayers[i].activeSelf && roles[i] != "police") targets.Add(i);
            
            if (targets.Count > 0) {
                int checkIdx = targets[Random.Range(0, targets.Count)];
                string targetRole = roles[checkIdx];
                string targetName = joinedPlayers[checkIdx].name; // БЕРЕМ .name
                string lang = GetCurrentLang();
                string Msg = Translator.GetText("police_found", lang ,targetName);
                string Msg2 = Translator.GetText("police_honest", lang ,targetName);
                if (VoiceManager.Instance) {
                    if (targetRole == "mafia") 
                        VoiceManager.Instance.Speak(Msg, "narrator",lang);
                    else 
                        VoiceManager.Instance.Speak(Msg2, "narrator", lang);
                }
            }
        }
    }

    private void DoctorAction() {
        int docIdx = roles.IndexOf("doctor");
        if (docIdx != -1 && spawner.spawnedPlayers[docIdx].activeSelf) {
            List<int> alive = new List<int>();
            for (int i = 0; i < spawner.spawnedPlayers.Count; i++)
                if (spawner.spawnedPlayers[i].activeSelf) alive.Add(i);
            
            if (alive.Count > 0) {
                savedPlayerIndex = alive[Random.Range(0, alive.Count)];
            }
        }
    }

   private void ExecuteVoted() {
    string lang = GetCurrentLang();

    if (votes.Count == 0) {
        // ОШИБКА 1: В словаре "no_votes" не требует аргументов, 
        // а "police_found" требует {0}. Вы вызывали не тот ключ.
        string msgNoVotes = Translator.GetText("no_votes", lang); 
        Votelenta.text = msgNoVotes;
        VoiceManager.Instance.Speak(msgNoVotes, "narrator", lang);
        return;
    }

    int bestIdx = -1;
    int maxV = -1;
    foreach(var v in votes) {
        if(v.Value > maxV) { maxV = v.Value; bestIdx = v.Key; }
    }
    
    if (bestIdx >= 0 && bestIdx < spawner.spawnedPlayers.Count) {
        spawner.spawnedPlayers[bestIdx].SetActive(false); 
        
        // ОШИБКА 2: Нужно передавать ПЕРЕВЕДЕННУЮ роль.
        // Берем ключ роли, например "role_mafia"
        string roleKey = "role_" + roles[bestIdx]; 
        string localizedRole = Translator.GetText(roleKey, lang);
        
        // Имя или номер игрока
        string playerDisplayName = joinedPlayers[bestIdx].name;

        // Теперь передаем 2 аргумента: {0} - имя, {1} - роль
        string msg = Translator.GetText("voted_out", lang, playerDisplayName, localizedRole);
       
        Votelenta.text = msg;
        if (VoiceManager.Instance) {
            string voiceType = (roles[bestIdx] == "mafia") ? "mafia" : "narrator";
            VoiceManager.Instance.Speak(msg, voiceType, lang);
        }
    }
    votes.Clear();
}
    private bool CheckGameOver() {
    int m = 0, c = 0;
    for (int i = 0; i < roles.Count; i++) {
        if (spawner.spawnedPlayers[i].activeSelf) { 
            if (roles[i] == "mafia") m++; else c++; 
        }
    }

    string lang = GetCurrentLang();

    if (m == 0) { 
        // Получаем перевод
        string msg = Translator.GetText("citizens_win", lang);
        // Передаем ТЕКСТ и ТЕХНИЧЕСКИЙ ID "civilian"
        EndGameSequence(msg, "civilian"); 
        return true; 
    }
    
    if (m >= c) { 
        string msg = Translator.GetText("mafia_win", lang);
        // Передаем ТЕКСТ и ТЕХНИЧЕСКИЙ ID "mafia"
        EndGameSequence(msg, "mafia"); 
        return true; 
    }
    
    return false;
}

  // Теперь метод принимает два параметра: 
// 1. Текст для заголовка (переведенный)
// 2. Техническое имя победившей стороны ("mafia" или "civilian")
private void EndGameSequence(string winnerTitle, string technicalWinner) {
    isGameOver = true;
    gameStarted = false;
    if (timer != null) timer.StopTimer();
    
    // Используем переданный заголовок
    string result = $"<color=yellow>{winnerTitle}</color>\n\n";

    for (int i = 0; i < roles.Count; i++) {
        if (i < joinedPlayers.Count) {
            string playerName = joinedPlayers[i].name;
            string playerRole = roles[i]; // Например: "mafia", "doctor", "civilian", "police"
            bool isAlive = spawner.spawnedPlayers[i].activeSelf;
            string status = isAlive ? "ALIVE" : "DEAD";

            // --- ЛОГИКА НАЧИСЛЕНИЯ ПОБЕД ---
            bool hasWon = false;

            if (technicalWinner == "mafia") {
                if (playerRole == "mafia") hasWon = true;
            } 
            else if (technicalWinner == "civilian") {
                // Если победили мирные, победа идет всем, кроме мафии
                if (playerRole != "mafia") hasWon = true;
            }

            if (hasWon) {
                saveSystem.AddWin(playerName, joinedPlayers[i].avatarUrl);
            }
            // -------------------------------

            // Получаем актуальные данные из JSON после сохранения
           var savedData = saveSystem.data.allPlayers.Find(saved => 
    saved.name.Trim().Equals(playerName.Trim(), System.StringComparison.OrdinalIgnoreCase)
);

            int totalWins = (savedData != null) ? savedData.winsCount : 0;

            // Добавляем пометку "+1", если игрок выиграл в этом раунде
            string winBonus = hasWon ? " <color=green>+1 WIN!</color>" : "";

            result += $"{i+1}: {playerName} - {playerRole} [{status}] | Wins: {totalWins}{winBonus}\n";
        }
    }

    WinnerTable.text = result;
    tableBackground.SetActive(true);
    
    if (restartCoroutine != null) StopCoroutine(restartCoroutine);
    restartCoroutine = StartCoroutine(RestartRoutine());
}

    IEnumerator RestartRoutine() {
        float timeLeft = 30f;
        while (timeLeft > 0) {
            Votelenta.text = $"<color=black>Next round after: {Mathf.CeilToInt(timeLeft)}s</color>";
            yield return new WaitForSeconds(1f);
            timeLeft -= 1f;
        }
        ResetToLobby();
        if (joinedPlayers.Count >= minPlayers) StartGame();
    }

    private void ResetToLobby() {
        gameStarted = false; isGameOver = false; isNight = false;
        if (timer != null) timer.StopTimer(); 
        votes.Clear(); savedPlayerIndex = -1;
        spawner.Reset(); 
        if (tableBackground) tableBackground.SetActive(false);
        if (waitingPopup) {
            waitingPopup.SetActive(joinedPlayers.Count < minPlayers); 
            UpdateLobbyUI(); 
        }
    }

 private void UpdateLobbyUI() 
{
    if (namesContainer == null || namePrefab == null) return;

    if (counterText) counterText.text = $"Players: {joinedPlayers.Count}/{minPlayers} min";
    
    foreach (var obj in lobbyNameObjects) if (obj != null) Destroy(obj);
    lobbyNameObjects.Clear();

    foreach (PlayerData p in joinedPlayers) 
    {
        GameObject newSlotObj = Instantiate(namePrefab, namesContainer);
        lobbyNameObjects.Add(newSlotObj);

        LobbySlot slot = newSlotObj.GetComponent<LobbySlot>();
        
        if (slot != null) 
        {
            slot.nameText.text = p.name;

           var savedData = saveSystem.data.allPlayers.Find(saved => 
    saved.name.Trim().Equals(p.name.Trim(), System.StringComparison.OrdinalIgnoreCase)
);

           // Замени блок внутри UpdateLobbyUI на этот:


      if (savedData != null)
      {
          // ТЕПЕРЬ МЫ ВИДИМ В КОНСОЛИ, ЧТО ПРОИСХОДИТ
          Debug.Log($"[LobbyUI] Игрок {p.name} найден в базе. Побед: {savedData.winsCount}");

          if (savedData.winsCount >= 10) 
          {
              if (slot.fireIcon != null) slot.fireIcon.SetActive(true);
              if (slot.skullIcon != null) slot.skullIcon.SetActive(false);
              slot.nameText.color = Color.red; 
          }
          else if (savedData.winsCount >= 5) 
          {
              if (slot.skullIcon != null) slot.skullIcon.SetActive(true);
              if (slot.fireIcon != null) slot.fireIcon.SetActive(false);
          }
      }
      else 
      {
          Debug.Log($"[LobbyUI] Игрок {p.name} — новичок (нет в JSON)");
      }
            // ------------------------------------------

            if (slot.avatarImage != null && !string.IsNullOrEmpty(p.avatarUrl)) 
            {
                slot.avatarImage.color = new Color(1, 1, 1, 0.5f); 
                StartCoroutine(DownloadAvatarRoutine(p.avatarUrl, slot.avatarImage));
            }
        }
    }
    
    if (waitingPopup) waitingPopup.SetActive(!gameStarted);
}

// Корутина для скачивания текстуры аватара
private IEnumerator DownloadAvatarRoutine(string url, RawImage targetImage)
{
    using (UnityWebRequest uwr = UnityWebRequest.Get(url))
    {
        yield return uwr.SendWebRequest();

        if (uwr.result == UnityWebRequest.Result.Success)
        {
            // Получаем сырые байты (WebP данные)
            byte[] rawBytes = uwr.downloadHandler.data;
            Error lError;

            // Используем ваш метод из библиотеки
            // Первый true - mips, второй true - linear
            Texture2D lTexture2D = Texture2DExt.CreateTexture2DFromWebP(rawBytes, true, true, out lError);

            if (lError == Error.Success && lTexture2D != null)
            {
                if (targetImage != null)
                {
                    targetImage.texture = lTexture2D;
                    targetImage.color = Color.white; // Обязательно убираем серый фон
                    Debug.Log("[Lobby] Аватар успешно создан из WebP!");
                }
            }
            else
            {
                Debug.LogError($"[Lobby] Ошибка декодирования WebP: {lError}");
            }
        }
        else
        {
            Debug.LogError($"[Lobby] Ошибка загрузки: {uwr.error}");
        }
    }
}
private IEnumerator FallbackLoadImage(string url, RawImage targetImage)
{
    using (UnityEngine.Networking.UnityWebRequest uwr = UnityEngine.Networking.UnityWebRequest.Get(url))
    {
        yield return uwr.SendWebRequest();
        if (uwr.result == UnityEngine.Networking.UnityWebRequest.Result.Success)
        {
            byte[] data = uwr.downloadHandler.data;
            Texture2D tex = new Texture2D(2, 2);
            if (tex.LoadImage(data)) // Этот метод понимает PNG и JPG
            {
                targetImage.texture = tex;
                targetImage.color = Color.white;
            }
            else 
            {
                Debug.LogError("Формат WebP не поддерживается Unity. Установите плагин WebP из Asset Store.");
            }
        }
    }
}
  List<string> AssignRoles(int count) {
    // Создаем список и добавляем первую мафию
    List<string> r = new List<string> { "mafia" };

    // Если игроков 6 или больше, добавляем вторую мафию
    if (count >= 6) r.Add("mafia");

    if (count >= 4) r.Add("doctor");
    if (count >= 5) r.Add("police");

    // Заполняем оставшиеся места мирными жителями
    while (r.Count < count) r.Add("civilian");

    // Тасование списка (Fisher-Yates shuffle)
    for (int i = 0; i < r.Count; i++) {
        string temp = r[i];
        int rand = Random.Range(i, r.Count);
        r[i] = r[rand]; 
        r[rand] = temp;
    }
    return r;
}

    public void RemovePlayer(string playerName) {
        // ИСПРАВЛЕНО: Поиск объекта по имени
        PlayerData playerToRemove = joinedPlayers.Find(p => p.name == playerName);
        if (playerToRemove != null) {
            int index = joinedPlayers.IndexOf(playerToRemove);
            joinedPlayers.RemoveAt(index);
            playerNames.Remove(playerName);
            if (!gameStarted) UpdateLobbyUI();
            else if (index < spawner.spawnedPlayers.Count) {
                spawner.spawnedPlayers[index].SetActive(false);
                CheckGameOver();
            }
        }
    }

    public void PlayerLeftChat(string playerName) {
        RemovePlayer(playerName);
         string lang = GetCurrentLang();
         string playerMsg = Translator.GetText("left", lang ,playerName );
         VoiceManager.Instance.Speak(playerMsg, "welcome" , lang);
        UpdateLobbyUI();
    }

    public void CastVote(int targetNumber) {
        // Если ночь, игра окончена или еще не началась — голосовать нельзя
        if (isNight || isGameOver || !gameStarted) return;

        int targetIndex = targetNumber - 1; // Превращаем номер (1-8) в индекс (0-7)
        
        if (targetIndex >= 0 && targetIndex < spawner.spawnedPlayers.Count) {
            // Проверяем, жив ли игрок, за которого голосуют
            if (spawner.spawnedPlayers[targetIndex].activeSelf) {
                if (votes.ContainsKey(targetIndex)) {
                    votes[targetIndex]++;
                } else {
                    votes[targetIndex] = 1;
                }
                 string lang = GetCurrentLang();
                 string playerMsg = Translator.GetText("vote_cast", lang ,targetNumber );
                if (Votelenta != null) 
                     
                    Votelenta.text = playerMsg;
                     VoiceManager.Instance.Speak(playerMsg, "welcome" ,lang);
                
                Debug.Log($"[Voting] Голос за игрока #{targetNumber}. Всего голосов: {votes[targetIndex]}");
            }
        }
    }

 
}