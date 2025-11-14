using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BusMove : MonoBehaviour
{
    public int busSpeed = 5;
    public Vector3 direction = Vector3.left;

    void Update()
    {
        transform.position += direction.normalized * busSpeed * Time.deltaTime;
    }
}
