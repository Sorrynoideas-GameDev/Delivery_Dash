using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class Driver : MonoBehaviour
{
    [SerializeField] float SteerSpeed = 430f;
    [SerializeField] float currentSpeed = 15f;
    [SerializeField] float BoostSpeed = 30f;
    [SerializeField] float SlowSpeed = 15f;
    [SerializeField] TMP_Text boosttext;

    void Start()
    {
        boosttext.gameObject.SetActive(false);
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Boost"))
        {
            currentSpeed = BoostSpeed;
            boosttext.gameObject.SetActive(true);
            Destroy(collision.gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        currentSpeed = SlowSpeed;
        boosttext.gameObject.SetActive(false);
    }
    void Update()
    {
        float move = 0f;
        float steer = 0f;
        
        if (Keyboard.current.wKey.isPressed)
        {
            move = 0.35f;
        }

        else if (Keyboard.current.sKey.isPressed)
        {
            move = -0.35f;
        }
        
        if (Keyboard.current.aKey.isPressed)
        {
            steer = 0.35f;
        }

        else if (Keyboard.current.dKey.isPressed)
        {
            steer = -0.35f;
        }

        float moveAmount = move*currentSpeed*Time.deltaTime;
        float steerAmount = steer*SteerSpeed*Time.deltaTime;

        transform.Rotate(0,0,steerAmount);
        transform.Translate(0,moveAmount,0);
    }
}
