using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class TriggerArea : MonoBehaviour
{
    [SerializeField]
    private int _triggerTimes = 1;

    private float _triggerProgress = 0f;

    [SerializeField]
    private float _triggerCooldown = 2f;

    [SerializeField]
    private UnityEvent _toTrigger;

    private HashSet<int> _overlappingCol = new();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _triggerProgress = _triggerCooldown;
    }

    // Update is called once per frame
    void Update()
    {
        if (_triggerProgress >= _triggerCooldown)
        {
            if (_overlappingCol.Count > 0)
            {
                _triggerTimes--;
                _toTrigger.Invoke();
                _triggerProgress = 0f;

                if (_triggerTimes == 0)
                    enabled = false;
            }
        }
        else
            _triggerProgress += Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        int id = collision.gameObject.GetInstanceID();

        if (!_overlappingCol.Contains(id))
            _overlappingCol.Add(id);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        int id = collision.gameObject.GetInstanceID();

        if (_overlappingCol.Contains(id))
            _overlappingCol.Remove(id);
    }
}
