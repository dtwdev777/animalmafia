using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    public TMP_Text timerText;
    public GameManager manager; // Ссылка на менеджер для вызова OnTimerFinished

    private float timeRemaining;
    private bool isRunning = false;

    public void StartTimer(float duration) {
        timeRemaining = duration;
        isRunning = true;
    }

    public void StopTimer() {
        isRunning = false;
        // Принудительно ставим визуальный 0 при остановке
        DisplayTime(0);
    }

    void Update() {
        if (isRunning) {
            if (timeRemaining > 0) {
                timeRemaining -= Time.deltaTime;
                DisplayTime(timeRemaining);
            } else {
                // Таймер закончился
                timeRemaining = 0;
                isRunning = false;
                DisplayTime(0);
                
                if (manager != null) {
                    manager.OnTimerFinished();
                }
            }
        }
    }

    void DisplayTime(float timeToDisplay) {
        // Mathf.Max гарантирует, что мы не уйдем ниже нуля
        float seconds = Mathf.Max(0, timeToDisplay); 
        
        int minutes = Mathf.FloorToInt(seconds / 60);
        int secs = Mathf.FloorToInt(seconds % 60);
        
        timerText.text = string.Format("{0:00}:{1:00}", minutes, secs);
    }
}