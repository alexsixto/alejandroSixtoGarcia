using UnityEditor.Tilemaps;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class VitaminiMovement : MonoBehaviour
{
    //VARIABLES GLOBALES
    [Header("Velocity")]
    [SerializeField]
    private float _speed;
    [SerializeField]
    private float _smoothTime; //El tiempo que tarda la ardilla en alcanzar la velocidad que queremos:

    [Header("Jump")]
    [SerializeField]
    private float _jumpForce;
    private bool _presJump;

    [Header("Raycast")]
    [SerializeField]
    private Transform _groundCheck; //Desde este transform vacio, lanzamos el rayo para detectar el suelo
    [SerializeField]
    private LayerMask _groundLayer;
    [SerializeField]
    private float _rayLenght;
    
    public bool IsGrounded;

    public Rigidbody2D Rb;

    private Animator _anim;
    private SpriteRenderer _spriteRenderer;

    //La velocidad a la que quiero mover el personaje
    private Vector2 _targetVelocity;
    private Vector2 _dampVelocity;

    [Header("AcornScore")]
    private int _playerAcorns = 0;
    [SerializeField]
    private int _totalAcorns;
    [SerializeField]
    private TextMeshProUGUI _acornScoreUI;
    [Header("Next Level")]
    [SerializeField]
    private int _nextScene;

    private void Awake()
    {
        Rb = GetComponent<Rigidbody2D>();
        _anim = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _presJump = false;       
    }

    private void FixedUpdate()
    {
        Move();
        CanJump();
        Raycast();
        ChangeGravity();

        _acornScoreUI.text = "BELLOTAS \n" + _playerAcorns.ToString() + "/" + _totalAcorns.ToString(); //ToString() es un método preset para convertir número en texto
    }

    private void Update()
    {
        InputsPlayer();
    }

    private void InputsPlayer()
    {
        //Teclas para el desplazamiento horizontal
        float horizontal = Input.GetAxis("Horizontal");
        _targetVelocity = new Vector2(horizontal * _speed, Rb.linearVelocity.y);

        //Tecla de salto
        if (Input.GetKeyDown(KeyCode.W) && IsGrounded)
        { 
            _presJump = true;
        }

        Animation(horizontal); //Mandando la variable local de esta manera, puedo usar su valor en el método Animation, y me ahorro una variable global.
        Flip(horizontal);
    }

    private void Move()
    {
        Rb.linearVelocity = Vector2.SmoothDamp(Rb.linearVelocity, _targetVelocity, ref _dampVelocity, _smoothTime);
    }

    public void ResetVelocity() //Tenemos que llamar este método desde VitaminiHealth
    {
        _targetVelocity = Vector2.zero; //Si la ardilla tiene la velocidad máxima al recibir daño, esta vuelve a la velocidad inicial
    }

    private void CanJump()
    {
        if (_presJump == true)
        {
            Jump();
        }
    }

    private void Jump()
    {
        Rb.AddForce(Vector2.up * _jumpForce);
        _presJump = false;
    }

    private void ChangeGravity()
    {
        if (Rb.linearVelocityY < 0.0f)
        {
            Rb.gravityScale = 10.0f;
        }
        else
        {
            Rb.gravityScale = 1.0f;
        }

    }

    private void Raycast()
    {
        IsGrounded = Physics2D.Raycast(_groundCheck.position, Vector2.down, _rayLenght, _groundLayer);
        Debug.DrawRay(_groundCheck.position, Vector2.down * _rayLenght, Color.magenta);
    }

    private void Animation(float h)
    {
        if(h != 0.0f)
        {
            _anim.SetBool("IsRunning", true);
        }
        else
        {
            _anim.SetBool("IsRunning", false);
        }

        _anim.SetBool("IsJumping", !IsGrounded);
    }

    private void Flip(float h)
    {
        if(h > 0.0f)
        {
            _spriteRenderer.flipX = false;
        }
        else if(h < 0.0f)
        {
            _spriteRenderer.flipX = true;
        }
    }

    private void OnCollisionEnter2D(Collision2D infoCollision)
    {
        if (infoCollision.collider.CompareTag("Acorn")) //Recolección de bellotas
        {
            Destroy(infoCollision.collider.gameObject);
            _playerAcorns ++;

            if (_playerAcorns == _totalAcorns)
            {
                OpenNewScene();
            }
        }
    }

    private void OpenNewScene()
    {
            SceneManager.LoadScene(_nextScene);           
    }
}
