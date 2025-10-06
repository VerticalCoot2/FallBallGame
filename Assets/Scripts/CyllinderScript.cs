using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CyllinderScript : MonoBehaviour
{
    void Update()
    {
        transform.Rotate(new Vector3(0, -150f * Input.GetAxis("Mouse X") * Time.deltaTime, 0));
    }
}
