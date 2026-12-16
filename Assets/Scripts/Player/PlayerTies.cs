using UnityEngine;

public class PlayerTies : MonoBehaviour
{
    [SerializeField]
    private PlayerMovement _playerMove;
    // To do: Change to use action callbacks
    // May be worth having PlayerStatus ref as well for health/stam. changes
    public bool TeleportationTieCausingAggro = true;
    public static PlayerTies Instance { get; private set; }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("Multiple TurnManagers found; destroying the duplicate.");
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void ChangePlayerLocation(Transform transform)
    {
        _playerMove.ChangeLocation(transform.position);
    }

    public void UpdateAvailableStamina(int newStamina)
    {
        _playerMove.UpdateAvailableStamina(newStamina);
    }

    public void RevertAvailableStamina()
    {
        _playerMove.RevertAvailableStamina();
    }

    public void UpdatePlayerSpeed(float newMoveSpeedMultiplier)
    {
        _playerMove.ChangeMoveSpeed(newMoveSpeedMultiplier);
    }

    public void RevertMoveSpeed()
    {
        _playerMove.RevertMoveSpeed();
    }
}
