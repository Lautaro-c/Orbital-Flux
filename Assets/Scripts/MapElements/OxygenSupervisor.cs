using System.Collections.Generic;
using TMPro;
using UnityEngine;


public class OxygenSupervisor : MonoBehaviour
{
    [SerializeField] private float secondsOutside = 10f;
    [SerializeField] private float dangerSeconds = 3f;
    [SerializeField] private TMP_Text countdownText;

    private readonly Dictionary<AstronautHealth, float> timeOutside = new Dictionary<AstronautHealth, float>();

    private void Start()
    {
        if (OxygenZone.All.Count == 0)
        {
            if (countdownText != null)
            {
                countdownText.enabled = false;
            }
            enabled = false;
        }
    }

    private void Update()
    {
        LevelManager level = LevelManager.Instance;
        if (level == null || !level.IsRunning) return;

        bool anyoneOutside = false;
        float lowestRemaining = secondsOutside;

        for (int i = 0; i < AstronautHealth.All.Count; i++)
        {
            AstronautHealth astronaut = AstronautHealth.All[i];
            if (astronaut.IsDead || astronaut.CoreBody == null) continue;

            if (level.IsRescued(astronaut)) continue;

            float outside = 0f;
            timeOutside.TryGetValue(astronaut, out outside);

            if (IsInsideAnyZone(astronaut.CoreBody.position))
            {
                outside = 0f;
            }
            else
            {
                outside += Time.deltaTime;
                anyoneOutside = true;
            }
            timeOutside[astronaut] = outside;

            float remaining = secondsOutside - outside;
            if (remaining < lowestRemaining)
            {
                lowestRemaining = remaining;
            }

            if (remaining <= 0f)
            {
                astronaut.Kill("Ran out of oxygen");
            }
        }

        ShowCountdown(anyoneOutside, lowestRemaining);
    }

    private bool IsInsideAnyZone(Vector3 point)
    {
        for (int i = 0; i < OxygenZone.All.Count; i++)
        {
            if (OxygenZone.All[i].Contains(point)) return true;
        }
        return false;
    }

    private void ShowCountdown(bool visible, float secondsLeft)
    {
        if (countdownText == null) return;

        countdownText.enabled = visible;
        if (!visible) return;

        countdownText.text = "OXYGEN  " + Mathf.Max(0f, secondsLeft).ToString("0.0");

        if (secondsLeft <= dangerSeconds)
        {
            countdownText.color = Color.red;
        }
        else
        {
            countdownText.color = Color.white;
        }
    }
}