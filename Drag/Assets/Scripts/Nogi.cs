using UnityEngine;

public class Nogi : MonoBehaviour
{
    [SerializeField] private LayerMask _groundLayer;
    private Collider2D _collider;
    public bool IsTouch;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        _collider = GetComponent<Collider2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
     
        IsTouch = _collider.IsTouchingLayers(_groundLayer);
       
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
       
        IsTouch = _collider.IsTouchingLayers(_groundLayer);
    }
}
