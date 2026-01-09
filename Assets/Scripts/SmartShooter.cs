using UnityEngine;

public class SmartShooter : MonoBehaviour, IShooter
{
    [SerializeField] private GameObject _laserPrefab;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private float _behindPaddingY = 0.2f;      
    [SerializeField] private float _horizontalTolerance = 1.5f; 
    [SerializeField] private int _damagePerHit = 3;

    private Player _player;
    private Enemy _enemy;
    private bool _hasShot; 

    void Start()
    {
        _player = GameObject.Find("Player").GetComponent<Player>();
        _enemy = GetComponent<Enemy>();

        if (_firePoint == null)
        {
            _firePoint = transform;
        }
    }

    public void Tick()
    {
        if (_player == null) return;
        if (_enemy != null && _enemy.IsDying) return;
        if (_hasShot) return; 

        Vector3 enemyPosition = transform.position;
        Vector3 playerPosition = _player.transform.position;

        bool isBehindPlayer = enemyPosition.y < (playerPosition.y - _behindPaddingY);
        if (!isBehindPlayer) return;

        float horizontalDistance = Mathf.Abs(enemyPosition.x - playerPosition.x);
        if (horizontalDistance > _horizontalTolerance) return;

        FireBackshot();
        _hasShot = true; 
    }

    private void FireBackshot()
    {
        if (_laserPrefab == null) return;

        GameObject laserObject = Instantiate(_laserPrefab, _firePoint.position, Quaternion.identity);

        Laser laserComponent = laserObject.GetComponent<Laser>();
        if (laserComponent != null)
        {
            laserComponent.AssignEnemyBackShotLaser(_damagePerHit);
        }
    }
}
