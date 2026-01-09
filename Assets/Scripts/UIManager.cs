using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{

    [SerializeField]
    private Text _scoreText;
    [SerializeField]
    private Image _livesImg;
    [SerializeField]
    private Sprite[] _liveSprites;
    [SerializeField]
    private Text _gameOverText;
    [SerializeField]
    private Text _restartText;
    [SerializeField]
    private GameManager _gameManager;
    [SerializeField]
    private Image _thrusterBarFill;
    [SerializeField]
    private Image _healthBarFill;
    [SerializeField]
    private Text _ammoCountText;
    [SerializeField]
    private Text _waveText;
    [SerializeField]
    private Text _waveCompleteText;
    [SerializeField]
    private Text _curseText;
    [SerializeField]
    private Slider _bossHPSlider;

    void Start()
    {
        _scoreText.text = "Score: " + 0;
        _ammoCountText.text = "Ammo: " + 200;
        _waveText.text = "Wave: " + 0;
        _healthBarFill.fillAmount = 1f;
        _gameOverText.gameObject.SetActive(false);
        _restartText.gameObject.SetActive(false);
        _gameManager = GameObject.Find("Game_Manager").GetComponent<GameManager>();

        if (_gameManager == null)
        {
            Debug.LogError("GameManager is NULL.");
        }
    }

    public void UpdateScore(int playerScore)
    {
        _scoreText.text = "Score: " + playerScore;
    }

    public void UpdateAmmo(int playerAmmo)
    {
        _ammoCountText.text = "Ammo: " + playerAmmo;
    } 

    public void UpdateLives(int currentLives)
    {
        if (currentLives < 0 || currentLives >= _liveSprites.Length)
        {
            return;
        }
        _livesImg.sprite = _liveSprites[currentLives];
    }

    public void UpdateHealthBar(float standard)
    {
        _healthBarFill.fillAmount = standard;
    }

    public void UpdateThrusterBar(float chargeAmount)
    {
        _thrusterBarFill.fillAmount = chargeAmount;
    }

    public void UpdateWave(int wave)
    {
        _waveText.text = "Wave: " + wave;
    }

    public IEnumerator ShowWaveComplete()
    {
        _waveCompleteText.gameObject.SetActive(true);
        _waveCompleteText.text = "WAVE COMPLETE\n Press 'g' to continue";
        yield return null;
    }

    public void HideWaveComplete()
    {
        _waveCompleteText.gameObject.SetActive(false);
    }
    
    public IEnumerator CurseTextDisplay()
    {
        _curseText.gameObject.SetActive(true);
        yield return new WaitForSeconds(20.0f);
        _curseText.gameObject.SetActive(false);
    }

    public void ShowBossHP(bool show)
    {
        if (_bossHPSlider != null)
        {
            _bossHPSlider.gameObject.SetActive(show);
        }
    }

    public void UpdateBossHP(float normalizedValue)
    {
        if (_bossHPSlider != null)
        {
            _bossHPSlider.value = Mathf.Clamp01(normalizedValue);
        }
    }

    public void GameOverDisplay()
    {
        _gameOverText.gameObject.SetActive(true);
        _restartText.gameObject.SetActive(true);
        _gameManager.GameOver();

    }
}
