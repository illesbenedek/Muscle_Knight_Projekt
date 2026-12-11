using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;

public class Gamecontroler : MonoBehaviour {

    int progressAmount;
    public Slider progressSlider;
    void Start()
    {
        progressAmount = 0;
        progressSlider.value = 0;
        Gem.OnGemCollect += IncreassProgressAmount;

    }
    void IncreassProgressAmount(int amount)
    {
        progressAmount += amount;
        progressSlider.value = progressAmount;
        if (progressAmount >= 100)
        {
            Debug.Log("Level Complite");
        }
    }
    void Update()
    {

    }
    
}
