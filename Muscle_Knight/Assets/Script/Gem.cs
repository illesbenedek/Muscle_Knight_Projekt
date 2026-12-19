using System;
using UnityEngine;

public class Gem : MonoBehaviour, IItem
{
    public static event Action<int> OnGemCollect;
    public int worth = 5;
    public void Collect()
    {
        if (OnGemCollect != null)
        {
            OnGemCollect.Invoke(worth);
        }
        Destroy(gameObject);
    }
}