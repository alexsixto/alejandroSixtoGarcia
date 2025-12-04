using UnityEngine;

public class RabbitMovement : MonoBehaviour
{
    //VARIABLES GLOBALES
    [SerializeField]
    private float _speed;
    [SerializeField]
    private float _turnSpeed;
    
    private float _horizontalInput;
    private float _verticalInput;

    private Animator _anim;

    void Awake()
    {
        _anim = GetComponent<Animator>();
    }

    void Update()
    {
        InputsPlayer();
        Move();
        Turn();
        Animation();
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

    private void Animation()
    {
        if (_verticalInput != 0)
        {
            _anim.SetBool("IsRunning", true);
        }
        else
        {
            _anim.SetBool("IsRunning", false);
        }
    }
}
