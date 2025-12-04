using UnityEngine;

public class CameraFollowPinkGirl : MonoBehaviour
{
    //VARIABLES GLOBALES
    [SerializeField]
    private Transform _target;

    [Header("Camera Parameters")]
    [SerializeField]
    private Vector3 _offset;
    [SerializeField]
    private float _smoothSpeed;

    // Update is called once per frame
    void Start()
    {
        _offset = transform.position - _target.position; //Calculamos la distancia inicial entre la cámara y el objetivo
    }

    void LateUpdate()
    {
        Vector3 desiredPosition = _target.position + _offset; //Posición deseada de la cámara, la posición del objetivo más el offset
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, _smoothSpeed * Time.deltaTime); //Vector3.Lerp = Vector de Interpolación. Entre la posición actual de la cámara y la posición deseada
        transform.position = smoothedPosition; //Asignamos la posición suavizada a la cámara
    }
}
