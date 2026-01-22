using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FaceCamera : MonoBehaviour
{
    private Transform localTrans;

    public Camera facingCamera;

    private void Start()
    {
        //get reference to main camera
        facingCamera = Camera.main;
        localTrans = GetComponent<Transform>();
    }

    private void LateUpdate()
    {
        if (facingCamera)
        {
            localTrans.LookAt(2 * localTrans.position - facingCamera.transform.position);
        }
    }
}
