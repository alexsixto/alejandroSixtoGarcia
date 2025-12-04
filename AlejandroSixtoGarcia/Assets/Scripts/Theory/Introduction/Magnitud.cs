using UnityEngine;

public class Magnitud : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 alex = new Vector2(0.0f, 0.0f);
        Vector2 pablo = new Vector2(5.0f, 4.0f);

        float lenght = pablo.magnitude;
        Debug.Log("La distancia entre los sujetos es: " + lenght);

        Debug.DrawLine(alex, pablo, Color.red);
    }
}
