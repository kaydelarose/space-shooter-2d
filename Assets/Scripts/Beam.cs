using UnityEngine;

public class Beam : MonoBehaviour
{

    [SerializeField] private int _damagePerTick = 999;
    [SerializeField] private float _tickInterval = 0.1f;

    private float _nextTickTime;

    void OnEnable()
    {
        _nextTickTime = 0f;

        Debug.Log("Beam Enabled");
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Enemy")) return;
        if (Time.time < _nextTickTime) return;

        Enemy enemy = other.GetComponent<Enemy>() ?? other.GetComponentInParent<Enemy>();
        if (enemy != null)
        {
            Destroy(enemy.GetComponent<Collider2D>());
            Destroy(enemy.gameObject, 0.1f);
        }

        _nextTickTime = Time.time + _tickInterval;
    }

}
