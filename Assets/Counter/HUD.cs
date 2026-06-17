using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    [SerializeField] private FloatEventChannelSO _onPointChange;
    [SerializeField] private TextMeshProUGUI _pointText;


    private void OnEnable()
    {
        _onPointChange.OnEventRaise += OnPointChange;
    }

    private void OnDisable()
    {
        _onPointChange.OnEventRaise -= OnPointChange;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnPointChange(float points)
    {
        _pointText.text = "Points: " + points;
    }


}
