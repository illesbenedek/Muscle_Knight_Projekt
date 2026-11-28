using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HeartUI : MonoBehaviour
{

    public Image heartPrefad;
    public Sprite fulheartSprite;
    public Sprite emptyHeartSprite;

    private List<Image> hearts = new List<Image>();

    public void SetMaxHearts(int maxHearts)
    {
        foreach (Image heart in hearts)
        {

            Destroy(heart.gameObject);
        }
        hearts.Clear();

        for (int i = 0; i < maxHearts; i++)
        {
            Image newHeart = Instantiate(heartPrefad, transform);

            newHeart.sprite = fulheartSprite;
            newHeart.color = Color.red;
            hearts.Add(newHeart);

        }

    }

    public void UpdateHearts(int curentHealt)
    {
        for (int i = 0; i < hearts.Count; i++)
        {
            if (i < curentHealt)
            {
                hearts[i].sprite = fulheartSprite;
                hearts[i].color = Color.red;
            }
            else
            {
                hearts[i].sprite = emptyHeartSprite;
                hearts[i].color = Color.white;
            }
        }
    }
}
