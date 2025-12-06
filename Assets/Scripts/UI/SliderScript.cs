using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SliderScript : MonoBehaviour
{
    [SerializeField] private Slider sliderDifficulty;
    [SerializeField] private TextMeshProUGUI text;

    void Start()
    {
        sliderDifficulty.onValueChanged.AddListener(listener =>
        {
            text.text = "Тривалість сесії: " + listener.ToString();
        });
    }
}
