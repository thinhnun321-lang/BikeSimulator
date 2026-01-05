
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerExample : MonoBehaviour
{
    public SerialToVirtualInputWrapper inputWrapper;
    public float speed = 5f;

    void Update()
    {
        float h = inputWrapper.GetAxis("Horizontal");
        float v = inputWrapper.GetAxis("Vertical");
        Vector3 dir = new Vector3(h, 0f, v);
        if (dir.sqrMagnitude > 1f) dir = dir.normalized;
        transform.Translate(dir * speed * Time.deltaTime);
    }
}
