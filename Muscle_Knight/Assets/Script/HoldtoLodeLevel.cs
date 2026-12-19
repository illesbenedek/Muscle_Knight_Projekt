using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HoldtoLodeLevel : MonoBehaviour
{
    public float holdDuration = 1f;
    public Image fillcircle;

    private float holdTimer = 0;
    private bool isHolding = false;

    public static event Action OnHoldComplite;




    // Update is called once per frame
    void Update()
    {
        if (isHolding)
        {
            holdTimer += Time.deltaTime;
            fillcircle.fillAmount = holdTimer / holdDuration;

            if (holdTimer >= holdDuration)
            {
                if (OnHoldComplite != null)
                {
                    OnHoldComplite.Invoke();
                }
                ResetHoldig();



            }
        }

    }


    public void OnHold(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            isHolding = true;
        }
        else if (context.canceled)
        {
            ResetHoldig();
        }
    }


    public void ResetHoldig()
    {
        isHolding = false;
        holdTimer = 0;
        fillcircle.fillAmount = 0;
    }

}