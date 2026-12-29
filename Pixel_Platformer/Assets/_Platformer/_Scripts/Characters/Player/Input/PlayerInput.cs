using System;
using UnityEngine;

namespace PixelPlatformer
{
    public class PlayerInput : MonoBehaviour
    {
        private bool _inputEnabled = true;
        private float _moveInput;

        public float MoveInput
        {
            get
            {
                if (_inputEnabled)
                {
                    return _moveInput;
                }

                return 0; // avoid returning 1 or -1 if input disabled while pressing move keys
            }
        }

        public bool InputEnabled { get { return _inputEnabled; } set { _inputEnabled = value; } }

        public event Action OnJumpPerformed;
        public event Action OnJumpCanceled;

        private void Update()
        {
            if (!InputEnabled) return;

            ReadKeyboardInput();
        }

        private void ReadKeyboardInput()
        {
            _moveInput = Input.GetAxisRaw("Horizontal");

            if (Input.GetButtonDown("Jump"))
            {
                OnJumpPerformed?.Invoke();
            }

            if (Input.GetButtonUp("Jump"))
            {
                OnJumpCanceled?.Invoke();
            }
        }
    }
}