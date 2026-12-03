using UnityEngine;

public class RobotInputHandler : MonoBehaviour
{
    public MyRobotController robot;

    private void Update()
    {
        float dt = Time.deltaTime;

        robot.RotateJoint(0, Axis(KeyCode.E, KeyCode.Q), dt); // girar grua
        robot.RotateJoint(1, Axis(KeyCode.F, KeyCode.R), dt); // joint1
        robot.RotateJoint(2, Axis(KeyCode.G, KeyCode.T), dt); // joint2
        robot.RotateHeldObject(Axis(KeyCode.X, KeyCode.Z), dt); // girar objeto

        if (Input.GetKeyDown(KeyCode.Space)) robot.GrabOrRelease();
    }

    private float Axis(KeyCode positive, KeyCode negative)
    {
        float v = 0f;
        if (Input.GetKey(positive)) v += 1f;
        if (Input.GetKey(negative)) v -= 1f;
        return v;
    }
}
