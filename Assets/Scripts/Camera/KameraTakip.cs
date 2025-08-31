using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KameraTakip : MonoBehaviour
{
    public Transform hedef;
    [SerializeField] float takipYumusakligi = 0.05f;
    [SerializeField] float offsetY = 2.5f;

    // Kamera iþlemlerinde genelde fixedUpdate kullanýlýr.
    private void FixedUpdate()
    {
        transform.position = Vector3.Lerp(transform.position, 
            new Vector3(transform.position.x, hedef.position.y +
            offsetY, transform.position.z), takipYumusakligi);
    }
}
