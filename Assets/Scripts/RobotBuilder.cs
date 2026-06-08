using System;
using System.Collections.Generic;
using UnityEngine;

public class RobotBuilder : MonoBehaviour
{
    // Подія для оновлення UI
    public static event Action<float, float> OnStatsUpdated;

    [Header("Anchors")]
    [SerializeField] private Transform headAnchor;
    [SerializeField] private Transform torsoAnchor;
    [SerializeField] private Transform legsAnchor;

    [Header("Available Parts")]
    [SerializeField] private List<RobotPartData> allHeads;
    [SerializeField] private List<RobotPartData> allTorsos;
    [SerializeField] private List<RobotPartData> allLegs;

    // Поточні індекси
    private int currentHeadIdx = 0;
    private int currentTorsoIdx = 0;
    private int currentLegsIdx = 0;

    // Створені об'єкти (для видалення)
    private GameObject currentHeadObj;
    private GameObject currentTorsoObj;
    private GameObject currentLegsObj;

    private void Start()
    {
        // Початкова збірка
        SpawnPart(RobotPartType.Head, 0);
        SpawnPart(RobotPartType.Torso, 0);
        SpawnPart(RobotPartType.Legs, 0);
        RecalculateStats();
    }

    // Метод для виклику з UI кнопок
    public void NextPart(int typeIndex)
    {
        RobotPartType type = (RobotPartType)typeIndex;
        switch (type)
        {
            case RobotPartType.Head:
                currentHeadIdx = (currentHeadIdx + 1) % allHeads.Count;
                SpawnPart(type, currentHeadIdx);
                break;
            case RobotPartType.Torso:
                currentTorsoIdx = (currentTorsoIdx + 1) % allTorsos.Count;
                SpawnPart(type, currentTorsoIdx);
                break;
            case RobotPartType.Legs:
                currentLegsIdx = (currentLegsIdx + 1) % allLegs.Count;
                SpawnPart(type, currentLegsIdx);
                break;
        }
        RecalculateStats();
    }

    private void SpawnPart(RobotPartType type, int index)
    {
        GameObject spawnedObj = null;

        // Видаляємо старий об'єкт і спавнимо новий
        switch (type)
        {
            case RobotPartType.Head:
                if (currentHeadObj != null) Destroy(currentHeadObj);
                currentHeadObj = Instantiate(allHeads[index].prefab, headAnchor);
                spawnedObj = currentHeadObj;
                break;
            case RobotPartType.Torso:
                if (currentTorsoObj != null) Destroy(currentTorsoObj);
                currentTorsoObj = Instantiate(allTorsos[index].prefab, torsoAnchor);
                spawnedObj = currentTorsoObj;
                break;
            case RobotPartType.Legs:
                if (currentLegsObj != null) Destroy(currentLegsObj);
                currentLegsObj = Instantiate(allLegs[index].prefab, legsAnchor);
                spawnedObj = currentLegsObj;
                break;
        }

        // Примусово ставимо деталь рівно в центр її анкора
        if (spawnedObj != null)
        {
            spawnedObj.transform.localPosition = Vector3.zero;
            spawnedObj.transform.localRotation = Quaternion.identity;
        }
    }

    private void RecalculateStats()
    {
        float totalWeight = allHeads[currentHeadIdx].weight +
                            allTorsos[currentTorsoIdx].weight +
                            allLegs[currentLegsIdx].weight;

        float totalPower = allHeads[currentHeadIdx].power +
                           allTorsos[currentTorsoIdx].power +
                           allLegs[currentLegsIdx].power;

        // Відправляємо подію для UI
        OnStatsUpdated?.Invoke(totalWeight, totalPower);
    }

    // Кастомізація кольору всіх деталей
    public void ChangeRobotColor(Color newColor)
    {
        ApplyColorToPart(currentHeadObj, newColor);
        ApplyColorToPart(currentTorsoObj, newColor);
        ApplyColorToPart(currentLegsObj, newColor);
    }

    private void ApplyColorToPart(GameObject part, Color color)
    {
        if (part == null) return;
        Renderer[] renderers = part.GetComponentsInChildren<Renderer>();

        foreach (var rend in renderers)
        {
            // Для стандартного пайплайну (Built-in)
            rend.material.color = color;

            // Для URP (Universal Render Pipeline)
            if (rend.material.HasProperty("_BaseColor"))
            {
                rend.material.SetColor("_BaseColor", color);
            }
        }
    }
}