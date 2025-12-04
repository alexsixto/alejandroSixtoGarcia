using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    //VARIABLES GLOBALES
    [SerializeField]
    private Transform _target;

    [Header("Camera Parameters")]
    [SerializeField]
    private Vector3 _offset;
    [SerializeField]
    private float _smoothSpeed;


    void Start()
    {
        _offset = transform.position - _target.position;
    }

    void LateUpdate()
    {
        Vector3 desiredPosition = _target.position + _offset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, _smoothSpeed * Time.deltaTime);
        transform.position = smoothedPosition;
    }
}
