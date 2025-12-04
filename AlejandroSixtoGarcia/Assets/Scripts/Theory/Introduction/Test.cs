using UnityEngine;

public class Test : MonoBehaviour
{

    // Update is called once per frame
    void Update()
    {
        Vector2 myOrigin = new Vector2(0f, 0f);
        Vector2 myEnd = new Vector2(2.0f, 2.0f);
        Debug.DrawLine(myOrigin, myEnd, Color.red);
    }
}
