using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerUI : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI _healthText;
    [SerializeField]
    private Image _staminaFill;
    [SerializeField]
    private Image _secondaryStaminaFill;

    public void ChangeHealthValue(int newHealth)
    {
        _healthText.text = $"Health: {newHealth}";
    }

    public void ChangeStaminaValue(int newStamina, int totalStamina)
    {
        Debug.Log($"Changing stamina to {newStamina}");
        float newFillAmount = (float) newStamina/(float)totalStamina;
        if (newFillAmount > 1f)
        {
            _staminaFill.fillAmount = 1f;
            _secondaryStaminaFill.fillAmount = (float) (newStamina - totalStamina)/(float) totalStamina;
        }
        else 
        {
            _staminaFill.fillAmount = newFillAmount;
            _secondaryStaminaFill.fillAmount = 0f;
        }
    }
}
