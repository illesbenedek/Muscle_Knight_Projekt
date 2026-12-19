using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Gamecontroler : MonoBehaviour
{

    int progressAmount;
    public Slider progressSlider;

    public GameObject player;
    public GameObject LodCanvas;
    public List<GameObject> levels;
    private int curentLevelIndex = 0;
    void Start()
    {
        progressAmount = 0;
        progressSlider.value = progressAmount;
        Gem.OnGemCollect += IncreassProgressAmount;
        HoldtoLodeLevel.OnHoldComplite += LodeNextLevel;
        LodCanvas.SetActive(false);


    }
    void IncreassProgressAmount(int amount)
    {
        progressAmount += amount;

        if (progressAmount >= 100)
        {
            progressAmount = 100;
            LodCanvas.SetActive(true);
            Debug.Log("Level Complite");
        }

        if (progressSlider != null)
        {
            progressSlider.value = progressAmount;
        }
    }
    void LodeNextLevel()
    {
        int nextLevelsIndex = (curentLevelIndex == levels.Count - 1) ? 0 : curentLevelIndex + 1;

        LodCanvas.SetActive(false);

        levels[curentLevelIndex].SetActive(false);
        levels[nextLevelsIndex].SetActive(true);

        player.transform.position = new Vector3(0, 2, 0);

        curentLevelIndex = nextLevelsIndex;

        progressAmount = 0;

        if (progressSlider != null)
        {
            progressSlider.value = 0;
        }
    }

}