using UnityEngine;

public class PlayerAttackAnim : MonoBehaviour
{
    //VARIABLES GLOBALES
    private Animator _anim;
    [SerializeField]
    private Collider _swordCollider;

    void Awake()
    {
        _anim = GetComponent<Animator>();
    }

    void Update()
    {
        AttackAnim();
    }

    private void AttackAnim()
    {
        if (Input.GetMouseButtonDown(0))
        {
            _anim.SetTrigger("Attack");
        }
    }

    private void OnEnableCollider()
    {
        _swordCollider.enabled = true;
    }

    private void OnDisableCollider()
    {
        _swordCollider.enabled = false;
    }
}
