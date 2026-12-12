using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;


[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField]
    private float _horizontalMoveSpeed = 0.1f;
    [SerializeField]
    private float _verticalMoveSpeed = 1f;
    [SerializeField]
    private float _timeBetweenJumps = 0.5f;
    private float _currentHorizontalMoveSpeed = 0.1f;
    private float _currentVerticalVelocity = 0f;
    private Vector2 _moveInput;
    private Rigidbody2D _rb;
    private bool _inWater = false;
    private bool _moveAllowed = true;
    private bool _jumpAvailable = true;


    // Grab components in Awake incase other scripts end up relying on us having assigned variables in Start
    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _currentHorizontalMoveSpeed = _horizontalMoveSpeed;
    }


    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Water"))
        {
            _inWater = true;
            _moveInput = new Vector2(_moveInput.x, 0);
            _ = StartJumpCoolDown();
        }
    }


    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Water"))
        {
            _inWater = false;
        }
    }


    public void AllowMove(bool allow)
    {
        _moveAllowed = allow;
        if (!_moveAllowed)
        {
            _moveInput.x = 0f;
            _rb.linearVelocity = new Vector2(0f, 0f);
        }
    }


    public void ChangeLocation(Vector3 newLocation)
    {
        this.gameObject.transform.position = newLocation;
    }


    public void ChangeMoveSpeed(float newMoveSpeed)
    {
        if (newMoveSpeed <= _horizontalMoveSpeed)
        {
            _currentHorizontalMoveSpeed = _horizontalMoveSpeed;
        }
        else
        {
            _currentHorizontalMoveSpeed = newMoveSpeed;
        }
    }


    public void JumpUsed()
    {
        Debug.Log(_inWater + " " + this.gameObject);
        if (!_moveAllowed || _inWater || !_jumpAvailable) { return; }
        _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, 0f);
        _rb.AddForce(Vector3.up * _verticalMoveSpeed, ForceMode2D.Impulse);
        _ = StartJumpCoolDown();
    }

    private async Task StartJumpCoolDown()
    {
        _jumpAvailable = false;
        await Awaitable.WaitForSecondsAsync(_timeBetweenJumps);
        _jumpAvailable = true;
    }


    public void UpdateMovement(float newXMove, float newYMove)
    {
        if (!_moveAllowed) { return; }
        _moveInput = new Vector2(newXMove * _currentHorizontalMoveSpeed, _moveInput.y);
    }


    void FixedUpdate()
    {
        _rb.linearVelocity = new Vector2(_moveInput.x, _rb.linearVelocity.y);
    }
}

