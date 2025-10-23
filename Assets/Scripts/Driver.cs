using TMPro;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class Driver : MonoBehaviour
{
    [SerializeField] float currentSpeed = 5f;
    [SerializeField] float steerSpeed = 200f;
    [SerializeField] float boostSpeed = 10f;
    [SerializeField] float regularSpeed = 5f;

    [SerializeField] TMP_Text boostText;

    void Start()
    {
        boostText.gameObject.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Boost"))
        {
            currentSpeed = boostSpeed;
            boostText.gameObject.SetActive(true);
            Destroy(collision.gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Collider"))
        {
            currentSpeed = regularSpeed;
            boostText.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        float move = 0;
        float steer = 0;

        if ((Keyboard.current.wKey.isPressed) & (Keyboard.current.sKey.isPressed))
        {
            move = 0;
        }
        else
        {
            if (Keyboard.current.wKey.isPressed)
            {
                move = 1f;
            }

            if (Keyboard.current.sKey.isPressed)
            {
                move = -1f;
            }
        }

        if ((Keyboard.current.aKey.isPressed) & (Keyboard.current.dKey.isPressed))
        {
            steer = 0;
        }
        else
        {
            if (Keyboard.current.aKey.isPressed)
            {
                steer = 1f;
            }

            if (Keyboard.current.dKey.isPressed)
            {
                steer = -1f;
            }
        }

        float moveAmount = move * currentSpeed * Time.deltaTime;
        float steerAmount = steer * steerSpeed * Time.deltaTime;

        transform.Translate(0, moveAmount, 0);
        transform.Rotate(0, 0, steerAmount);


    }

}
