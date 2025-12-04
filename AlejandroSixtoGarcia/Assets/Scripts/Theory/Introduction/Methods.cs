using UnityEngine;

public class Methods : MonoBehaviour
{
    private void Awake()
    {
        Debug.Log("Soy el Awake, me ejecuto en primer lugar " + Time.deltaTime);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Soy el Start, me ejecuto en segundo lugar " + Time.deltaTime);
    }

    private void FixedUpdate()
    {
        Debug.Log("Soy el FixedUpdate, me ejecuto constantemente en tercer lugar " + Time.deltaTime);
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log("Soy el Update, me ejecuto en cuarto lugar " + Time.deltaTime);
    }

    private void LateUpdate()
    {
        Debug.Log("Soy el LateUpdate, me ejecuto en quinto lugar " + Time.deltaTime);
    }
}
