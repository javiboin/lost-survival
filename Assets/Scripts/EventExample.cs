/* using System;
using System.Collections.Generic;
using UnityEngine;

public class ProgressSystem : MonoBehaviour
{
    public const string Mission2Completed = "mission_2_completed";

    public event Action<string> TriggerRaised;

    private readonly HashSet<string> registeredTriggers = new();

    public void RegisterTrigger(string triggerId)
    {
        if (string.IsNullOrWhiteSpace(triggerId))
            return;

        registeredTriggers.Add(triggerId);
        TriggerRaised?.Invoke(triggerId);
    }

    public bool HasTrigger(string triggerId)
    {
        return registeredTriggers.Contains(triggerId);
    }
}

using UnityEngine;

public class MissionDoor : MonoBehaviour
{
    [SerializeField] private ProgressSystem progressSystem;
    [SerializeField] private GameObject doorPanel;

    private void OnEnable()
    {
        progressSystem.TriggerRaised += HandleTrigger;

        if (progressSystem.HasTrigger(ProgressSystem.Mission2Completed))
            doorPanel.SetActive(false);
    }

    private void OnDisable()
    {
        progressSystem.TriggerRaised -= HandleTrigger;
    }

    private void HandleTrigger(string triggerId)
    {
        if (triggerId == ProgressSystem.Mission2Completed)
            doorPanel.SetActive(false);
    }
} */