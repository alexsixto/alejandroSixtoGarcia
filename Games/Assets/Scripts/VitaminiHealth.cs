using UnityEngine;
using UnityEngine.UI; //IMPORTANTÍSIMO PARA PROGRAMAR INTERFACES 

public class VitaminiHealth : MonoBehaviour
{
    // VARIABLES GLOBALES  

    [Header("Health")]
    [SerializeField]
    private float _maxHealth;
    private float _currentHealth;

    [Header ("Death")]
    [SerializeField]
    private float _forceJumpDeath;
    private Animator _anim;

    [Header("UI")]
    [SerializeField]
    private Image _acorn;
    [SerializeField]
    private float _damageUI;

    private VitaminiMovement _vitaminiMovementScript;

    private void Awake()
    {
        _anim = GetComponent<Animator>();
        _vitaminiMovementScript = GetComponent<VitaminiMovement>();

        _currentHealth = _maxHealth;
    }

    public void TakeDamage(float damageAmount) //TIENE QUE SER ESTE ORDEN
    {
        if (_anim.GetBool("IsHurt") == true || _currentHealth <= 0.0f) // Si la ardilla acaba de ser herida o no tiene salud, no se puede volver a herir
        {
            return;
        } 

        _currentHealth -= damageAmount; 
        _acorn.fillAmount = _currentHealth / _maxHealth; //Siempre se reduce así la barra de salud de la interfaz
        _anim.SetBool("IsHurt", true);
        _vitaminiMovementScript.ResetVelocity(); //Llamamos al método público que resetea la velocidad

        if (_currentHealth <= 0.0f)
        {
            Death();
            return; //Una vez muere, no puede volver a recibir daño
        }


        Invoke("IsHurtFalse", 1.0f); //Tras recibir daño, en un segundo volvemos a establecer el bool isHurt como falso, para que pueda volver a recibir daño
    }

    private void IsHurtFalse()
    {
        _anim.SetBool("IsHurt", false);
    }

    private void Death()
    {
        GetComponent<CircleCollider2D>().enabled = false; //Cuando muere, la ardilla tiene que poder caer para abajo, atravesando el ground
        GetComponent<Rigidbody2D>().AddForce(Vector2.down * _forceJumpDeath); //animación: la ardilla al morir salta y se cae de la pantalla
    }
}
