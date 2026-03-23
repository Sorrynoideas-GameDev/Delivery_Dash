using NUnit.Framework;
using UnityEngine;
using TMPro;

public class Collision : MonoBehaviour
{

    bool hasPackage;
    [SerializeField] float delay = 0.1f;
    [SerializeField] TMP_Text picking;
    [SerializeField] TMP_Text delivering;

    void Start()
    {
        picking.gameObject.SetActive(false);
        delivering.gameObject.SetActive(false);
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Package") && !hasPackage)
        {
           picking.gameObject.SetActive(true);
           delivering.gameObject.SetActive(false);
           hasPackage = true;
           Destroy(collision.gameObject, delay);
        }

        if(collision.CompareTag("Customer") && hasPackage)
        {
            picking.gameObject.SetActive(false);
            delivering.gameObject.SetActive(true);
            hasPackage = false;
        }
    }
}
