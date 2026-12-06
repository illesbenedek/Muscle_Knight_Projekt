using Unity.VisualScripting;
using UnityEngine;

public class Collector : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        IItem item = collision.GetComponent<IItem>(); //ha a collison nem IItem akkor null értéke van az "item"-nak
        if(item != null)
        {
            item.Collect();
        }
    }
}
