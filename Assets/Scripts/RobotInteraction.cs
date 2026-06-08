using UnityEngine;
using System.Collections;

public class RobotInteraction : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 500f;
    [SerializeField] private Transform robotRoot; // Об'єкт, що містить всі анкори деталей

    private bool isDragging = false;
    private bool isAnimating = false;

    private void Update()
    {
        // Логіка обертання мишкою (Drag)
        if (Input.GetMouseButtonDown(0))
        {
            // Можна додати Raycast, щоб перевіряти клік саме по роботу, але для тестового достатньо просто кліку
            isDragging = true;
        }
        else if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }

        if (isDragging)
        {
            float rotX = Input.GetAxis("Mouse X") * rotationSpeed * Time.deltaTime;
            robotRoot.Rotate(Vector3.up, -rotX, Space.World);
        }
    }

    // Метод для кнопки "Test"
    public void PlayTestAnimation()
    {
        if (!isAnimating)
        {
            StartCoroutine(JumpRoutine());
        }
    }

    private IEnumerator JumpRoutine()
    {
        isAnimating = true;
        Vector3 startPos = robotRoot.position;
        Vector3 peakPos = startPos + Vector3.up * 2f; // Стрибаємо на 2 юніти вгору

        float duration = 0.3f;
        float elapsed = 0f;

        // Вгору
        while (elapsed < duration)
        {
            robotRoot.position = Vector3.Lerp(startPos, peakPos, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        elapsed = 0f;
        // Вниз
        while (elapsed < duration)
        {
            robotRoot.position = Vector3.Lerp(peakPos, startPos, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        robotRoot.position = startPos;
        isAnimating = false;
    }
}