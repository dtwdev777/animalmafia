using UnityEngine;
using TMPro;
using System.Collections;

public class PhraseManager : MonoBehaviour
{
    public static PhraseManager Instance;

    [Header("Russian Phrases")]
    [SerializeField] private PhraseData startRU;
    [SerializeField] private PhraseData dayRU;
    [SerializeField] private PhraseData nightRU;

    [Header("Latvian Phrases")]
    [SerializeField] private PhraseData startLV;
    [SerializeField] private PhraseData dayLV;
    [SerializeField] private PhraseData nightLV;

    [Header("English Phrases")]
    [SerializeField] private PhraseData startEN;
    [SerializeField] private PhraseData dayEN;
    [SerializeField] private PhraseData nightEN;

    [Header("UI & Settings")]
    [SerializeField] private TextMeshProUGUI subtitleText;
    [SerializeField] private float typingSpeed = 0.05f;

    private Coroutine typingCoroutine;

    private void Awake() {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // Теперь методы принимают lang (ru, lv, en)
    public void ShowStartPhrase(string lang) => Display(GetCollection(lang, "start").GetRandomPhrase(), lang);
    public void ShowDayPhrase(string lang) => Display(GetCollection(lang, "day").GetRandomPhrase(), lang);
    public void ShowNightPhrase(string lang) => Display(GetCollection(lang, "night").GetRandomPhrase(), lang);

    // Вспомогательный метод для выбора нужного ассета
    private PhraseData GetCollection(string lang, string type)
    {
        switch (lang)
        {
            case "ru":
                if (type == "start") return startRU;
                if (type == "day") return dayRU;
                return nightRU;
            case "lv":
                if (type == "start") return startLV;
                if (type == "day") return dayLV;
                return nightLV;
            default: // en
                if (type == "start") return startEN;
                if (type == "day") return dayEN;
                return nightEN;
        }
    }

    private void Display(string text, string lang)
    {
        // Передаем текст, тип голоса (narrator) и язык в VoiceManager
        if (VoiceManager.Instance != null)
            VoiceManager.Instance.Speak(text, "narrator", lang);

        if (typingCoroutine != null) StopCoroutine(typingCoroutine);
        typingCoroutine = StartCoroutine(TypeText(text));
    }

    private IEnumerator TypeText(string fullText)
    {
        subtitleText.text = ""; 
        foreach (char letter in fullText)
        {
            subtitleText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }
        typingCoroutine = null;
    }
}