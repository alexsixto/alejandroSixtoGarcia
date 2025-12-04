using UnityEngine;

public class mouseEvents : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //Estos metodos se ejecutan cuando el raton interactua con el collider del objeto con el script asignado

    private void OnMouseDown()
    {
        Debug.Log("Actúo cuando hago click izquierdo" +
                  "en el collider del objeto");
    }

    private void OnMouseUp()
    {
        Debug.Log("Actúo cuando suelto el click izquierdo" +
                  "del collider del objeto");
    }

    private void OnMouseOver()
    {
        Debug.Log("Actúo cuando el cursor está encima" +
                  "del collider del objeto");
    }

    private void OnMouseEnter()
    {
        Debug.Log("Actúo cuando el cursor entra en el collider");
    }

    private void OnMouseExit()
    {
        Debug.Log("Actúo cuando el cursor sale del collider");
    }

    private void OnMouseDrag()
    {
        Debug.Log("Actúo cuando arrastro el cursor por el collider" +
                  "(manteniendo el click izquierdo)");
    }
}
