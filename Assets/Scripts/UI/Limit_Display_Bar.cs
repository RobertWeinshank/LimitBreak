using UnityEngine;
using UnityEngine.UI;

public class Limit_Display_Bar : MonoBehaviour
{
    [SerializeField] private Slider slider;

    public void UpdateLimitBar(float currentValue, float maxValue)
    {
        slider.value = currentValue / maxValue;
    }
}
