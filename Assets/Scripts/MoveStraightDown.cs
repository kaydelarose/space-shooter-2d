using UnityEngine;

public class MoveStraightDown : MonoBehaviour, IMovement
{

    [SerializeField] private float _speed = 2.5f;
    [SerializeField] private float _bottomY = -5f;
    [SerializeField] private float _topY = 7f;
    [SerializeField] private Vector2 _respawnX = new Vector2(-8f, 8f);

    public void Tick()
    {
        transform.Translate(Vector3.down * _speed * Time.deltaTime);

        if (transform.position.y < _bottomY)
        {
            Destroy(gameObject);
        }
    }
}

public interface IMovement { void Tick(); }
