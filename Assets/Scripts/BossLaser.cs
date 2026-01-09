using UnityEngine;

public class BossLaser : MonoBehaviour
{
    [SerializeField] private float _speed = 6.0f;
    [SerializeField] private int _damage = 5;
    [SerializeField] private float _lifeTime = 6.0f;

    private float _timer;

    void Update()
    {
        transform.Translate(Vector3.down * _speed * Time.deltaTime, Space.World);

        _timer += Time.deltaTime;
        if (_timer >= _lifeTime)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Player player = other.GetComponent<Player>() ?? other.GetComponentInParent<Player>();
        if (player != null)
        {
            player.TakeDamage(_damage);
            Destroy(gameObject);
        }
    }
}
