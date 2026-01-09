using UnityEngine;

public class Boss : MonoBehaviour
{
    [SerializeField] private int _maxHP = 200;
    [SerializeField] private int _touchDamage = 5;
    [SerializeField] private int _scoreOnKill = 500;

    [SerializeField] private Animator _animator;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _explosionClip;

    private int _currentHP;
    private bool _isDying;

    public bool IsDying
    {
        get { return _isDying; }
    }

    private Player _player;
    private SpawnManager _spawnManager;
    private UIManager _uiManager;

    void Start()
    {
        _currentHP = _maxHP;

        _player = GameObject.Find("Player").GetComponent<Player>();
        _spawnManager = GameObject.Find("Spawn_Manager")?.GetComponent<SpawnManager>();
        _uiManager = GameObject.Find("Canvas").GetComponent<UIManager>();

        if (_uiManager != null)
        {
            _uiManager.ShowBossHP(true);
            _uiManager.UpdateBossHP(1f);
        }
        if (_animator == null)
            _animator = GetComponent<Animator>();

        if (_audioSource == null)
            _audioSource = GetComponent<AudioSource>();

        if (_audioSource != null && _explosionClip != null)
            _audioSource.clip = _explosionClip;
    }

    public void TakeDamage(int amount)
    {
        if (_isDying) return;

        _currentHP -= amount;
        if (_currentHP < 0) _currentHP = 0;

        if (_uiManager != null)
        {
            float hpPercent = (float)_currentHP / _maxHP;
            _uiManager.UpdateBossHP(hpPercent);
        }

        if (_currentHP <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        _isDying = true;

        if (_animator != null)
            _animator.SetTrigger("OnEnemyDeath"); 

        if (_audioSource != null)
            _audioSource.Play();

        Collider2D collider = GetComponent<Collider2D>();
        if (collider != null)
            Destroy(collider);

        EnemyDriver driver = GetComponent<EnemyDriver>();
        if (driver != null)
            driver.enabled = false;

        if (_player != null)
            _player.AddScore(_scoreOnKill);

        if (_uiManager != null)
        {
            _uiManager.ShowBossHP(false);
        }

        Destroy(gameObject, 3.0f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Player player = other.GetComponent<Player>();
            if (player != null)
                player.TakeDamage(_touchDamage);

            return;
        }

        if (other.CompareTag("Laser"))
        {
            Destroy(other.gameObject);

            int damageFromLaser = 3; 
            TakeDamage(damageFromLaser);
            return;
        }

        if (other.CompareTag("HomingMissile"))
        {
            Destroy(other.gameObject);

            int damageFromMissile = 20; 
            TakeDamage(damageFromMissile);
        }
    }
}

