using UnityEngine;
using System.Collections.Generic; 

public class TestJoint : MonoBehaviour
{
    public Transform baseJoint;
    public Transform ballJoint;
    public Transform endEffector;

    public List<Transform> joints;

    public float targetSwingXDegrees; 
    public float targetSwingYDegrees;
    public float targetTwistDegrees;

    public float coneAngleLimit = 60f; 
    public float minTwist = -30f; 
    public float maxTwist = 30f;

    private MyQuaternion initialJointPosition; 
    private MyVector3 Link;

    private bool rotate = true;

    private void Start()
    {
        MyQuaternion startingRotation = ballJoint.rotation;
        initialJointPosition = new MyQuaternion(startingRotation.w, startingRotation.x,
                                                startingRotation.y, startingRotation.z);
        initialJointPosition.Normalize(); 

        Link = endEffector.position - ballJoint.position;

        joints.Add(baseJoint); 
        joints.Add(ballJoint); 
        joints.Add(endEffector); 
    }

    private void Update()
    {
        if (rotate)
        {
            float swingX = MyMath.DegreesToRadians(targetSwingXDegrees);
            float swingY = MyMath.DegreesToRadians(targetSwingYDegrees);
            float twist = MyMath.DegreesToRadians(targetTwistDegrees);

            MyQuaternion requestedSwing = SwingTwist.FromSwingCoordinates(new MyVector2(swingX, swingY));
            MyQuaternion requestedTwist = new MyQuaternion(new MyVector3(0f, 0f, 1f), twist);
            MyQuaternion requested = MyQuaternion.Multiply(requestedSwing, requestedTwist);

            float coneLimit = MyMath.DegreesToRadians(coneAngleLimit);
            float lowerTwist = MyMath.DegreesToRadians(minTwist);
            float upperTwist = MyMath.DegreesToRadians(maxTwist);

            BallAndSocket constraint = new BallAndSocket(coneLimit, lowerTwist, upperTwist);

            MyQuaternion constrained = constraint.Constrain(requested);
            FK.ApplyFK(joints, constrained, 1);

            rotate = false;
        }
        
    }
}
