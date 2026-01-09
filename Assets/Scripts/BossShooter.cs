using UnityEngine;

public class BossShooter : MonoBehaviour, IShooter
{
    [SerializeField] private Transform _firePoint;

    [SerializeField] private GameObject _bossLaserPrefab;
    [SerializeField] private float _bossLaserRate = 1.0f;

    [SerializeField] private GameObject _bossAOEPrefab;
    [SerializeField] private float _bossAOERate = 4.0f;

    [SerializeField] private float _aoeYOffset = -1.5f;

    private float _nextLaserTime;
    private float _nextAOETime;

    private Boss _boss;
    private Player _player;

    void Start()
    {
        _boss = GetComponent<Boss>();
        _player = GameObject.Find("Player").GetComponent<Player>();

        if (_firePoint == null) _firePoint = transform;

        _nextLaserTime = Time.time + _bossLaserRate;
        _nextAOETime = Time.time + _bossAOERate;
    }

    public void Tick()
    {
        if (_boss != null && _boss.IsDying) return;

        float time = Time.time;

        if (_bossLaserPrefab != null && time >= _nextLaserTime)
        {
            FireBossLaser();
            _nextLaserTime = time + _bossLaserRate;
        }

        if (_bossAOEPrefab != null && time >= _nextAOETime)
        {
            FireBossAOE();
            _nextAOETime = time + _bossAOERate;
        }
    }

    private void FireBossLaser()
    {
        Vector3 spawnPosition = _firePoint.position;
        Instantiate(_bossLaserPrefab, _firePoint.position, Quaternion.identity);
    }

    private void FireBossAOE()
    {
        if (_player == null) return;

        Vector3 playerPos = _player.transform.position;
        Vector3 spawnPos = new Vector3(playerPos.x, playerPos.y + _aoeYOffset, 0f);

        Instantiate(_bossAOEPrefab, spawnPos, Quaternion.identity);
    }
}
