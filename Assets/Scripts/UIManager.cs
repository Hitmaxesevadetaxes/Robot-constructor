using UnityEngine;
using TMPro; // Або UnityEngine.UI, якщо використовуєте стандартний Text

public class UIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI weightText;
    [SerializeField] private TextMeshProUGUI powerText;

    private void OnEnable()
    {
        // Підписуємося на оновлення статистики
        RobotBuilder.OnStatsUpdated += UpdateStatsDisplay;
    }

    private void OnDisable()
    {
        // Обов'язково відписуємося, щоб уникнути витоків пам'яті
        RobotBuilder.OnStatsUpdated -= UpdateStatsDisplay;
    }

    private void UpdateStatsDisplay(float weight, float power)
    {
        weightText.text = $"Weight: {weight} kg";
        powerText.text = $"Power: {power} EN";
    }
}