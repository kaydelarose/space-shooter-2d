using UnityEngine;
using System.Collections;

public class MoveAggressive : MonoBehaviour, IMovement
{
    [SerializeField] private float _moveSpeed = 2f;
    [SerializeField] private float _detectRange = 7f;
    [SerializeField] private float _chaseSpeed = 2.5f;
    [SerializeField] private float _ramRange = 3.5f;
    [SerializeField] private float _ramSpeed = 10f;
    [SerializeField] private float _ramTime = 0.2f;
    [SerializeField] private float _ramCooldown = 1.2f;

    private Coroutine _ramRoutine;
    private bool _isRamming;
    private float _cooldownTimer;
    private Player _player;
    private Enemy _enemy;

    void Start()
    {
        _player = GameObject.Find("Player").GetComponent<Player>();
        _enemy = GetComponent<Enemy>(); 
    }

    public void Tick()
    {
        if (_player == null) return;
        if (_enemy != null && _enemy.IsDying) return; 

        if (_cooldownTimer > 0f) _cooldownTimer -= Time.deltaTime;
        if (_isRamming) return;

        Vector3 toPlayer = _player.transform.position - transform.position;
        float distanceToPlayer = toPlayer.magnitude;

        if (distanceToPlayer <= _detectRange)
        {
            Vector3 chaseDirection = toPlayer.normalized;
            transform.position += chaseDirection * _chaseSpeed * Time.deltaTime;

            if (distanceToPlayer <= _ramRange && _cooldownTimer <= 0f && _ramRoutine == null)
            {
                _ramRoutine = StartCoroutine(RamRoutine(chaseDirection));
            }
        }
        else
        {
            transform.Translate(Vector3.down * _moveSpeed * Time.deltaTime);
        }
    }

    private IEnumerator RamRoutine(Vector3 lockedDirection)
    {
        _isRamming = true;

        float timeRemaining = _ramTime;
        while (timeRemaining > 0f)
        {
            transform.position += lockedDirection * _ramSpeed * Time.deltaTime;
            timeRemaining -= Time.deltaTime;
            yield return null;
        }

        _cooldownTimer = _ramCooldown;
        _isRamming = false;
        _ramRoutine = null;
    }

    private void OnDisable()
    {
        _isRamming = false;
        if (_ramRoutine != null)
        {
            StopCoroutine(_ramRoutine);
            _ramRoutine = null;
        }
    }
}
