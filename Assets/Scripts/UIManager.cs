using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private TextMeshProUGUI weightText;
    [SerializeField] private TextMeshProUGUI powerText;

    [Header("References")]
    // Посилання на наш білдер, щоб змінювати кольори
    [SerializeField] private RobotBuilder robotBuilder;

    private void OnEnable()
    {
        RobotBuilder.OnStatsUpdated += UpdateStatsDisplay;
    }

    private void OnDisable()
    {
        RobotBuilder.OnStatsUpdated -= UpdateStatsDisplay;
    }

    private void UpdateStatsDisplay(float weight, float power)
    {
        weightText.text = $"Weight: {weight} kg";
        powerText.text = $"Power: {power} EN";
    }

    // --- Проміжні методи для кнопок кольору ---

    public void SetRedColor()
    {
        if (robotBuilder != null)
            robotBuilder.ChangeRobotColor(Color.red);
    }

    public void SetGreenColor()
    {
        if (robotBuilder != null)
            robotBuilder.ChangeRobotColor(Color.green);
    }

    public void SetBlueColor()
    {
        if (robotBuilder != null)
            robotBuilder.ChangeRobotColor(Color.blue);
    }
}