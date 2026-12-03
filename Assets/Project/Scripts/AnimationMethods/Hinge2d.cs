using UnityEngine;

[System.Serializable]
public class Hinge2d
{
    public float maxAngle;
    public float minAngle;
    private float currentAngle = 0.0f;

    public MyVector3 axis = MyVector3.forward;

    public Hinge2d() { }

    public Hinge2d(float maxAngle, float minAngle) {

     this.maxAngle = maxAngle;
     this.minAngle = minAngle;
    }

    public float AngleConstraint(float angle) {

        return MyMath.Clamp(angle, minAngle, maxAngle);

    }

    public float GetRotation(float targetAngle) {

        float constrainedAngle= AngleConstraint(targetAngle);
        float deltaAngle = constrainedAngle - currentAngle;
        currentAngle = constrainedAngle;
        return deltaAngle;
    }


}
