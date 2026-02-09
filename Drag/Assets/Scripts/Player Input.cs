using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerInput : MonoBehaviour
{
    [SerializeField] private Player _plyer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnHorizantalMovement(InputAction.CallbackContext context)
    {
        var direction = context.ReadValue<Vector2>();
        _plyer.SetDirection(direction);
    }

    // Update is called once per frame
    
}
