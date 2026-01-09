using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float _currentSpeed;
    [SerializeField] private float _normalSpeed = 4.0f;
    [SerializeField] private float _speedBooster = 2.0f;
    [SerializeField] private int _maxHP = 30;
    [SerializeField] private int _currentHP;
    [SerializeField] private float _maxThrusterCharge = 5f;
    [SerializeField] private float _thrusterCharge;
    [SerializeField] private bool _isThrusterActive = false;
    [SerializeField] private float _thrusterDrainRate = 1f;
    [SerializeField] private float _thrusterRechargeRate = 0.5f;
    [SerializeField] private float _powerupSpeedMultiplier = 2f;
    private bool _isSpeedPowerupActive = false;
    [SerializeField] private GameObject _laserPrefab;
    [SerializeField] private float _fireRate = 0.15f;
    [SerializeField] private float _nextFire = -1f;
    [SerializeField] private int _ammoCount = 200;
    [SerializeField] private float _horizontalInput;
    [SerializeField] private float _verticalInput;
    [SerializeField] private Vector3 _direction;
    [SerializeField] private int _lives = 3;
    [SerializeField] private Vector3 _laserOffSet = new Vector3(0, 0.8f, 0);
    [SerializeField] private GameObject _tripleShotPrefab;
    [SerializeField] private bool _isTripleShotOn = false;
    private Coroutine _tripleShotRoutine;
    [SerializeField] private bool _isSpeedBoostOn = false;
    private Coroutine _speedBoostRoutine;
    [SerializeField] private bool _isShieldOn = false;
    [SerializeField] private GameObject _shieldVisual;
    [SerializeField] private int _maxShieldStrength = 3;
    [SerializeField] private int _currentShieldStrength;
    private SpriteRenderer _shieldSprite;
    [SerializeField] private int _score;
    [SerializeField] private GameObject _rightEngine;
    [SerializeField] private GameObject _leftEngine;
    [SerializeField] private AudioClip _laserSoundClip;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private GameObject _beamObject;
    [SerializeField] private float _beamDuration = 2.0f;
    [SerializeField] private bool _isBeamActive = false;
    private Coroutine _beamRoutine;
    [SerializeField] private CameraShake _camShake;
    [SerializeField] private bool _isCurseActive = false;
    [SerializeField] private GameObject _curseMask;
    [SerializeField] private GameObject _curseOverlay;
    [SerializeField] private float _minY = -3.8f;
    [SerializeField] private float _maxY = -0.5f; 

    [SerializeField] private GameObject _homingMissilePrefab;
    [SerializeField] private int _homingMissileCount = 0;

    private SpawnManager _spawnManager;
    private UIManager _uiManager;
 

    void Start()
    {
        transform.position = new Vector3(0, 0, 0);
        _thrusterCharge = _maxThrusterCharge;
        _currentHP = _maxHP;
        _currentSpeed = _normalSpeed;
        _spawnManager = GameObject.Find("Spawn_Manager").GetComponent<SpawnManager>();
        _uiManager = GameObject.Find("Canvas").GetComponent<UIManager>();
        _audioSource = GetComponent<AudioSource>();
        _camShake = Camera.main.GetComponent<CameraShake>();

        if (_spawnManager == null)
        {
            Debug.LogError("The Spawn Manager is NULL");
        }

        if (_uiManager == null)
        {
            Debug.LogError("The UI Manager is NULL");
        }

        if (_audioSource == null)
        {
            Debug.LogError("AudioSource on the player is NULL");
        }
        else
        {
            _audioSource.clip = _laserSoundClip;
        }
        if (_camShake == null)
        {
            Debug.LogError("CamShake is NULL");
        }

    }

    void Update()
    {
        CalculateMovement();

        if (Input.GetKeyDown(KeyCode.Space))
        {
            FirePrimaryWeapon();
        }

        if (Input.GetKeyDown(KeyCode.C))
        {
            PullPowerups();
        }

        if (Input.GetKeyDown(KeyCode.X))
        {
            FireHomingMissile();
        }
    }

    private void FirePrimaryWeapon()
    {
        if (Time.time <= _nextFire) return;

        if (_ammoCount <= 0)
        {
            Debug.Log("No more ammo!");
            return;
        }

        _nextFire = Time.time + _fireRate;

        if (_isTripleShotOn)
        {
            Instantiate(_tripleShotPrefab, transform.position + _laserOffSet, Quaternion.identity);
        }
        else
        {
            Instantiate(_laserPrefab, transform.position + _laserOffSet, Quaternion.identity);
        }

        _audioSource.Play();
        _ammoCount--;
        _uiManager.UpdateAmmo(_ammoCount);
    }


    void CalculateMovement()
    {
        _horizontalInput = Input.GetAxis("Horizontal");
        _verticalInput = Input.GetAxis("Vertical");
        _direction = new Vector3(_horizontalInput, _verticalInput, 0);

        CalculateThruster();

        transform.Translate(_direction * _currentSpeed * Time.deltaTime);

        float clampedY = Mathf.Clamp(transform.position.y, _minY, _maxY);
        transform.position = new Vector3(transform.position.x, clampedY, 0);

        if (transform.position.x > 11.3f)
        {
            transform.position = new Vector3(-11.3f, transform.position.y, 0);
        }
        else if (transform.position.x < -11.3f)
        {
            transform.position = new Vector3(11.3f, transform.position.y, 0);
        }
    }


    void CalculateThruster()
    {
        float baseSpeed = _normalSpeed;

        if (_isSpeedPowerupActive)
        {
            baseSpeed += _powerupSpeedMultiplier;
        }

        if (Input.GetKey(KeyCode.LeftShift) && _thrusterCharge > 0f)
        {
            _isThrusterActive = true;
            _currentSpeed = baseSpeed + _speedBooster;
            Debug.Log("Speed Boost Active");

            _thrusterCharge -= _thrusterDrainRate * Time.deltaTime;
            if (_thrusterCharge <= 0f)
            {
                _thrusterCharge = 0f;
                _isThrusterActive = false;
            }
        }
        else
        {
            _isThrusterActive = false;
            _currentSpeed = baseSpeed;

            if (_thrusterCharge < _maxThrusterCharge)
            {
                _thrusterCharge += _thrusterRechargeRate * Time.deltaTime;
                if (_thrusterCharge > _maxThrusterCharge)
                {
                    _thrusterCharge = _maxThrusterCharge;
                }
            }
        }
        _uiManager.UpdateThrusterBar(_thrusterCharge / _maxThrusterCharge);
    }


    public void TakeDamage(int amount)
    {
        if (_isShieldOn == true)
        {
            _currentShieldStrength--;

            float newAlpha = (float)_currentShieldStrength / _maxShieldStrength;
            ShieldTransparency(newAlpha);

            if (_currentShieldStrength <= 0)
            {
                _isShieldOn = false;
                _shieldVisual.SetActive(false);
            }
            return;
        }

        _currentHP -= amount;

        if (_camShake != null)
        {
            StartCoroutine(_camShake.Shake(0.25f, 0.4f));
        }

        if (_currentHP > 0)
        {
            _uiManager.UpdateHealthBar((float)_currentHP / _maxHP);
            return;
        }

        ReduceLivesAndResetHP();
    }

    private void ReduceLivesAndResetHP()
    {
        _lives--;
        _uiManager.UpdateLives(_lives);

        if (_lives == 2)
        {
            _rightEngine.SetActive(true);
        }
        else if (_lives == 1)
        {
            _leftEngine.SetActive(true);
        }

        if (_uiManager != null)
        {
            _uiManager.UpdateLives(_lives);
        }
        else
        {
            Debug.LogError("UIManager is not assigned in Player.");
        }

        if (_lives < 1)
        {
            _spawnManager.OnPlayerDeath();
            _uiManager.GameOverDisplay();
            Destroy(this.gameObject);
            return;

        }

        _currentHP = _maxHP;
        _uiManager.UpdateHealthBar(1f);
        
    }

    public void Heal(int amount)
    {
        _currentHP += amount;
        if (_currentHP > _maxHP)
        {
            _currentHP = _maxHP;
        }

        _uiManager.UpdateHealthBar((float)_currentHP / _maxHP);
    }

    public void CurseActive()
    {
        if (_isCurseActive) return;
        StartCoroutine(CurseRoutine());
    }

    IEnumerator CurseRoutine()
    {
        _isCurseActive = true;
        _curseOverlay.SetActive(true);
        _curseMask.SetActive(true);
        StartCoroutine(_uiManager.CurseTextDisplay());

        yield return new WaitForSeconds(20.0f);
        _curseOverlay.SetActive(false);
        _curseMask.SetActive(false);
        _isCurseActive = false;
    }

    public void ActivateBeam()
    {
        if (_beamRoutine != null)
        {
            StopCoroutine(_beamRoutine);
            _beamRoutine = null;
        }
        
        if (_beamObject != null)
        {
            _beamObject.SetActive(false);
            _beamObject.SetActive(true);
        }
        _beamRoutine = StartCoroutine(BeamRoutine(_beamDuration));
        Debug.Log("ActivateBeam called. Beam active=" + (_beamObject != null && _beamObject.activeSelf));
    }

    IEnumerator BeamRoutine(float duration)
    {
        if (_beamObject == null)
        {
            yield break;
        }

        yield return new WaitForSecondsRealtime(duration);

        _beamObject.SetActive(false);
        _beamRoutine = null;
    }

    public void TripleShotActive()
    {
        _isTripleShotOn = true;

        if (_tripleShotRoutine != null)
        {
            StopCoroutine(_tripleShotRoutine);
        }

        _tripleShotRoutine = StartCoroutine(TripleShotPowerDownRoutine());
    }

    private IEnumerator TripleShotPowerDownRoutine()
    {
        yield return new WaitForSeconds(5.0f);
        _isTripleShotOn = false;
        _tripleShotRoutine = null;
    }


    public void SpeedBoostActive()
    {
        _isSpeedPowerupActive = true;

        if (_speedBoostRoutine != null)
        {
            StopCoroutine(_speedBoostRoutine);
        }

        _speedBoostRoutine = StartCoroutine(SpeedBoostPowerDownRoutine());
    }

    private IEnumerator SpeedBoostPowerDownRoutine()
    {
        yield return new WaitForSeconds(5.0f);
        _isSpeedPowerupActive = false;
        _speedBoostRoutine = null;
    }


    public void ShieldActive()
    {
        _isShieldOn = true;
        _currentShieldStrength = _maxShieldStrength;
        _shieldVisual.SetActive(true);

        if (_shieldSprite == null)
        {
            _shieldSprite = _shieldVisual.GetComponent<SpriteRenderer>();
        }

        ShieldTransparency(1f);
    }

    private void ShieldTransparency(float alpha)
    {
        if (_shieldSprite == null)
        {
            return;
        }
        Color c = _shieldSprite.color;
        c.a = Mathf.Clamp01(alpha);
        _shieldSprite.color = c;
    }

    public void AddScore(int points)
    {
        _score += points;
        _uiManager.UpdateScore(_score);
    }

    public void AddAmmo(int ammo)
    {
        _ammoCount += ammo;
        _uiManager.UpdateAmmo(_ammoCount);

    }

    private void PullPowerups()
    {

        GameObject[] powerups = GameObject.FindGameObjectsWithTag("Powerup");
        if (powerups == null || powerups.Length == 0) return;

        for (int i = 0; i < powerups.Length; i++)
        {
            PowerUp powerupScript = powerups[i].GetComponent<PowerUp>();
            if (powerupScript != null)
            {
                powerupScript.StartPull(transform);
            }
        }
    }

    public void AddHomingMissiles(int amount)
    {
        _homingMissileCount += amount;
    }

    private void FireHomingMissile()
    {
        if (_homingMissileCount <= 0) return;


        _homingMissileCount--;

        Vector3 spawnPosition = transform.position;

        Instantiate(_homingMissilePrefab, spawnPosition, Quaternion.identity);
    }


}
