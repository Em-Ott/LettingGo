using UnityEngine;

/*
Coal Spirit Behavior:
If not aggro (enemy is not within 10) then does something cute (bounces in place).
If aggro go toward enemy!!!
Unless cliff (to add)
*/
public class CoalSpirit : MonoBehaviour
{
    [SerializeField]
    private float _detectionRange;
    [SerializeField]
    private float _forgettingRange;
    [SerializeField]
    private float _moveSpeed = 3f;
    [SerializeField] 
    private float _groundCheckDistance = 1f;
    [SerializeField]
    private LayerMask _groundLayer;
    [SerializeField]
    private Collider2D _collider;
    private Transform _enemyInRange;
    private Rigidbody2D _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (_enemyInRange != null)
        {
            float distance = Vector3.Distance(transform.position, _enemyInRange.position);
            if (distance >= _forgettingRange) { _enemyInRange = null; return; }

            // Move toward enemy
            MoveTowardsPlayer();

            return;
        }

        // To Do: Maybe have separate layer for different targets
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            _detectionRange
        );

        foreach (Collider2D hit in hits)
        {
            if (hit.tag == "Player")
            {
                _enemyInRange = hit.transform;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (_enemyInRange == null || !PlayerTies.Instance.TeleportationTieCausingAggro)
        {
            return;
        }

        if (other.gameObject.CompareTag("Player"))
        {
            other.gameObject.GetComponent<PlayerStatus>().DealDamage(5);
        }
    }

    private void MoveTowardsPlayer()
    {
        if (!PlayerTies.Instance.TeleportationTieCausingAggro) { return; }
        float oldPosY = _rb.position.y;
        Vector2 newPosition = Vector2.MoveTowards(
            _rb.position,
            _enemyInRange.position,
            _moveSpeed * Time.fixedDeltaTime
        );

        newPosition.y = oldPosY;

        float directionX = Mathf.Sign(newPosition.x - _rb.position.x);

        // Offset toward the direction of movement
        float horizontalOffset = _collider.bounds.extents.x * directionX;

        // Start at the bottom and leading edge of the collider
        Vector2 rayOrigin = newPosition + new Vector2(
            horizontalOffset,
            -_collider.bounds.extents.y
        );

        RaycastHit2D hit = Physics2D.Raycast(
            rayOrigin,
            Vector2.down,
            _groundCheckDistance,
            _groundLayer
        );

        Debug.DrawRay(
            rayOrigin,
            Vector2.down * _groundCheckDistance,
            hit.collider != null ? Color.green : Color.red
        );

        // Did Not Hit Ground
        if (hit.collider == null)
        {
            Debug.Log("Elevation change, floor not below");
            return; 
        }

        _rb.MovePosition(newPosition);
    }

}
