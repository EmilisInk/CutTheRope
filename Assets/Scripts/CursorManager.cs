using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CursorManager : MonoBehaviour
{
    public Transform cursor;

    private bool IsActive = false;
    private Rigidbody2D rb;



    void Start()
    {
        cursor.gameObject.SetActive(false);
        rb = cursor.GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            cursor.position = MouseToWorld();
            cursor.gameObject.SetActive(true);
            IsActive = true;
        }

        if (Input.GetMouseButtonUp(0))
        {
            cursor.gameObject.SetActive(false);
            IsActive = false;
        }
    }

    private void FixedUpdate()
    {
        if (IsActive)
        {
            rb.MovePosition(MouseToWorld());
        }
    }

    Vector3 MouseToWorld()
    {
        var position = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        position.z = 0;
        return position;
    }
}
