using System;
using UnityEngine;
using UnityEngine.UI;

public class Healthbar : MonoBehaviour
{
    [SerializeField] private Slider slider;

    public void UpdateHealthBar(float currentValue, float maxValue)
    {
        //slider.value = currentValue / maxValue;
    }

    internal void UpdateHealthBar(int v)
    {
        throw new NotImplementedException();
    }
}
