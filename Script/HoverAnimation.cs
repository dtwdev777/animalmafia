using UnityEngine;

public class HoverAnimation : MonoBehaviour
{
    [Header("Тайминги")]
    public float waitTime = 10f;          // Пауза между анимациями
    public float effectDuration = 2.0f;   // Длительность тряски

    [Header("Настройки эффекта")]
    public float intensity = 5.0f;        // Сила тряски
    public float scaleBoost = 1.3f;       // Увеличение (1.3 = +30%)
    public float smoothSpeed = 8f;        // Скорость плавности

    private Vector3 originalPos;
    private Vector3 originalScale;
    private float cycleTimer;
    private bool isAnimating = false;
    private bool positionSaved = false;

    void Start()
    {
        originalScale = transform.localScale;
        
        // КРИТИЧЕСКИ ВАЖНО: Ждем, пока Grid Layout Group расставит иконки,
        // прежде чем запоминать их "родную" позицию.
        Invoke(nameof(SaveStartPosition), 0.5f);
        
        // Разбрасываем время старта, чтобы грибы не дергались одновременно
        cycleTimer = Random.Range(0f, waitTime);
    }

    void SaveStartPosition()
    {
        originalPos = transform.localPosition;
        positionSaved = true;
    }

    void Update()
    {
        // Пока позиция в сетке не определена, ничего не делаем
        if (!positionSaved) return;

        cycleTimer += Time.deltaTime;

        if (!isAnimating)
        {
            if (cycleTimer >= waitTime)
            {
                isAnimating = true;
                cycleTimer = 0;
            }
            
            // Плавное возвращение к норме в период покоя
            transform.localScale = Vector3.Lerp(transform.localScale, originalScale, Time.deltaTime * smoothSpeed);
            transform.localPosition = Vector3.Lerp(transform.localPosition, originalPos, Time.deltaTime * smoothSpeed);
        }
        else
        {
            // Режим анимации: увеличение и тряска
            ApplySmoothEffect();

            if (cycleTimer >= effectDuration)
            {
                isAnimating = false;
                cycleTimer = 0;
            }
        }
    }

    private void ApplySmoothEffect()
    {
        // Плавное раздувание
        transform.localScale = Vector3.Lerp(transform.localScale, originalScale * scaleBoost, Time.deltaTime * smoothSpeed);

        // Тряска
        float offsetX = Random.Range(-intensity, intensity);
        float offsetY = Random.Range(-intensity, intensity);
        Vector3 targetPos = originalPos + new Vector3(offsetX, offsetY, 0);
        
        // Чтобы не было резких скачков, используем MoveTowards или Lerp
        transform.localPosition = Vector3.MoveTowards(transform.localPosition, targetPos, intensity * 0.5f);
    }

    // Решение ошибки GC Handle: гарантированный сброс при выключении
    void OnDisable()
    {
        if (positionSaved)
        {
            transform.localPosition = originalPos;
            transform.localScale = originalScale;
        }
        isAnimating = false;
        CancelInvoke(); // Останавливаем все отложенные вызовы
    }
}