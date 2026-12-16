using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerStatus : MonoBehaviour
{
    [SerializeField]
    private PlayerUI _ui;
    [SerializeField]
    private int _health = 100;
    [SerializeField]
    private float _staminaRefreshRate = 2f;
    [SerializeField]
    private int _originalStamina = 3;
    private int _stamina = 3;
    private int _maxStamina = 3;
    private float _currentTime = 0f;
    public bool NeedStaminaRefreshed {get => _stamina != _maxStamina; } 
    public bool OutOfStamina { get => _stamina == 0; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _ui.ChangeHealthValue(_health);
    }

    void Update()
    {
        if (!NeedStaminaRefreshed) { return; }
        _currentTime += Time.deltaTime;
        if (_currentTime >= _staminaRefreshRate)
        {
            _stamina++;
            _currentTime = 0f;
            _ui.ChangeStaminaValue(_stamina, _originalStamina);
        }
    }

    public void ChangeMaxStamina(int newStamina)
    {
        _maxStamina = newStamina;
    }

    public void RevertMaxStamina()
    {
        _maxStamina = _originalStamina;
        _stamina = Mathf.Min(_stamina, _maxStamina);
        _ui.ChangeStaminaValue(_stamina, _originalStamina);
    }

    public void JumpUsed()
    {
        _stamina--;
        _ui.ChangeStaminaValue(_stamina, _originalStamina);
    }

    public void DealDamage(int damage)
    {
        _health -= damage;
        _ui.ChangeHealthValue(_health);
        if (_health <= 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
