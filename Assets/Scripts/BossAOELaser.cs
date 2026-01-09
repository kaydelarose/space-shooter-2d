using UnityEngine;

public class BossAOELaser : MonoBehaviour
{

    // for future update 
    [SerializeField] private int _damagePerTick = 2;
    [SerializeField] private float _tickRate = 0.25f;
    [SerializeField] private float _duration = 2.0f;

    private float _tickTimer;
    private float _lifeTimer;

    void Update()
    {
        _lifeTimer += Time.deltaTime;
        if (_lifeTimer >= _duration)
        {
            Destroy(gameObject);
            return;
        }

        _tickTimer += Time.deltaTime;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (_tickTimer < _tickRate) return;

        Player player = other.GetComponent<Player>() ?? other.GetComponentInParent<Player>();
        if (player != null)
        {
            player.TakeDamage(_damagePerTick);
            _tickTimer = 0f;
        }
    }
}
