using UnityEngine;

public class VitaminiAttack : MonoBehaviour
{
    //VARIABLES GLOBALES
    [SerializeField]
    private VitaminiMovement _vitaminiMovementScript;
    [SerializeField]
    private float _jumpForce;

    private void OnCollisionEnter2D(Collision2D infoCollision)
    {
        if (infoCollision.collider.CompareTag("Ant")) //Si saltamos sobre una hormiga
        {
            AttackEnemy(infoCollision.gameObject); //Llamamos a este método, dándole la información del gameObject con que colisionamos
        }
    }

    private void AttackEnemy(GameObject enemy) //Ese gameObject es enemy
    {
        if (_vitaminiMovementScript.IsGrounded == true)
        {
            return; //si Vitamini está en el suelo, sale del método
        }

        _vitaminiMovementScript.Rb.AddForce(Vector2.up * _jumpForce);

        enemy.GetComponent<Animator>().SetTrigger("Death");
        Destroy(enemy, 0.2f);
    }
}
