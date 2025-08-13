using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrabbMe : MonoBehaviour
{
    bool isGrabbed = false;
    public GameObject myLine;
    [SerializeField] float followSpeed = 5f;

    void Update()
    {
        if (isGrabbed && myLine != null)
        {
            Vector3 currentPos = transform.position;
            Vector3 targetPos = myLine.transform.position;

            // Follow X and Y only; keep original Z
            Vector3 desiredPos = new Vector3(targetPos.x, targetPos.y, currentPos.z);

            // Smooth follow
            transform.position = Vector3.Lerp(currentPos, desiredPos, Time.deltaTime * followSpeed);
        }
        else if (myLine == null) { isGrabbed = false; }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Line"))
        {
            isGrabbed = true;
        }
    }
}
