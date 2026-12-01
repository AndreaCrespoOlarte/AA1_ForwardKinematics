using UnityEngine;

public class Simulation : MonoBehaviour
{

    public Transform objectA;
    public Transform objectB;
    public Transform objectC;
    public Transform objectD;

    public float time = 0.0f;
    public float dt = 0.1f;

    private MyVector2 initialPositionA;
    private MyVector2 initialPositionB;
    private MyVector2 initialPositionC;
    private MyVector2 initialPositionD;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    { 
        initialPositionA = objectA.position;
        initialPositionB = objectB.position;
        initialPositionC = objectC.position;
        initialPositionD = objectD.position;

    }

    // Update is called once per frame
    void Update()
    {
        float angle = time;

        MyVector2 pA = Rotation2D.MatrixRot(initialPositionA, angle);
        MyVector2 pB = Rotation2D.ComplexRot(initialPositionB, angle);
        MyVector3 pC = Rotation3D.MatrixRot(initialPositionC, angle, "z");

        MyVector3 axis = new MyVector3(0.0f, 0.0f, 1.0f);
        MyVector3 pD = Rotation3D.QuaternionRot(initialPositionD, angle, axis);

        objectA.position = new MyVector3(pA.x, pA.y, 0);
        objectB.position = new MyVector3(pB.x, pB.y, 0);
        objectC.position = pC;
        objectD.position = pD;

        time += dt;
        
    } 
}
