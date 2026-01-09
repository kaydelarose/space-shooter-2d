using UnityEngine;

public class HomingMissile : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 7f;
    [SerializeField] private float _rotateSpeed = 200f;
    [SerializeField] private float _lifeTime = 4f;
    [SerializeField] private float _maxTargetDistance = 20f;

    [SerializeField] private int _damage = 10;

    private Transform _currentTarget;
    private float _lifeTimer;

    void Start()
    {
        FindTarget();
    }

    void Update()
    {
        _lifeTimer += Time.deltaTime;
        if (_lifeTimer >= _lifeTime)
        {
            Destroy(gameObject);
            return;
        }

        if (_currentTarget == null)
        {
            FindTarget();

            if (_currentTarget == null)
            {
                transform.Translate(Vector3.up * _moveSpeed * Time.deltaTime);
                return;
            }
        }

        Vector3 direction = _currentTarget.position - transform.position;
        direction.Normalize();

        float rotateAmount = Vector3.Cross(direction, transform.up).z;
        float rotationStep = -rotateAmount * _rotateSpeed * Time.deltaTime;
        transform.Rotate(0f, 0f, rotationStep);

        transform.Translate(Vector3.up * _moveSpeed * Time.deltaTime);
    }

    private void FindTarget()
    {
        Enemy[] enemies = FindObjectsOfType<Enemy>();
        if (enemies == null || enemies.Length == 0)
        {
            _currentTarget = null;
            return;
        }

        Transform closest = null;
        float closestDistance = _maxTargetDistance;

        Vector3 missilePosition = transform.position;

        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i] == null) continue;

            float distance = Vector3.Distance(missilePosition, enemies[i].transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = enemies[i].transform;
            }
        }

        _currentTarget = closest;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {

        if (other.CompareTag("Enemy"))
        {
            Enemy enemy = other.GetComponent<Enemy>();

            if (enemy != null)
            {
                Destroy(enemy.gameObject);
            }

            Destroy(gameObject);
        }
    }
}
