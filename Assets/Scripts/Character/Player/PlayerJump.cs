using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerJump : MonoBehaviour
{
    // V = V0 + a*t

    [SerializeField] private float interval;
    [SerializeField] private float startJumpSpeed;
    [SerializeField] private float accelerationShift;

    private Rigidbody2D _rigidBody;
    private Vector2 _ySpeed;
    private float _timer;
    private bool _isJump;

    private void Awake()
    {
        _rigidBody = GetComponent<Rigidbody2D>();

        _isJump = false;
    }

    private void Start()
    {
        _rigidBody.linearVelocity = new Vector2(_rigidBody.linearVelocityX, -1);
    }

    private void Update()
    {
        _timer += Time.deltaTime;

        while (_timer >= interval && _isJump == true)
        {
            _timer -= interval;
            _ySpeed.y -= accelerationShift;
            _rigidBody.linearVelocity = new Vector2(_rigidBody.linearVelocityX, _ySpeed.y);
        }
    }

    private void OnJump(InputValue value)
    {
        if (_isJump == false)
        {
            _rigidBody.linearVelocity = new Vector2(_rigidBody.linearVelocityX, _ySpeed.y);

            _timer = 0;
            _isJump = true;
            _ySpeed.y = startJumpSpeed;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        _isJump = false;
        _timer = 0;
    }
}
