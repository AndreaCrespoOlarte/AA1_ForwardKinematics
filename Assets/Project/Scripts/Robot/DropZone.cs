using TMPro;
using UnityEngine;

public class DropZone : MonoBehaviour
{
    public Transform package;
    public MyRobotController robot;
    public Color deliveredColor = Color.green;

    public bool delivered; 

    private Renderer rend;
    private Color originalColor;

    private bool win = false;

    [SerializeField] private TextMeshProUGUI winCanvas;

    private void Start()
    {
        rend = GetComponent<Renderer>();
        originalColor = rend.material.color;
    }

    private void Update()
    {
        MyVector3 p = package.position;
        MyVector3 c = transform.position;
        MyVector3 s = transform.lossyScale;

        bool inside = MyMath.Abs(p.x - c.x) <= s.x * 0.5f && MyMath.Abs(p.z - c.z) <= s.z * 0.5f;
        delivered = inside && !robot.IsHolding;

        rend.material.color = delivered ? deliveredColor : originalColor;

        if (delivered && !win)
        {
            Debug.Log("AAA"); 
            win = true;
            winCanvas.gameObject.SetActive(true);
        }
    }
}
