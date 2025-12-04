using UnityEngine;

public class Clon : MonoBehaviour
{
    //VARIABLES GLOBALES
    [SerializeField]
    private GameObject _bullet;
    [SerializeField]
    private Transform _positionBullet;
    [SerializeField]
    private float _thrustBulletZ;
    [SerializeField]
    private float _thrustBulletY;
    [SerializeField]
    private float _timeDestroyBullet;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        CreateBullets();
    }

    private void CreateBullets()
    {
        if (Input.GetMouseButtonDown(0)) 
        {
            GameObject cloneBullets = Instantiate(_bullet, _positionBullet.position, _positionBullet.rotation); //Instanciamos siempre prefabs indicando el GameObject a instaciar, su posición y rotación

            Destroy(cloneBullets, _timeDestroyBullet); //Destruimos el prefab instanciado pasados unos segundos
            //Destroy(this) --> Destruye el script. Sirve, por ejemplo, para dejar el cadáver de nuestro enemigo sin vida antes de destruir el objeto.
            //Destroy(gameObject) --> Destruye el objeto al que está asociado el script. En este caso el prefab del cerdo.

            Rigidbody rbBullets = cloneBullets.GetComponent<Rigidbody>(); //Accedemos al componente RigidBody del prefab instanciado
            rbBullets.AddForce(transform.forward * _thrustBulletZ); //Aplicamos una fuerza en el eje Z
            rbBullets.AddForce(Vector3.up * _thrustBulletY); //Aplicamos una fuerza en el eje Y
        }
    }
}
