using UnityEngine;
using TurboDrift.Core;

namespace TurboDrift.Car
{
    [RequireComponent(typeof(Rigidbody))]
    public class CarController : MonoBehaviour
    {
        [Header("Car Settings")]
        [SerializeField] private float maxSpeed = 20f;
        [SerializeField] private float acceleration = 10f;
        [SerializeField] private float turnSpeed = 50f;
        [SerializeField] private float driftFactor = 0.95f; // 1 = no drift, < 1 = slippery
        [SerializeField] private float drag = 0.98f;

        [Header("Visuals")]
        [SerializeField] private Transform model;
        [SerializeField] private float maxWheelTurnAngle = 30f;
        [SerializeField] private Transform[] frontWheels;

        private Rigidbody rb;
        private float currentSpeed;
        private float driftAngle;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            rb.centerOfMass = new Vector3(0, -0.5f, 0); // Lower center of mass to prevent flipping
        }

        private void FixedUpdate()
        {
            if (InputManager.Instance == null) return;

            float moveInput = InputManager.Instance.Vertical;
            float turnInput = InputManager.Instance.Horizontal;
            bool handbrake = InputManager.Instance.Handbrake;

            Move(moveInput, handbrake);
            Turn(turnInput, handbrake);
            ApplyDrift();
        }

        private void Move(float input, bool handbrake)
        {
            // Acceleration
            if (handbrake)
            {
                currentSpeed = Mathf.Lerp(currentSpeed, 0, Time.fixedDeltaTime * 2f);
            }
            else
            {
                currentSpeed = Mathf.Lerp(currentSpeed, input * maxSpeed, Time.fixedDeltaTime * acceleration);
            }

            // Apply forward force relative to where the car is facing
            Vector3 velocity = transform.forward * currentSpeed;
            velocity.y = rb.velocity.y; // Keep gravity
            rb.velocity = Vector3.Lerp(rb.velocity, velocity, Time.fixedDeltaTime * 5f);
        }

        private void Turn(float input, bool handbrake)
        {
            float targetTurn = input * turnSpeed * Time.fixedDeltaTime;
            
            // Increase turn speed when drifting/handbraking
            if (handbrake) targetTurn *= 1.5f;

            // Only turn if moving
            if (Mathf.Abs(currentSpeed) > 0.1f)
            {
                transform.Rotate(0, targetTurn * Mathf.Sign(currentSpeed), 0);
            }

            // Visual wheel turning
            if (frontWheels != null)
            {
                foreach (var wheel in frontWheels)
                {
                    wheel.localRotation = Quaternion.Euler(0, input * maxWheelTurnAngle, 0);
                }
            }
        }

        private void ApplyDrift()
        {
            // Simple arcade drift: reduce sideways velocity
            Vector3 localVelocity = transform.InverseTransformDirection(rb.velocity);
            localVelocity.x *= driftFactor;
            rb.velocity = transform.TransformDirection(localVelocity);
            
            // Visual drift (tilt body)
            if (model != null)
            {
                float turnInput = InputManager.Instance.Horizontal;
                float targetTilt = -turnInput * 5f; // Tilt opposite to turn
                model.localRotation = Quaternion.Lerp(model.localRotation, Quaternion.Euler(0, 0, targetTilt), Time.fixedDeltaTime * 5f);
            }
        }
    }
}
