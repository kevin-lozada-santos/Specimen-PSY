using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PushAway : MonoBehaviour
{
    GameObject target;
    Rigidbody targetRb;

    bool targetFound = false;

    [SerializeField] float initialPushSpeed = 5f;   // starting speed per push
    [SerializeField] float pushDecayRate = 2f;      // units/sec slowdown
    private float currentSpeed = 0f;                // decays to 0, reset each collision

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Interactible"))
        {
            target = collision.gameObject;
            targetRb = collision.rigidbody ?? target.GetComponent<Rigidbody>();
            targetRb.useGravity = true;

            currentSpeed = initialPushSpeed;  // <-- reset each time we collide
            targetFound = true;
        }
    }

    private void Update()
    {
        if (!targetFound || target == null) return;

        // Direction away from the player, ignoring Y axis
        Vector3 direction = target.transform.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f) return;
        direction.Normalize();

        // Move target
        Vector3 delta = direction * currentSpeed * Time.deltaTime;

        if (targetRb != null && !targetRb.isKinematic)
        {
            // Use physics-friendly movement if it has a Rigidbody
            targetRb.MovePosition(targetRb.position + delta);
        }
        else
        {
            // Fallback to transform if no Rigidbody
            target.transform.position += delta;
        }

        // Decay speed over time
        currentSpeed = Mathf.Max(0f, currentSpeed - pushDecayRate * Time.deltaTime);

        // Stop when speed is 0
        if (currentSpeed <= 0f)
        {
            targetRb.useGravity = false;
            targetFound = false;
            target = null;
            targetRb = null;
        }
    }
}
