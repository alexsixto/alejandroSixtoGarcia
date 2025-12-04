using UnityEngine;

public class BallCollision : MonoBehaviour
{
    //VARIABLES GLOBALES
    [SerializeField]
    private Material _mat;

    private void OnCollisionEnter(Collision infoCollision)
    {
       
       Debug.Log("BOOM");

        if (infoCollision.collider.CompareTag("Enemy")) //Accedo al collider del objeto con el que colisiona la bola y compruebo si tiene el tag "Enemy"
        {
            infoCollision.gameObject.GetComponent<Renderer>().material = _mat; //Si el tag es "Enemy", cambio el material del objeto por el material asignado a la variable _mat
        }       
    }

    private void OnTriggerEnter(Collider infoCollider) //Hay que activar "Is Trigger" dentro del collider del proyectil con este script
    {
        if (infoCollider.CompareTag("Enemy")) //No es necesario .collider
        {
            Destroy(infoCollider.gameObject); //Destruyo el objeto enemigo
        }
    }
}
