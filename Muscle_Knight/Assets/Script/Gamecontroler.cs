using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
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

    public GameObject gameoverscrin;
    public TMP_Text survivertext;

    private int survivlevelcount;
    private object curentHealth;
    private object maxHealt;

    public static event Action OnReset;

    void Start()
    {
        progressAmount = 0;
        progressSlider.value = progressAmount;
        Gem.OnGemCollect += IncreassProgressAmount;
        HoldtoLodeLevel.OnHoldComplite += LodeNextLevel;

        playerhealt.OnplayerDiea += GameOverScreen;
        LodCanvas.SetActive(false);
        gameoverscrin.SetActive(false);


    }
    void GameOverScreen()
    {
        gameoverscrin.SetActive(true);
        survivertext.text = "You complit " + survivlevelcount + "Level";
        if(survivlevelcount != 0)
        {
            survivertext.text += "s";
        }
        Time.timeScale = 0;

    }

    public void ResetGame()
    {
        gameoverscrin.SetActive(false);
        survivlevelcount = 0;
        LodeLevel(0,false);
        OnReset.Invoke();
        Time.timeScale = 1;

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

    void LodeLevel(int level, bool wantSurvieincris)
    {
        LodCanvas.SetActive(false);

        levels[curentLevelIndex].SetActive(false);
        levels[level].SetActive(true);

        player.transform.position = new Vector3(0, 2, 0);

        curentLevelIndex = level;

        progressAmount = 0;
        if (wantSurvieincris ==true) { survivlevelcount++; }

        if (progressSlider != null)
        {
            progressSlider.value = 0;
        }
    }
    void LodeNextLevel()
    {
        int nextLevelsIndex = (curentLevelIndex == levels.Count - 1) ? 0 : curentLevelIndex + 1;

      LodeLevel(nextLevelsIndex,true);
    }

}