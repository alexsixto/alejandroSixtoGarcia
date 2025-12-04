using UnityEngine;

public class AttackAnimation : MonoBehaviour
{
    //VARIABLES GLOBALES
    private Animator _anim;
    [SerializeField]
    private Collider _swordCollider;

    void Awake()
    { 
        _anim = GetComponent<Animator>(); //Mi variable anim apunta al componente Animator del GameObject con este script
    }



    // Update is called once per frame
    void Update()
    {
        Attack();
    }

    private void Attack()
    {
        if (Input.GetMouseButtonDown(0))
        {
            _anim.SetTrigger("Attack");
        }
    }

    private void OnEnableCollider() //Este método lo llamamos desde Animation
    {
        _swordCollider.enabled = true;
    }

    private void OnDisableCollider()
    {
        _swordCollider.enabled = false;
    }

}
