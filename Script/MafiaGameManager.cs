using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // Обязательно для работы с компонентом Image

public class MafiaGameManager : MonoBehaviour
{
    [Header("Настройки UI")]
    [Tooltip("Объект-шаблон с компонентом Image")]
    public GameObject playerIconPrefab; 
    
    [Tooltip("Объект PlayerPanel с компонентом Horizontal Layout Group")]
    [Header("Настройки фонов")]
    public Sprite dayBackground;   // Спрайт дня
    public Sprite nightBackground; // Спрайт ночи
    public Transform container;         

    [Header("Список всех аватаров")]
    public List<Sprite> allPlayerSprites; 
   
    void Start()
    {
        // Проверяем, не забыли ли мы перетащить объекты в инспекторе
        if (playerIconPrefab == null || container == null)
        {
            Debug.LogError("Ошибка: Поля Player Icon Prefab или Container не заполнены в Инспекторе!");
            return;
        }

        DisplayPlayers();
    }

    void DisplayPlayers()
    {
        foreach (Sprite animalSprite in allPlayerSprites)
        {
            if (animalSprite == null) continue;

            // 1. Создаем копию префаба в контейнере
            GameObject newIcon = Instantiate(playerIconPrefab, container);
            
            // 2. Ищем компонент Image (теперь и внутри вложенных объектов)
            Image uiImage = newIcon.GetComponentInChildren<Image>();

            // 3. Если нашли картинку — присваиваем ей спрайт животного
            if (uiImage != null)
            {
                uiImage.sprite = animalSprite;
                newIcon.name = "Player_" + animalSprite.name; // Для порядка в иерархии
            }
            else
            {
                Debug.LogWarning("Предупреждение: На префабе " + newIcon.name + " не найден компонент Image!");
            }
        }
    }
}