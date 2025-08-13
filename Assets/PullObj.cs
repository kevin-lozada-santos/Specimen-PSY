using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PullObj : MonoBehaviour
{
    GameObject target;
    bool targetFound = false;
    [SerializeField] float pullSpeed = 5f;
    private Rigidbody targetRb;

    private void Update()
    {
        if (!targetFound && GrabObj.myTargetObj != null)
        {
            target = GrabObj.myTargetObj;
            targetRb = target.GetComponent<Rigidbody>();
            targetRb.useGravity = false;
            targetFound = true;

        }

        else if (targetFound == true) { pullEffect(); }
    }

    void pullEffect()
    {   
        // Smoothly move the target toward the player
        target.transform.position = Vector3.Lerp(
            target.transform.position,
            transform.position,
            Time.deltaTime * pullSpeed
        );

        // Stop pulling when close enough
        if (Vector3.Distance(target.transform.position, transform.position) < 0.05f)
        {
            targetFound = false;
            target = null;
        }
    }
}
