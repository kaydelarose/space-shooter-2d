using UnityEngine;

public class BossMovement : MonoBehaviour, IMovement
{
    [SerializeField] private float _moveSpeed = 2.0f;
    [SerializeField] private float _targetY = 2.5f;
    [SerializeField] private float _horizontalIdleAmplitude = 1.5f;
    [SerializeField] private float _horizontalIdleSpeed = 1.0f;

    private bool _isInPosition;
    private float _idleOriginX;
    private Boss _boss;

    void Start()
    {
        _boss = GetComponent<Boss>();
        _idleOriginX = transform.position.x;
    }

    public void Tick()
    {
        if (_boss != null && _boss.IsDying) return;

        if (!_isInPosition)
        {
            MoveToCenter();
        }
        else
        {
            IdleMotion();
        }
    }

    private void MoveToCenter()
    {
        Vector3 currentPosition = transform.position;
        Vector3 targetPosition = new Vector3(0f, _targetY, currentPosition.z);

        Vector3 direction = (targetPosition - currentPosition).normalized;
        float distance = Vector3.Distance(currentPosition, targetPosition);

        if (distance > 0.05f)
        {
            transform.position += direction * _moveSpeed * Time.deltaTime;
        }
        else
        {
            transform.position = targetPosition;
            _isInPosition = true;
        }
    }

    private void IdleMotion()
    {
        float x = _idleOriginX + Mathf.Sin(Time.time * _horizontalIdleSpeed) * _horizontalIdleAmplitude;
        transform.position = new Vector3(x, transform.position.y, transform.position.z);
    }
}
