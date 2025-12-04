using UnityEngine;

public class MovementPinkGril : MonoBehaviour
{
    //VARIABLES GLOBALES
    [SerializeField]
    private float _speed;
    [SerializeField]
    private float _turnSpeed;

    private float _horizontalInput;
    private float _verticalInput;

    private Animator _anim;

    private Ray _ray;
    private RaycastHit _hit;
    [SerializeField]
    private float _rayLength;
    [SerializeField]
    private LayerMask _layer;

    private Rigidbody _rb;
    [SerializeField]
    private float _jumpForce;

    private bool _isGrounded;
    private bool _canJump;



    void Awake()
    {
        _anim = GetComponent<Animator>(); //Mi variable anim apunta al componente Animator del GameObject con este script

        _rb = GetComponent<Rigidbody>(); //Necesitamos el rigidbody de PinkGirld para poder aplicarle fuerza de salto
    }

    void Update()
    {
        InputsPlayer();
        Move();
        Turn();
        MoveAnimation();
        canJump();
        Jump();
    }

    void FixedUpdate()
    {
        FloorDetection(); 
    }

    private void FloorDetection() //Primero detectamos el suelo en el FIXEDUPDATE
    {
        _ray.origin = transform.position;
        _ray.direction = Vector3.down;

        if (Physics.Raycast(_ray, out _hit, _rayLength, _layer)) //El FixedUpdate se encarga de las físicas, como lanzar un rayo o mover el rigidbody
        {
            _isGrounded = true;
            Debug.Log("Toco suelo");
        }
        else
        {
            _isGrounded = false;
        }
        Debug.DrawRay(_ray.origin, _ray.direction * _rayLength, Color.green);
    }

    private void canJump() //Después comprobamos que se pulse la tecla de salto en el UPDATE
    {
        if (Input.GetKeyDown(KeyCode.Space) && _isGrounded == true) //Los Inputs de botones van en el Update
        {
            _canJump = true;
        }
    }

    private void Jump() //Por último aplicamos la fuerza de salto al Rigidbody en el UPDATE
    {
        if (_canJump == true)
        {
            _rb.AddForce(Vector3.up * _jumpForce);
            _canJump = false; //Reseteamos la variable para que no salte continuamente    
        }
    }



    private void InputsPlayer()
    {
        _horizontalInput = Input.GetAxis("Horizontal");
        _verticalInput = Input.GetAxis("Vertical");
    }

    private void Move()
    {
        transform.Translate(Vector3.forward * _speed * _verticalInput * Time.deltaTime);
            
    }

    private void Turn()
    {
        transform.Rotate(Vector3.up * _turnSpeed * _horizontalInput * Time.deltaTime);
    }

    private void MoveAnimation()
    {
        if(_verticalInput != 0)
        {
            _anim.SetBool("IsMoving", true);
        }
        else
        {
            _anim.SetBool("IsMoving", false);
        }
    }
}
