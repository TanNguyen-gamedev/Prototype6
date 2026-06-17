using System;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "PointEventChannel", menuName = "Event/PointEventChannel")]
public class PointEventChannelSO : ScriptableObject
{
    public UnityAction<int, float> OnEventRaise;

    public void RaiseEvent(int point, float multiplier)
    {
        OnEventRaise?.Invoke(point, multiplier);
    }
}
