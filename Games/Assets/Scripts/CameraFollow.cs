using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // VARIABLES GLOBALES
    [SerializeField]
    private Transform _player; //el transform que va a seguir la cámara

    private Vector3 _offset; //distancia entre la cámara y Vitamini
    private Vector3 _smoothDampVelocity; //no sé

    [SerializeField]
    private float _smoothTime; //el tiempo que tarda la cámara en llegar a la posición de Vitamini

    private void Awake()
    {
        _offset = transform.position - _player.position;
    }

    private void Update()
    {
        MoveCamera();
    }

    private void MoveCamera()
    {
        transform.position = Vector3.SmoothDamp(transform.position, _player.position + _offset, ref _smoothDampVelocity, _smoothTime);
    }
}
