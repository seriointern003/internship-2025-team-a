using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TestButton_Text : MonoBehaviour
{
    private TextMeshProUGUI tmpro;

    private void Start()
    {
        tmpro = GetComponent<TextMeshProUGUI>();
    }

    public void TimeNow()
    {
        tmpro.text = Time.time.ToString();
    }
}
