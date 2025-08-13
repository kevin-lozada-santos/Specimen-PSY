using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrabObj : MonoBehaviour
{
    bool isGrabbed = false;
    [SerializeField] float followSpeed = 5f;
    public static GameObject myTargetObj;
    private Rigidbody targetRb;

    void Update()
    {
        if (isGrabbed && myTargetObj != null)
        {
            Vector3 currentPos = myTargetObj.transform.position;
            Vector3 targetPos = transform.position;

            // Follow X and Y only; keep original Z
            Vector3 desiredPos = new Vector3(targetPos.x, targetPos.y, currentPos.z);

            // Smooth follow
            myTargetObj.transform.position = Vector3.Lerp(currentPos, desiredPos, Time.deltaTime * followSpeed);
        }
        else if (myTargetObj == null) { isGrabbed = false; }
    }
    private void OnDisable()
    {
        isGrabbed = false;
        //myTargetObj = null;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Interactible"))
        {
            myTargetObj = other.gameObject;
            targetRb = myTargetObj.GetComponent<Rigidbody>();
            isGrabbed = true;
            targetRb.useGravity = false;
        }
    }
}
