using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DonenCember : MonoBehaviour
{
    public int hiz;

    void FixedUpdate()
    {
        transform.Rotate(0, 0, hiz * Time.deltaTime);
    }
}