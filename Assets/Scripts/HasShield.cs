using UnityEngine;

public class ShieldAbility : MonoBehaviour, IAbility, IDamageModifier
{
    [SerializeField] private int _shieldHP = 3;
    [SerializeField] private GameObject _shieldVisual;

    public void Tick()
    {

    }

    public int ModifyDamage(int incoming)
    {
        if (_shieldHP <= 0) return incoming;

        int absorbed = Mathf.Min(_shieldHP, incoming);
        _shieldHP -= absorbed;

        if (_shieldHP <= 0 && _shieldVisual != null)
            _shieldVisual.SetActive(false);

        return incoming - absorbed;
    }

    private void OnEnable()
    {
        if (_shieldVisual != null)
            _shieldVisual.SetActive(_shieldHP > 0);
    }
}

public interface IAbility { void Tick(); }