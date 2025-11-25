using UnityEngine;

namespace TurboDrift.Core
{
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0, 5, -8);
        [SerializeField] private float smoothSpeed = 5f;
        [SerializeField] private float lookSpeed = 10f;

        private void FixedUpdate()
        {
            if (target == null) return;

            // Follow position
            Vector3 desiredPosition = target.position + target.TransformDirection(offset);
            desiredPosition.y = target.position.y + offset.y; // Keep height relative to world, not car rotation
            
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.fixedDeltaTime);
            transform.position = smoothedPosition;

            // Look at target
            Quaternion targetRotation = Quaternion.LookRotation(target.position - transform.position);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, lookSpeed * Time.fixedDeltaTime);
        }
    }
}
