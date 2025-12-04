using UnityEngine;

public class AttackPinkGirl : MonoBehaviour
{
    //VARIABLES GLOBALES
    [Header("Elements")]
    [SerializeField]
    private GameObject _projectil;
    [SerializeField]
    private Transform _shootPoint;
    [SerializeField]
    private float _timeDestroyProjectil;

    [Header("Physics")]
    [SerializeField]
    private float _thrustY;
    [SerializeField]
    private float _thrustZ;

    // Update is called once per frame
    void Update()
    {
        Shoot();
    }

    private void Shoot() //También puede emplearse un solo método, si ponemos el condicional dentro de CreateProjectile
    {
        if (Input.GetMouseButtonDown(0))
        {
            CreateProjectil();
        }
    }

    private void CreateProjectil()
    {
        GameObject projectil = Instantiate(_projectil, _shootPoint.position, _shootPoint.rotation); //Instanciamos nuestro proyectil
        Destroy(projectil, _timeDestroyProjectil);

        Rigidbody rbProjectil = projectil.GetComponent<Rigidbody>(); //Accedemos al componente RigidBody del proyectil instanciado
        rbProjectil.AddForce(Vector3.up * _thrustY); //Aplicamos una fuerza en el eje Y del mundo
        rbProjectil.AddForce(transform.forward * _thrustZ); //Aplicamos una fuerza en el eje Z del PosRot 
    }
}
