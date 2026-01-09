using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Player _player;
    [SerializeField] private Animator _anim;
    [SerializeField] private int _touchDmg = 3;
    [SerializeField] private AudioClip _explosionSoundClip;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private int _hp = 3;

    private IDamageModifier[] _damageModifiers;
    private bool _isDying;
    public bool IsDying { get { return _isDying; } } 

    void Start()
    {
        _player = GameObject.Find("Player").GetComponent<Player>();
        _anim = GetComponent<Animator>();
        _audioSource = GetComponent<AudioSource>();
        _damageModifiers = GetComponentsInChildren<IDamageModifier>(true);

        if (_audioSource != null)
        {
            _audioSource.clip = _explosionSoundClip;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_isDying) return;

        if (other.tag == "Player")
        {
            Debug.Log($"ENEMY {name} touched PLAYER at {transform.position}. Collider hit: {other.name}");
            Player player = other.GetComponent<Player>();
            if (player != null) player.TakeDamage(_touchDmg);

            bool shieldAbsorbed = false;
            for (int i = 0; i < _damageModifiers.Length; i++)
            {
                int modifiedDamage = _damageModifiers[i].ModifyDamage(1);
                if (modifiedDamage <= 0) { shieldAbsorbed = true; break; }
            }
            if (shieldAbsorbed) return;

            Die(); 
        }

        if (other.tag == "Laser")
        {
            Debug.Log($"ENEMY {name} hit by LASER at {transform.position}. Laser object: {other.name} at {other.transform.position}");
            Destroy(other.gameObject);

            int incomingDamage = 3;
            int modifiedDamage = incomingDamage;
            for (int i = 0; i < _damageModifiers.Length; i++)
                modifiedDamage = _damageModifiers[i].ModifyDamage(modifiedDamage);

            if (modifiedDamage <= 0) return;

            _hp -= modifiedDamage;
            if (_hp <= 0)
            {
                if (_player != null) _player.AddScore(10);
                Die(); 
            }
        }
    }

    private void Die()
    {
        if (_isDying) return;
        _isDying = true;

        Rigidbody2D enemyRigidbody = GetComponent<Rigidbody2D>();
        if (enemyRigidbody != null) enemyRigidbody.velocity = Vector2.zero;

        Collider2D enemyCollider = GetComponent<Collider2D>();
        if (enemyCollider != null) enemyCollider.enabled = false;

        if (_anim != null) _anim.SetTrigger("OnEnemyDeath");
        if (_audioSource != null) _audioSource.Play();

        var spawner = GameObject.Find("Spawn_Manager")?.GetComponent<SpawnManager>();
        if (spawner != null) spawner.OnEnemyDestroyed();
        Destroy(gameObject, 2.0f);
    }
}
