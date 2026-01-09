using UnityEngine;

public class EnemyLaser : MonoBehaviour, IShooter
{
    private float _fireRate = 3.0f;
    private float _canFire = -1;
    private float _nextFire;
    [SerializeField] private float _laserSpeed = 5;
    [SerializeField] private Transform _firePoint;
    [SerializeField]
    private int _damagePerHit = 3;
    [SerializeField]
    private GameObject _laserPrefab;

    void Awake()
    {
        if (_firePoint == null) _firePoint = transform;
        ScheduleNext();
    }

    public void Tick()
    {
        if (Time.time <= _canFire) return;
        {
            _fireRate = Random.Range(3f, 7f);
            _canFire = Time.time + _fireRate;
            GameObject enemyLaser = Instantiate(_laserPrefab, transform.position, Quaternion.identity);
            enemyLaser.transform.parent = null;
            Laser[] lasers = enemyLaser.GetComponentsInChildren<Laser>();

            for (int i = 0; i < lasers.Length; i++)
            {
                lasers[i].AssignEnemyLaser(_damagePerHit);
            }
        }
    }

    private void ScheduleNext()
    {
        _nextFire = Time.time + Random.Range(3f, 7f);
    }

}

public interface IShooter { void Tick(); }
