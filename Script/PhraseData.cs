using UnityEngine;

[CreateAssetMenu(fileName = "NewPhraseData", menuName = "Dialogs/Phrase Data")]
public class PhraseData : ScriptableObject
{
    [TextArea(3, 10)]
    public string[] phrases;

    public string GetRandomPhrase()
    {
        if (phrases == null || phrases.Length == 0) return "Текст не найден...";
        return phrases[Random.Range(0, phrases.Length)];
    }
}
