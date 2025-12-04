using UnityEngine;

public class Movement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    //VARIABLES GLOBALES

    [SerializeField]
    private float _speed;
    [SerializeField]
    private float _rotationSpeed;

    [SerializeField]
    private Space _mySpace;
    [SerializeField]
    private KeyCode _myKeyCode;
    [SerializeField]
    private ForceMode _myForceMode;
    [SerializeField]

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.W)) //Para asignar el movimiento a una tecla
        {
            transform.Translate(Vector3.forward * _speed * Time.deltaTime);
        }

        if (Input.GetKey(KeyCode.S)) 
        {
            transform.Translate(Vector3.back * _speed * Time.deltaTime);
        }

        if (Input.GetKey(KeyCode.D)) 
        {
            transform.Rotate(Vector3.up * _rotationSpeed * Time.deltaTime); 
        }

        if (Input.GetKey(KeyCode.A))
        {
            transform.Rotate(-Vector3.up * _rotationSpeed * Time.deltaTime); //-Vector3.up para que se produzca la rotación contraria que con la D
        }

        // transform.Translate(Vector3.forward * _speed * Time.deltaTime, Space.World); //Si no indicamos es espacio relativo, es lo mismo que poner Space.Self o espacio local

        //transform.Rotate(Vector3.up * _rotationSpeed * Time.deltaTime); //El cubo gira en torno al eje Y (el que va hacia arriba/abajo)
    }
}
