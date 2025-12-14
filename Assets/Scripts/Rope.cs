using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rope : MonoBehaviour
{
    public GameObject circlePrefab;
    public Transform pin;
    public Transform candy;

    public float circleSpacing = 0.5f;

    private void Update()
    {
        float distance = Vector3.Distance(pin.position, candy.position);
        Vector3 dir = (candy.position - pin.position).normalized;
    }
}
