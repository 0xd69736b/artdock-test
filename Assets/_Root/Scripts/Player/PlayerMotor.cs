using Core.Player.Input;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;
using Zenject;

namespace Core.Player
{

    [RequireComponent(typeof(CharacterController), typeof(NetworkTransform))]
    public class PlayerMotor : NetworkBehaviour
    {
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private float walkSpeed = 4.5f, sprintSpeed = 7f, jumpHeight = 1.1f, gravity = -20f;
        [SerializeField] private float lookSensitivity = 0.08f, maxPitch = 85f;
        [SerializeField] private CharacterController controller;
        
        private IPlayerInput input;
        private float pitch, verticalVelocity;

        [Inject]
        private void Construct(IPlayerInput input)
        {
            this.input = input;
        }

        private void Update()
        {
            if (!IsSpawned || !IsOwner) 
                return;

            Look();
            Move();
        }

        private void Look()
        {
            Vector2 delta = input.LookDelta * lookSensitivity;
            transform.Rotate(0f, delta.x, 0f, Space.Self);
            pitch = Mathf.Clamp(pitch - delta.y, -maxPitch, maxPitch);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        private void Move()
        {
            Vector2 move = input.Move;
            Vector3 direction = Vector3.ClampMagnitude(transform.right * move.x + transform.forward * move.y, 1f);
            float speed = input.SprintHeld ? sprintSpeed : walkSpeed;

            if (controller.isGrounded)
            {
                if (verticalVelocity < 0f) 
                    verticalVelocity = -2f;

                if (input.JumpPressed) 
                    verticalVelocity = Mathf.Sqrt(2f * jumpHeight * -gravity);
            }

            verticalVelocity += gravity * Time.deltaTime;
            controller.Move((direction * speed + Vector3.up * verticalVelocity) * Time.deltaTime);
        }

        private void OnValidate()
        {
            if (controller == null)
                controller = GetComponent<CharacterController>();
        }
    }
}