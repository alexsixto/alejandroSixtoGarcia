using UnityEngine;

public class CloneEgg : MonoBehaviour
{
    //VARIABLES GLOBALES
    [SerializeField]
    private GameObject _egg;
    [SerializeField]
    private Transform _positionEgg;

    // Update is called once per frame
    void Update()
    {
        LayEgg();
    }

    private void LayEgg()
    {
        if (Input.GetMouseButtonDown(0))
        {
            GameObject cloneEgg = Instantiate(_egg, _positionEgg.position, _positionEgg.rotation);
        }
    }
}
