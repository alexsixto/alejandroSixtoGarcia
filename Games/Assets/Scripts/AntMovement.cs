using UnityEditor.Tilemaps;
using UnityEngine;

public class AntMovement : MonoBehaviour
{

    //VARIABLES GLOBALES
    [SerializeField]
    //Los puntos entre los que se mueve la hormiga o el transform de la hormiga
    private Transform[] _wayPointsArray;
    [SerializeField]
    //La posición de los transform anteriores o entre los que se mueve la hormiga
    private Vector2[] _positionArray;
    private Vector3 _posToGo;
    private int _index;
    private SpriteRenderer _spriteRenderer;
    private Animator _animator;

    [SerializeField]
    private float _antSpeed;
    [SerializeField]
    private float _antAttackSpeed;
    [SerializeField]
    private float _animatorSpeed;
    [SerializeField]
    private GameObject _player;
    [SerializeField]
    private float _attackRange;


    void Awake()
    {
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        //El vector de posiciones, inicialmente es igual que la distancia entre los wayPoints
        _positionArray = new Vector2[_wayPointsArray.Length];
        for (int i = 0; i < _wayPointsArray.Length; i++)
        {
            _positionArray[i] = _wayPointsArray[i].position;
        }

        //Asigno el primer elemento del positionArray [0] a Vector posToGo
        _posToGo = _positionArray[0];
        
    }

    private void Update()
    {
        if (Vector2.Distance(transform.position, _player.transform.position) <= _attackRange)
        {
            AttackPlayer();
        }
        else
        {
            ChangeTargetPos();
            _antSpeed = 1.0f;
            _animator.speed = 1.0f;
        }
            
        //cambia el valor del vector del transform position al posToGo
        transform.position = Vector3.MoveTowards(transform.position, _posToGo, _antSpeed * Time.deltaTime);

        FlipAnim();
    }


    private void ChangeTargetPos()
    {
        if (transform.position == _posToGo) //si llegamos al punto que tenemos que ir
        {
            if (_index == _positionArray.Length - 1) //vuelvo al puntom inicial si es el último punto del array
            {
                _index = 0;
            }
            else //si no es el último punto, voy al siguiente punto del array
            {
                _index++;
            }
            _posToGo = _positionArray[_index];
        }

    }

    private void FlipAnim()
    {
        if(_posToGo.x > transform.position.x)
        {
            _spriteRenderer.flipX = true;
        }
        else if (_posToGo.x < transform.position.x)
        {
            _spriteRenderer.flipX = false;
        }
    }

    public void AttackPlayer()
    {
        _animator.speed = _animatorSpeed;
        _posToGo = new Vector2(_player.transform.position.x, _posToGo.y);
        _antSpeed = _antAttackSpeed;
    }

    private void OnCollisionEnter2D(Collision2D infoCollision)
    {
        if(infoCollision.collider.CompareTag("Player") && //La hormiga solo puede dañar a un collider con la etiqueta Player
            infoCollision.collider.GetComponent<VitaminiMovement>().IsGrounded == true) //La hormiga solo puede dañar al jugador cuando está en el suelo
        {
            infoCollision.collider.GetComponent<VitaminiHealth>().TakeDamage(20.0f); //A la variable dentro de los paréntesis del método público 'TakeDamage': (damageAmount), le damos un valor de 20
        }
    }
}
