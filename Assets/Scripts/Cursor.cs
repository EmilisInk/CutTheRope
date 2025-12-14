using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cursor : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.CompareTag("Rope"))
        {
            Destroy(other.gameObject.GetComponent<Joint2D>());
            
        }

    }
}
