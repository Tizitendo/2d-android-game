using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Slider slider;

    public void setHealth(int Health)
    {
        slider.value = Health;
    }

    public void setMaxHealth(int Health, int MaxHealth)
    {
        slider.maxValue = MaxHealth;
        slider.value = Health;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
