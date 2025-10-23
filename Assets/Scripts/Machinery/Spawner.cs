using Unity.VisualScripting;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField]
    private bool _cycling = false;

    private float _spawnProgress = 0f;

    [SerializeField]
    private float _spawnFrequency = 16f;

    [SerializeField]
    private GameObject _toSpawn;

    // Update is called once per frame
    private void Update()
    {
        if (_cycling)
        {
            _spawnProgress += Time.deltaTime;

            if (_spawnProgress >= _spawnFrequency)
            {
                _spawnProgress = 0f;
                Spawn();
            }
        }
    }

    public void Spawn()
    {
        GameObject clone = Instantiate(_toSpawn);
        clone.transform.position = transform.position;
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, 0.1f);
    }
}
