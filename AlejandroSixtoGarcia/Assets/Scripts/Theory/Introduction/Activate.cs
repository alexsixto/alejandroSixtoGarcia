using UnityEngine;

public class Activate : MonoBehaviour
{
    //VARIABLES GLOBALES
    [SerializeField]
    private GameObject _myCamera;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        ActivateCamera();
    }

    private void ActivateCamera() 
    {
        if (Input.GetKeyDown(KeyCode.V))
        {
            _myCamera.SetActive(false);
        }

        if (Input.GetKeyDown(KeyCode.B))
        {
            _myCamera.SetActive(true);
        }

    }
}
