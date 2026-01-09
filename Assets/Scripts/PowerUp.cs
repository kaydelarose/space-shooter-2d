using UnityEngine;

public class PowerUp : MonoBehaviour
{
    [SerializeField] private float _speed = 3.0f;
    [SerializeField] private AudioClip _clip;
    [SerializeField] private int _ammo = 3;
    [SerializeField] private int _health = 5;

    [SerializeField] private PowerupType _type = PowerupType.Ammo;

    [SerializeField, Tooltip("Deprecated: auto-mapped to _type on Awake()")]
    private int _powerupID = -1;

    [SerializeField] private float _pullSpeed = 10f;

    private bool _isBeingPulled;
    private Transform _pullTarget;

    void Awake()
    {
        if (_powerupID >= 0)
        {
            _type = MapIdToType(_powerupID);
            _powerupID = -1; 
        }
    }

    public enum PowerupType
    {
        Ammo = 0,
        Speed = 1,
        TripleShot = 2,
        Shield = 3,
        Health = 4,
        Curse = 5,
        Beam = 6,
        HomingMissile = 7,
    }
    void Update()
    {
        if (_isBeingPulled && _pullTarget != null)
        {
            Vector3 direction = (_pullTarget.position - transform.position).normalized;
            transform.position += direction * _pullSpeed * Time.deltaTime;
        }
        else
        {
            transform.Translate(Vector3.down * _speed * Time.deltaTime);
        }

        if (transform.position.y < -6.0f)
            Destroy(gameObject);
    }

    public void StartPull(Transform target)
    {
        _pullTarget = target;
        _isBeingPulled = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {

        if (other.CompareTag("EnemyLaser"))
        {
            if (_clip != null)
                AudioSource.PlayClipAtPoint(_clip, transform.position);

            Destroy(other.gameObject);  
            Destroy(gameObject);       
            return;
        }

        if (!other.CompareTag("Player")) return;

        Player player = other.GetComponent<Player>();
        if (_clip != null)
            AudioSource.PlayClipAtPoint(_clip, transform.position);

        if (player != null)
        {
            Debug.Log($"Player collected powerup: {_type}");

            switch (_type)
            {
                case PowerupType.Ammo:
                    player.AddAmmo(_ammo);
                    break;
                case PowerupType.Speed:
                    player.SpeedBoostActive();
                    break;
                case PowerupType.TripleShot:
                    player.TripleShotActive();
                    break;
                case PowerupType.Shield:
                    player.ShieldActive();
                    break;
                case PowerupType.Health:
                    player.Heal(_health);
                    break;
                case PowerupType.Curse:
                    player.CurseActive();
                    break;
                case PowerupType.Beam:
                    player.ActivateBeam();
                    break;
                case PowerupType.HomingMissile:
                    player.AddHomingMissiles(1);
                    break;
                default:
                    Debug.LogWarning("Unhandled powerup type.");
                    break;
            }
        }

        Destroy(gameObject);
    }


    private static PowerupType MapIdToType(int id)
    {
        switch (id)
        {
            case 0: return PowerupType.Ammo;
            case 1: return PowerupType.Speed;
            case 2: return PowerupType.TripleShot;
            case 3: return PowerupType.Shield;
            case 4: return PowerupType.Health;
            case 5: return PowerupType.Curse;
            case 6: return PowerupType.Beam;
            case 7: return PowerupType.HomingMissile;
            default: return PowerupType.Ammo;
        }
    }
}
