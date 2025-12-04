using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    //Variables Globales
    [SerializeField]
    //private Color _myColor = Color.blue;
    private Color _myColor = new Color(1.0f, 0.9f, 0.8f, 1.0f); //menos de 32 bits o RGB antiguo
    [SerializeField]
    private Color32 _myTrueColor = new Color32(222, 100, 255, 255); //32 bits, sRGB, true Color 
    [SerializeField]
    private Vector2
        _myVector2 = new Vector2(3.0f, 4.0f);
    [SerializeField]
    private Vector3
        _myVector3 = new Vector3(1.0f, 2.0f, 3.0f);
    [SerializeField]
    private Quaternion _myQuaternion = Quaternion.identity;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
