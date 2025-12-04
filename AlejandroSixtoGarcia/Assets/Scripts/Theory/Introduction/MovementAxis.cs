using UnityEngine;

public class MovementAxis : MonoBehaviour
{
    //VARIABLES GLOBALES
    [SerializeField]
    private float _speed;
    [SerializeField]
    private float _rotationSpeed;
    [SerializeField]
    private float _horizontal;
    [SerializeField]
    private float _vertical;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        InputCube();
    }

    private void InputCube()
    {
        _vertical = Input.GetAxis("Vertical"); //Recoge la entrada del teclado (W y S o flechas arriba y abajo) Estas teclas están asignadas al eje 'Vertical' en Project Settings > InputManager
        _horizontal = Input.GetAxis("Horizontal"); //Recoge la entrada del teclado (A y D o flechas izquierda y derecha) Estas teclas están asignadas al eje 'Horizontal' en Project Settings > InputManager

        transform.Translate(Vector3.forward * _vertical * _speed * Time.deltaTime); //Asignamos el valor de _vertical a la traslación en el eje Z (Vector3.forward)
        transform.Rotate(Vector3.up * _horizontal * _rotationSpeed * Time.deltaTime); //Asignamos el valor de _horizontal a la rotación en el eje Y (Vector3.up)
    }

}
