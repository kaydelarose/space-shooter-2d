using UnityEngine;

public class MoveDodgeShots : MonoBehaviour, IMovement
{
    [SerializeField] private float _downSpeed = 2.0f;
    [SerializeField] private float _dodgeSpeed = 5.0f;
    [SerializeField] private float _dodgeDuration = 0.3f;
    [SerializeField] private float _detectRangeY = 4.0f;
    [SerializeField] private float _dangerHorizontalRange = 1.2f;
    [SerializeField] private string _playerLaserTag = "Laser";

    private bool _isDodging;
    private float _dodgeTimer;
    private int _dodgeDirection; // -1 = left, 1 = right

    public void Tick()
    {
        if (_isDodging)
        {
            DodgeMovement();
        }
        else
        {
            NormalMovement();
            CheckForIncomingShot();
        }
    }

    private void NormalMovement()
    {
        transform.Translate(Vector3.down * _downSpeed * Time.deltaTime);
    }

    private void DodgeMovement()
    {
        _dodgeTimer -= Time.deltaTime;
        if (_dodgeTimer <= 0f)
        {
            _isDodging = false;
            return;
        }

        Vector3 dodgeVector = new Vector3(_dodgeDirection, -0.3f, 0f).normalized;
        transform.Translate(dodgeVector * _dodgeSpeed * Time.deltaTime);
    }

    private void CheckForIncomingShot()
    {
        GameObject[] lasers = GameObject.FindGameObjectsWithTag(_playerLaserTag);
        if (lasers == null || lasers.Length == 0) return;

        GameObject closestLaser = null;
        float closestVerticalDistance = _detectRangeY;

        Vector3 enemyPosition = transform.position;

        for (int i = 0; i < lasers.Length; i++)
        {
            Vector3 laserPosition = lasers[i].transform.position;

            bool isLaserBelow = laserPosition.y < enemyPosition.y;
            if (!isLaserBelow) continue;

            float verticalDistance = enemyPosition.y - laserPosition.y;
            if (verticalDistance > _detectRangeY) continue;

            float horizontalDistance = Mathf.Abs(enemyPosition.x - laserPosition.x);
            if (horizontalDistance > _dangerHorizontalRange) continue;

            if (verticalDistance < closestVerticalDistance)
            {
                closestVerticalDistance = verticalDistance;
                closestLaser = lasers[i];
            }
        }

        if (closestLaser != null)
        {
            StartDodge(closestLaser.transform.position);
        }
    }

    private void StartDodge(Vector3 laserPosition)
    {
        if (laserPosition.x >= transform.position.x)
        {
            _dodgeDirection = -1;
        }
        else
        {
            _dodgeDirection = 1; 
        }

        _isDodging = true;
        _dodgeTimer = _dodgeDuration;
    }
}
