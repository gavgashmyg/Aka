using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float _speed = 5;
    [SerializeField] private float _jump = 5;
    [SerializeField] private Nogi _nogi;
    private Vector2 _direction;
    private Rigidbody2D _rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }
    private bool IsGrounded()
    {
        Debug.Log(_nogi.IsTouch);
        return _nogi.IsTouch;
    }
    public void SetDirection(Vector2 direction)
    {
        _direction = direction;
    }

    public void FixedUpdate()
    {
        _rb.linearVelocity = new Vector2(_direction.x*_speed,_rb.linearVelocityY);
        bool isJumping = _direction.y > 0;
        if (isJumping && IsGrounded()) 
        {
            _rb.AddForce(Vector2.up * _jump, ForceMode2D.Impulse); 
        }
    }
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
