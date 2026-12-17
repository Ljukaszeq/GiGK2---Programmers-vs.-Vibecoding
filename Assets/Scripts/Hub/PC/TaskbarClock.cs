using System;
using TMPro;
using UnityEngine;

public class TaskbarClock : MonoBehaviour
{
    [SerializeField] private TMP_Text clockText;
    private float timer;

    private void OnEnable()
    {
        timer = 0f;
        UpdateClock();
    }

    private void Update()
    {
        timer += Time.unscaledDeltaTime;
        if (timer >= 1f)
        {
            timer = 0f;
            UpdateClock();
        }
    }

    private void UpdateClock()
    {
        if (clockText == null) return;

        DateTime now = DateTime.Now;
        clockText.text = $"{now:HH:mm}\n<size=11><color=#8A909E>{now:dd.MM.yyyy}</color></size>";
    }
}