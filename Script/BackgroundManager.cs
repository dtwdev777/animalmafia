using UnityEngine;
using UnityEngine.Video;

public class BackgroundManager : MonoBehaviour
{
    public VideoPlayer bgPlayer; // Сюда перетяни объект с VideoPlayer
    public VideoClip dayVideo;   // Сюда перетяни видео дня
    public VideoClip nightVideo; // Сюда перетяни видео ночи

    // Вызывай этот метод из своего скрипта Мафии, когда наступает день
    public void SetDay()
    {
        bgPlayer.clip = dayVideo;
        bgPlayer.Play();
    }

    // Вызывай этот метод, когда наступает ночь
    public void SetNight()
    {
        bgPlayer.clip = nightVideo;
        bgPlayer.Play();
    }
}