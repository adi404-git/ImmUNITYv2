using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Text;

public class CombatLog : MonoBehaviour
{
    public static CombatLog Instance;

    public TextMeshProUGUI logText;
    public int maxLines = 5;

    private Queue<string> messages = new Queue<string>();

    // Reusable StringBuilder — avoids allocating a new string array on every Log() call
    private StringBuilder sb = new StringBuilder(256);

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void Log(string message)
    {
        messages.Enqueue(message);

        if (messages.Count > maxLines)
            messages.Dequeue();

        // Rebuild display string using cached StringBuilder
        sb.Clear();
        bool first = true;
        foreach (string msg in messages)
        {
            if (!first) sb.Append('\n');
            sb.Append(msg);
            first = false;
        }

        logText.text = sb.ToString();
    }
}