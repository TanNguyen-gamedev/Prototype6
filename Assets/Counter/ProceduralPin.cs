using Unity.VisualScripting;
using UnityEngine;

public class ProceduralPin : MonoBehaviour
{

    [SerializeField] private int _numberPerRow = 6;
    [SerializeField] private GameObject _pinPrefab;
    [SerializeField] private int _rowCount = 8;
    [SerializeField] private float _spacingX = 1f;
    [SerializeField] private float _spacingY = 1f;
    [SerializeField] private BoxCollider _collider;
    [SerializeField] private Transform _topTransform;
    [SerializeField] private Transform _bottomTransform; 
 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _collider = GetComponent<BoxCollider>();
        GeneratePin();
    }

    private void GeneratePin()
    {
        for(int row = 0; row < _rowCount; row++)
        {
            // Odd rows are offset by half a unit
            bool isOddRow = row % 2 !=0;
            float offsetX = isOddRow ? _spacingX * 0.5f : 0f;

            // Odd row has fewer pin due to offset
            int pinInRow = isOddRow ? _numberPerRow - 1 : _numberPerRow;
            Vector3 boardOffset = _collider.bounds.extents;
            boardOffset.y -= _spacingY * 2;
            boardOffset.z -= _spacingX / 4;
            boardOffset.x = 0f;

            // How far along the row sequence we are, 0 at first row, 1 at last row
            float rowT = (_rowCount > 1) ? row / (float)(_rowCount - 1) : 0f;
            float clampedX = Mathf.Lerp(_topTransform.position.x, _bottomTransform.position.x, rowT);

            for(int col = 0; col < pinInRow; col++)
            {
                float x = col * _spacingX + offsetX;
                float y = row * _spacingY;
                Vector3 spawnPos = transform.position + new Vector3(0,y, x) - boardOffset;
                spawnPos.x = clampedX;
                GameObject pin = Instantiate(_pinPrefab, spawnPos, Quaternion.identity);
                pin.transform.Rotate(0, 0, 100);
            }

        }
    }
   
}
