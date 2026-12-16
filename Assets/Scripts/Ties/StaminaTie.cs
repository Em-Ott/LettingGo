using UnityEngine;

// Currently does nothing other than provide distance
public class StaminaTie : ATie
{
    [SerializeField]
    private float _speedMultiplierWithTie = 0.5f;
    [SerializeField]
    private int _staminaWithTie = 4;

    protected override void Start()
    {
    }

    public override void TieClicked(Transform t)
    {
        PlayerTies.Instance.RevertMoveSpeed();
        PlayerTies.Instance.RevertAvailableStamina();
    }

    public override void FormTie()
    {
        PlayerTies.Instance.UpdatePlayerSpeed(_speedMultiplierWithTie);
        PlayerTies.Instance.UpdateAvailableStamina(_staminaWithTie);
    }

    protected override void OnDestroy()
    {
        Debug.Log("trying to destroy");
        //PlayerTies.Instance.UpdatePlayerSpeed(0f);
    }
}