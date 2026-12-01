using UnityEngine;

public class MouseWorldPosition : MonoBehaviour
{
    [SerializeField] private LayerMask hitLayers;
    [SerializeField] private GameObject obj;
    private Camera mainCam;

    void Start() => mainCam = Camera.main;

    void Update()
    {
        Ray ray = mainCam.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, MyMath.Infinity, hitLayers))
        {
            MyVector3 worldPos = hit.point;
            obj.transform.position = worldPos;
        }
    }
}