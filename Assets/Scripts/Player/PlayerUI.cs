using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerUI : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI _healthText;
    [SerializeField]
    private Image _staminaFill;

    public void ChangeHealthValue(int newHealth)
    {
        _healthText.text = $"Health: {newHealth}";
    }

    public void ChangeStaminaValue(int newStamina)
    {
        float newFillAmount = newStamina switch 
        {
            3 => 1f,
            2 => .66f,
            1 => .33f,
            _ => 0f
        };
        _staminaFill.fillAmount = newFillAmount;
    }
}
