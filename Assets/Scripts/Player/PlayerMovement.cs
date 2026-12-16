using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;


[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(PlayerStatus))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField]
    private float _horizontalMoveSpeed = 0.1f;
    [SerializeField]
    private float _verticalMoveSpeed = 1f;
    [SerializeField]
    private float _timeBetweenJumps = 0.5f;
    private PlayerStatus _playerStatus;
    private float _currentHorizontalMoveSpeed = 0.1f;
    private float _currentVerticalVelocity = 0f;
    private Vector2 _moveInput;
    private Rigidbody2D _rb;
    private bool _inWater = false;
    private bool _onLadder = false;
    private bool _moveAllowed = true;
    private bool _jumpAvailable = true;


    // Grab components in Awake incase other scripts end up relying on us having assigned variables in Start
    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _currentHorizontalMoveSpeed = _horizontalMoveSpeed;
        _playerStatus = this.gameObject.GetComponent<PlayerStatus>();
    }


    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Water"))
        {
            _inWater = true;
            _moveInput = new Vector2(_moveInput.x, 0);
            _ = StartJumpCoolDown();
        }
        else if (other.gameObject.CompareTag("Ladder"))
        {
            Debug.Log("On ladder");
            _onLadder = true;
        }
    }


    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Water"))
        {
            _inWater = false;
        }
        else if (other.gameObject.CompareTag("Ladder"))
        {
            Debug.Log("Off ladder");
            _onLadder = false; 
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

    public void UpdateAvailableStamina(int newStamina)
    {
        _playerStatus.ChangeMaxStamina(newStamina);
    }

    public void RevertAvailableStamina()
    {
        _playerStatus.RevertMaxStamina();
    }

    public void ChangeMoveSpeed(float newMoveSpeedMultiplier)
    {
        _currentHorizontalMoveSpeed = _horizontalMoveSpeed * newMoveSpeedMultiplier;
    }

    public void RevertMoveSpeed()
    {
        _currentHorizontalMoveSpeed = _horizontalMoveSpeed;
    }


    public void JumpUsed()
    {
        Debug.Log(_inWater + " " + this.gameObject);
        if (!_moveAllowed || _inWater || !_jumpAvailable || _playerStatus.OutOfStamina) { return; }
        _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, 0f);
        _rb.AddForce(Vector3.up * _verticalMoveSpeed, ForceMode2D.Impulse);
        _ = StartJumpCoolDown();
    }

    private async Task StartJumpCoolDown()
    {
        _jumpAvailable = false;
        _playerStatus.JumpUsed();
        await Awaitable.WaitForSecondsAsync(_timeBetweenJumps);
        _jumpAvailable = true;
    }


    public void UpdateMovement(float newXMove, float newYMove)
    {
        if (!_moveAllowed) { return; }
        if (_onLadder)
        {
            _moveInput = new Vector2(newXMove, newYMove).normalized;
            _moveInput = new Vector2(_moveInput.x * _currentHorizontalMoveSpeed, _moveInput.y * _verticalMoveSpeed);
        }
        else 
        {
            _moveInput = new Vector2(newXMove * _currentHorizontalMoveSpeed, _moveInput.y);
        }
    }


    void FixedUpdate()
    {
        // Ladder is next update
        //float yVelocity = _onLadder ? _moveInput.y + _rb.linearVelocity.y : _rb.linearVelocity.y;
        _rb.linearVelocity = new Vector2(_moveInput.x, _rb.linearVelocity.y);
    }
}

