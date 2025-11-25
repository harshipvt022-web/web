using UnityEngine;

namespace TurboDrift.Core
{
    public class InputManager : MonoBehaviour
    {
        public static InputManager Instance { get; private set; }

        public float Horizontal { get; private set; }
        public float Vertical { get; private set; }
        public bool Handbrake { get; private set; }

        [Header("Settings")]
        [SerializeField] private bool useTilt = false;
        [SerializeField] private float tiltSensitivity = 2.0f;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Update()
        {
            // Keyboard Input (Editor / Desktop)
            float keyboardHorizontal = Input.GetAxis("Horizontal");
            float keyboardVertical = Input.GetAxis("Vertical");
            bool keyboardHandbrake = Input.GetKey(KeyCode.Space);

            // Mobile Input
            float mobileHorizontal = 0f;
            if (useTilt)
            {
                mobileHorizontal = Input.acceleration.x * tiltSensitivity;
            }
            else
            {
                // Touch controls logic would go here (e.g., on-screen buttons)
                // For now, we'll rely on keyboard or tilt
            }

            // Combine inputs
            Horizontal = Mathf.Clamp(keyboardHorizontal + mobileHorizontal, -1f, 1f);
            Vertical = Mathf.Clamp(keyboardVertical, -1f, 1f); // Auto-accelerate could be an option later
            Handbrake = keyboardHandbrake;
        }

        public void SetTiltControl(bool enabled)
        {
            useTilt = enabled;
        }
    }
}
