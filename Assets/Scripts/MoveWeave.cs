using Unity.VisualScripting;
using UnityEngine;

public class MoveWeave : MonoBehaviour, IMovement
{
    [SerializeField] private float _speed = 2.5f;
    [SerializeField] private float _weaveWidth = 2f;
    [SerializeField] private float _weaveSpeed = 2f;
    [SerializeField] private float _bottomY = -5f;
    [SerializeField] private float _topY = 7f;
    [SerializeField] private Vector2 _respawnX = new Vector2(-8f, 8f);
    private Vector3 _anchor;
    private float _angle;


    public void Start()
    {
        _anchor = transform.position;
        _angle = Random.Range(0f, Mathf.PI * 2f);
    }

    public void Tick()
    {
        _angle += _weaveSpeed * Time.deltaTime;
        _anchor += Vector3.down * _speed * Time.deltaTime;
        float xOffset = Mathf.Cos(_angle) * _weaveWidth;

        transform.position = new Vector3(_anchor.x + xOffset, _anchor.y, 0f);

        if (transform.position.y < _bottomY)
        {
            Destroy(gameObject);
        }

    }

}
