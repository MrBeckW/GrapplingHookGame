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

    private float _damageTimer;

    [SerializeField]
    private float _damageCooldown = 1f;

    [SerializeField]
    private Color _damageColor = Color.gray;

    private SpriteRenderer _sprite;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        _curPlayer = gameObject;
        _curHealth = _maxHealth;
        _damageTimer = _damageCooldown;
        _sprite = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        _damageTimer = Mathf.Clamp(_damageTimer + Time.deltaTime, 0f, _damageCooldown);

        if (_damageTimer >= _damageCooldown)
        {
            if (_curDamagers > 0)
            {
                AddHealth(-1);
                _damageTimer = 0f;
            }
            else if (_curHealth < _maxHealth)
            {
                AddHealth(1);
                _damageTimer = 0f;
            }

            _sprite.color = Color.white;
        }
        else
            _sprite.color = _damageColor;
    }

    private void AddHealth(int amount)
    {
        _curHealth = Mathf.Clamp(_curHealth + amount, 0, _maxHealth);

        if (_curHealth == 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex, LoadSceneMode.Single);
        }
    }

    public void AddDamager() => _curDamagers++;

    public void RemoveDamager() => _curDamagers--;
}
