
using UnityEngine;

public class EnemyDriver : MonoBehaviour
{
    private IMovement _movement;
    private IShooter _shooter;
    private IAbility[] _abilities;

    void Start()
    {
        _movement = GetComponent<IMovement>();
        _shooter = GetComponent<IShooter>();
        _abilities = GetComponents<IAbility>();

    }

    void Update()
    {
        _movement?.Tick();
        _shooter?.Tick();
        for (int i = 0; i < _abilities.Length; i++) _abilities[i].Tick();
    }
}

public interface IDamageModifier
{
    int ModifyDamage(int incoming);
}

