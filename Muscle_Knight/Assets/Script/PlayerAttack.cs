
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    public GameObject hitbox;

    private bool isAttacking = false;

    void Start()
    {
        hitbox.SetActive(false);
    }

    public void AttackRight(InputAction.CallbackContext context)
    {
        if (context.started && !isAttacking)
        {
            isAttacking = true;

            hitbox.transform.position = transform.position + new Vector3(1f, 0, 0);
            
            hitbox.SetActive(true);
        }

        if (context.canceled)
        {
            hitbox.SetActive(false);
            isAttacking = false;
        }
    }

    public void AttackLeft(InputAction.CallbackContext context)
    {
        if (context.started && !isAttacking)
        {
            isAttacking = true;

            hitbox.transform.position = transform.position + new Vector3(-1f, 0, 0);
            hitbox.SetActive(true);
        }

        if (context.canceled)
        {
            hitbox.SetActive(false);
            isAttacking = false;
        }
    }
}
