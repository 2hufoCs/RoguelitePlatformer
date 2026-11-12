using UnityEngine;
using UnityEngine.InputSystem;

public class InputController : MonoBehaviour {

        public Vector2 Move;
        public Trigger IsJumping;
        public Trigger IsAttacking;
        public Trigger IsBlocking;

        public void OnMove(InputAction.CallbackContext value) {
                Move = value.ReadValue<Vector2>();
                if (value.performed) GetComponent<SpriteRenderer>().flipX = Move.x < 0;
        }

        public void OnJump(InputAction.CallbackContext value)
        {
                if (value.performed) IsJumping.Launch();
        }

        public void OnAttack(InputAction.CallbackContext value) {
                if (value.performed) IsAttacking.Launch();
        }

        public void OnBlock(InputAction.CallbackContext value)
        {
                if (value.performed) IsBlocking.Launch();
        }
}