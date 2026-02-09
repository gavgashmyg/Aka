using UnityEngine;
using UnityEngine.InputSystem;
public class Pricel : MonoBehaviour
{
    void Update()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
       // Для 2D-плоскости
        transform.position = mousePos;
    }
}
