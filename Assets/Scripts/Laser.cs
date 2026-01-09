using UnityEngine;

public class Laser : MonoBehaviour
{

    [SerializeField]
    private float _laserSpeed = 8;
    private bool _isEnemyLaser = false;
    [SerializeField]
    private int _damagePerHit = 3;

    private bool _enemyShootsUp = false;
    private bool _canDestroyItems = false;

    void Update()
    {
        if (_isEnemyLaser == false || _enemyShootsUp)
        {
            MoveUp();
        }
        else
        {
            MoveDown();
        }
    }

    void MoveUp()
    {
        transform.Translate(Vector3.up * _laserSpeed * Time.deltaTime);

        if (transform.position.y > 8f)
        {
            if (transform.parent != null)
            {
                Destroy(transform.parent.gameObject);
            }

            Destroy(gameObject);
        }
    }

    void MoveDown()
    {
        transform.Translate(Vector3.down * _laserSpeed * Time.deltaTime);

        if (transform.position.y < -8f)
        {
            if (transform.parent != null)
            {
                Destroy(transform.parent.gameObject);
            }

            Destroy(gameObject);
        }
    }

    public void AssignEnemyLaser(int damage)
    {
        _isEnemyLaser = true;
        _enemyShootsUp = false;
        _canDestroyItems = false;
        gameObject.tag = "EnemyLaser";
        _damagePerHit = damage;
    
    }

    public void AssignEnemyBackShotLaser(int damage)
    {
        _isEnemyLaser = true;
        _enemyShootsUp = true;
        _canDestroyItems = false;
        gameObject.tag = "EnemyLaser";
        _damagePerHit = damage;
    }

    public void AssignEnemyItemHunterLaser(int damage)
    {
        _isEnemyLaser = true;
        _enemyShootsUp = false;
        _canDestroyItems = true;
        gameObject.tag = "EnemyLaser";
        _damagePerHit = damage;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // ENEMY LASERS: hit player and items
        if (_isEnemyLaser)
        {
            // damage player
            Player player = other.GetComponent<Player>() ?? other.GetComponentInParent<Player>();
            if (player != null)
            {
                player.TakeDamage(_damagePerHit);
                Destroy(gameObject);
                return;
            }

            // destroy powerups if allowed
            if (_canDestroyItems && other.CompareTag("Powerup"))
            {
                Destroy(other.gameObject);
                Destroy(gameObject);
                return;
            }

            return;
        }

        // PLAYER LASERS: hit enemies and boss
        Enemy enemy = other.GetComponent<Enemy>() ?? other.GetComponentInParent<Enemy>();
        if (enemy != null)
        {
            Destroy(gameObject);
            return;
        }

        Boss boss = other.GetComponent<Boss>() ?? other.GetComponentInParent<Boss>();
        if (boss != null)
        {
            boss.TakeDamage(_damagePerHit);
            Destroy(gameObject);
            return;
        }
    }

}
