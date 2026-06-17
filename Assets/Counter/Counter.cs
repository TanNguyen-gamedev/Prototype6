using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Counter : MonoBehaviour
{
    [SerializeField] private float _multiplier;
    [SerializeField] private PointEventChannelSO _onBallHit;
    [SerializeField] private TextMeshProUGUI _multiplierText;

    private void Start()
    {
        _multiplierText.text = "x" + _multiplier;
    }

    private void OnTriggerEnter(Collider other)
    {
        other.gameObject.TryGetComponent<Ball>(out Ball ball);
        _onBallHit?.OnEventRaise(ball.Point, _multiplier);
        Destroy(ball.gameObject);
    }
}
