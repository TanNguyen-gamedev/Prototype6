using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "FloatEventChannelSO", menuName = "Event/FloatEventChannelSO")]
public class FloatEventChannelSO : ScriptableObject
{
    public UnityAction<float> OnEventRaise;

    public void RaiseEvent(float points)
    {
        OnEventRaise?.Invoke(points);
    }
}
