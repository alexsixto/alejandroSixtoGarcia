using UnityEngine;

public class LookAtBlueCube : MonoBehaviour
{
    //VARIABLES GLOBALES
    [SerializeField]
    private Transform _blueCube;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        LookBlueCube();
    }

    private void LookBlueCube() 
    {
        transform.LookAt(_blueCube);
    }
}
