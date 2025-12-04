using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    //VARIABLES GLOBALES
    [Header("Player Movement")]
    [SerializeField]
    private float _speed;
    [SerializeField]
    private float _turnSpeed;
    [SerializeField]
    private float _jumpForce;

    private float _horizontalInput;
    private float _verticalInput;

    private Ray _ray;
    private RaycastHit _hit;
    [Header("Floor Detection")]
    [SerializeField]
    private float _rayLength;
    [SerializeField]
    private LayerMask _playerLayer;

    private Rigidbody _rb;

    private bool _isGrounded;
    private bool _canJump;

    private Animator _anim;


    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _anim = GetComponent<Animator>();
    }

    void Update()
    {
        InputsPlayer();
        Move();
        Turn();
        CanJump();
        MoveAnim();
    }

    void FixedUpdate()
    {
        FloorDetection();
        Jump();
    }

    private void FloorDetection()
    {
        _ray.origin = transform.position + Vector3.up * 0.02f; //Tuve que desplazar el origen del rayo ligeramente hacia arriba porque me daba problemas para detectar el plano del suelo
        _ray.direction = Vector3.down;

        if (Physics.Raycast(_ray, out _hit, _rayLength, _playerLayer))
        {
            _isGrounded = true;
        }
        else
        {
            _isGrounded = false;
        }
    }

    private void CanJump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && _isGrounded == true)
        {
            _canJump = true;
        }
    }

    private void Jump()
    {
        if (_canJump == true)
        {
            _rb.AddForce(Vector3.up * _jumpForce);
            _canJump = false;
        }
    }

    private void InputsPlayer()
    {
        _verticalInput = Input.GetAxis("Vertical");
        _horizontalInput = Input.GetAxis("Horizontal");
    }

    private void Move()
    {
        transform.Translate(Vector3.forward * _verticalInput * _speed * Time.deltaTime);
    }

    private void Turn()
    {
        transform.Rotate(Vector3.up * _horizontalInput * _turnSpeed * Time.deltaTime);
    }

    private void MoveAnim()
    {
        if (_verticalInput != 0)
        {
            _anim.SetBool("IsMoving", true);
        }
        else 
        {
            _anim.SetBool("IsMoving", false);
        }
    }
}
