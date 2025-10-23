using System.Collections;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    private static GameObject _curPlayer;
    public static GameObject CurPlayer { get => _curPlayer; }

    private int _curDamagers = 0;

    private int _curHealth;

    [SerializeField]
    private int _maxHealth;

    [SerializeField]
    private float _damageCooldown = 1f;

    [SerializeField]
    private float _regenCooldown = 2f;

    private Coroutine _curRoutine;

    private SpriteRenderer _sprite;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        _curPlayer = gameObject;
        _curHealth = _maxHealth;
        _sprite = GetComponent<SpriteRenderer>();
    }

    private IEnumerator DamageRoutine()
    {
        while (true)
        {
            AddHealth(-1);
            yield return new WaitForSeconds(_damageCooldown);
        }
    }

    private IEnumerator RegenRoutine()
    {
        while (_curHealth < _maxHealth)
        {
            yield return new WaitForSeconds(_regenCooldown);
            AddHealth(1);
        }
    }

    public void AddDamager()
    {
        _curDamagers++;

        if (_curDamagers == 1)
        {
            if (_curRoutine != null)
                StopCoroutine(_curRoutine);

            _curRoutine = StartCoroutine(DamageRoutine());
        }
    }

    public void RemoveDamager()
    {
        _curDamagers--;

        if (_curDamagers == 0 && _curHealth > 0)
        {
            if (_curRoutine != null)
                StopCoroutine(_curRoutine);
            
            _curRoutine = StartCoroutine(RegenRoutine());
        }
    }

    public void Kill()
    {
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex);
    }

    public void AddHealth(int amount)
    {
        _curHealth = Mathf.Clamp(_curHealth + amount, 0, _maxHealth);
        print(_curHealth);
        if (_curHealth == 0)
            Kill();
    }
}
