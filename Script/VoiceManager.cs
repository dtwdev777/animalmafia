using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class SpeechRequest {
    public string text;
    public string type; // Тип: narrator, mafia, welcome
    public string lang; // Язык: ru, lv, en
}

public struct SpeechData {
    public string text;
    public string type;
    public string lang;
}

public class VoiceManager : MonoBehaviour
{
    public static VoiceManager Instance;

    [Header("Server Settings")]
    // Теперь нам нужен только ОДИН универсальный URL
    public string serverUrl = "http://127.0.0.1:8000/generate";

    [Header("Audio Channels")]
    public AudioSource narratorSource;
    public AudioSource mafiaSource;
    public AudioSource welcomeSource;

    private Queue<SpeechData> narratorQueue = new Queue<SpeechData>();
    private Queue<SpeechData> mafiaQueue = new Queue<SpeechData>();
    private Queue<SpeechData> welcomeQueue = new Queue<SpeechData>();

    private bool isNarratorRunning, isMafiaRunning, isWelcomeRunning;

    private void Awake() {
        if (Instance == null) Instance = this;
    }

    // ВНИМАНИЕ: GameManager теперь передает сюда lang
    public void Speak(string message, string voiceType = "narrator", string lang = "en") {
        if (string.IsNullOrEmpty(message)) return;

        SpeechData data = new SpeechData { 
            text = message, 
            type = voiceType, 
            lang = lang 
        };

        // Сортируем по очередям в зависимости от типа голоса
        switch (voiceType) {
            case "mafia":
                mafiaQueue.Enqueue(data);
                if (!isMafiaRunning) StartCoroutine(ProcessQueue(mafiaQueue, mafiaSource, (val) => isMafiaRunning = val));
                break;
            case "welcome":
                welcomeQueue.Enqueue(data);
                if (!isWelcomeRunning) StartCoroutine(ProcessQueue(welcomeQueue, welcomeSource, (val) => isWelcomeRunning = val));
                break;
            default:
                narratorQueue.Enqueue(data);
                if (!isNarratorRunning) StartCoroutine(ProcessQueue(narratorQueue, narratorSource, (val) => isNarratorRunning = val));
                break;
        }
    }

    private IEnumerator ProcessQueue(Queue<SpeechData> queue, AudioSource source, System.Action<bool> setRunningStatus) {
        setRunningStatus(true);
        while (queue.Count > 0) {
            SpeechData data = queue.Dequeue();
            yield return StartCoroutine(PostRequest(data, source));
            while (source.isPlaying) yield return null;
            yield return new WaitForSeconds(0.2f);
        }
        setRunningStatus(false);
    }

    IEnumerator PostRequest(SpeechData data, AudioSource targetSource) {
        // Создаем JSON для Python
        SpeechRequest requestBody = new SpeechRequest { 
            text = data.text, 
            type = data.type, 
            lang = data.lang 
        };
        
        string json = JsonUtility.ToJson(requestBody);
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(json);

        using (UnityWebRequest www = new UnityWebRequest(serverUrl, "POST")) {
            www.uploadHandler = new UploadHandlerRaw(bodyRaw);
            // Скачиваем результат как аудиоклип
            www.downloadHandler = new DownloadHandlerAudioClip(serverUrl, AudioType.MPEG);
            www.SetRequestHeader("Content-Type", "application/json");

            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.Success) {
                AudioClip clip = DownloadHandlerAudioClip.GetContent(www);
                targetSource.clip = clip;
                targetSource.Play();
            } else {
                Debug.LogError($"TTS Error: {www.error} | Status: {www.responseCode}");
            }
        }
    }

    public void ClearQueue() {
        narratorQueue.Clear();
        mafiaQueue.Clear();
        welcomeQueue.Clear();
        StopAllCoroutines();
        if (narratorSource) narratorSource.Stop();
        if (mafiaSource) mafiaSource.Stop();
        if (welcomeSource) welcomeSource.Stop();
        isNarratorRunning = isMafiaRunning = isWelcomeRunning = false;
    }
}