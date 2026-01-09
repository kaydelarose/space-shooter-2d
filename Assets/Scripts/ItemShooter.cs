using UnityEngine;

public class ItemShooter : MonoBehaviour, IShooter
{
    [SerializeField] private GameObject _laserPrefab;
    [SerializeField] private Transform _firePoint;

    [SerializeField] private float _fireRate = 0.8f;
    [SerializeField] private float _maxDetectDistance = 8f;
    [SerializeField] private float _horizontalTolerance = 1.0f;

    [SerializeField] private int _damagePerHit = 3;
    [SerializeField] private string _itemTag = "Powerup";

    private float _nextFireTime;
    private Enemy _enemy;

    void Start()
    {
        _enemy = GetComponent<Enemy>();

        if (_firePoint == null)
        {
            _firePoint = transform;
        }

        _nextFireTime = Time.time + _fireRate;
    }
    

    public void Tick()
    {
        if (_enemy != null && _enemy.IsDying) return;
        if (Time.time < _nextFireTime) return;

        GameObject targetItem = FindClosestItem();
        if (targetItem == null) return;

        FireAtItem();
        _nextFireTime = Time.time + _fireRate;
    }

    private GameObject FindClosestItem()
    {
        GameObject[] items = GameObject.FindGameObjectsWithTag(_itemTag);
        if (items == null || items.Length == 0) return null;

        GameObject closestItem = null;
        float closestDistance = _maxDetectDistance;

        Vector3 enemyPosition = transform.position;

        for (int i = 0; i < items.Length; i++)
        {
            GameObject item = items[i];
            Vector3 itemPosition = item.transform.position;

            bool isInFront = itemPosition.y < enemyPosition.y;
            if (!isInFront) continue;

            float verticalDistance = enemyPosition.y - itemPosition.y;
            if (verticalDistance > _maxDetectDistance) continue;

            float horizontalDistance = Mathf.Abs(enemyPosition.x - itemPosition.x);
            if (horizontalDistance > _horizontalTolerance) continue;

            if (verticalDistance < closestDistance)
            {
                closestDistance = verticalDistance;
                closestItem = item;
            }
        }
        return closestItem;
    }

    private void FireAtItem()
    {
        if (_laserPrefab == null) return;
        GameObject laserObject = Instantiate(_laserPrefab, _firePoint.position, Quaternion.identity);

        Laser laserComponent = laserObject.GetComponent<Laser>();
        if (laserComponent != null)
        {
            laserComponent.AssignEnemyItemHunterLaser(_damagePerHit);
        }
    }

}
