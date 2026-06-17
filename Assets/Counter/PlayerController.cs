using System.Collections;
using Unity.VisualScripting;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Assertions.Must;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float _zRangeLimit = 7f;
    [SerializeField] private GameObject _ballPrefab;
    [SerializeField] private float _speed = 10f;
    [SerializeField] private float _fireRate = 2f;
    [SerializeField] private PointEventChannelSO _onPointAdded;
    [SerializeField] private FloatEventChannelSO _onPointChange;
    private InputSystem_Actions _inputSystem;
    private bool _canAttack = true;
    private float _totalPoint;

    private Vector2 _moveInput;

    private void Awake()
    {
        _inputSystem = new();
    }

    private void Start()
    {
        _onPointChange.RaiseEvent(_totalPoint);
    }

    private void OnEnable()
    {
        _inputSystem.Enable();
        _inputSystem.Player.Move.performed += OnMove;
        _inputSystem.Player.Move.canceled += OnMove;
        _inputSystem.Player.Attack.performed += OnAttack;

        // Event sub
        _onPointAdded.OnEventRaise += OnPointChange;
    }

    private void OnDisable()
    {
        _inputSystem.Player.Move.performed -= OnMove;
        _inputSystem.Player.Move.performed -= OnMove;
        _inputSystem.Player.Attack.performed -= OnAttack;
        _inputSystem.Disable();

        // Event unsub
        _onPointAdded.OnEventRaise -= OnPointChange;
    }

    private void OnMove(InputAction.CallbackContext callback)
    {
        _moveInput = callback.ReadValue<Vector2>();
    }

    private void OnAttack(InputAction.CallbackContext callback)
    {
        if(_canAttack)
        {
            Instantiate(_ballPrefab, transform.position + Vector3.down, Quaternion.identity);
            StartCoroutine(FireCooldown());
        }
    }

    private void Update()
    {
        transform.Translate(0, 0, _moveInput.x * _speed * Time.deltaTime);
        Vector3 pos = transform.position;
        pos.z = Mathf.Clamp(pos.z, -_zRangeLimit, _zRangeLimit);
        transform.position = pos;
    }

    private IEnumerator FireCooldown()
    {
        _canAttack = false;
        yield return new WaitForSeconds(1/_fireRate);
        _canAttack = true;
    }

    private void OnPointChange(int point, float multiplier)
    {
        _totalPoint += point * multiplier;
        _onPointChange.RaiseEvent(_totalPoint);
    }
}
