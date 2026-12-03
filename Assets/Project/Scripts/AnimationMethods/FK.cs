public static class FK
{
    public static void ComputeChain(
        MyVector3 basePosition,
        MyQuaternion baseRotation,
        MyQuaternion[] localRotations,
        MyVector3[] localLinks,
        MyVector3[] positions,
        MyQuaternion[] rotations)
    {
        MyQuaternion accumulated = baseRotation;
        MyVector3 p = basePosition;
        positions[0] = p;

        for (int i = 0; i < localRotations.Length; i++)
        {
            accumulated = MyQuaternion.Multiply(accumulated, localRotations[i]).Normalize();
            rotations[i] = accumulated;

            p = p + Rotation3D.QuaternionRot(localLinks[i], accumulated);
            positions[i + 1] = p;
        }
    }
}
