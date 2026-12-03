using System.Collections.Generic;
using UnityEngine;

public class MyRobotController : MonoBehaviour
{
    public Rigidbody rb;
    public Transform baseBlock;
    public Transform shoulderBlock;
    public Transform elbowBlock;
    public Transform claw;
    public Transform package;
    public Rigidbody packageBody;

    private MyVector3 mountOffset = new MyVector3(0.8f, 0.5f, 0f);
    private float columnLength = 0.6f;
    private float arm1Length = 2.6f;
    private float arm2Length = 2.6f;
    private MyVector3 clawHalfSize = new MyVector3(0.5f, 0.125f, 0.4f);

    // Límites en radianes
    private Hinge2d baseHinge = new Hinge2d(3.1f, -3.1f) { axis = new MyVector3(0, 1, 0) };
    private Hinge2d shoulderHinge = new Hinge2d(1.6f, -0.4f) { axis = new MyVector3(0, 0, -1) };
    private Hinge2d elbowHinge = new Hinge2d(2.6f, 0f) { axis = new MyVector3(0, 0, -1) };
    private float jointSpeedDeg = 50f;
    private float smoothing = 8f;

    private float grabDistance = 0.4f;
    private float maxReleaseHeight = 0.5f;
    private float rotateObjectSpeedDeg = 90f;

    // base, hombro, codo
    private float[] angles = { 0f, 0.35f, 1.75f };
    private float[] targetAngles = { 0f, 0.35f, 1.75f };

    private MyVector3[] positions = new MyVector3[4];
    private MyQuaternion[] rotations = new MyQuaternion[3];
    private List<LineRenderer> links = new List<LineRenderer>();

    private bool holding;
    private float heldYaw;
    private MyVector3 heldOffset;
    private MyQuaternion heldRotOffset;
    private MyVector3 lastValidPos;
    private MyQuaternion lastValidRot;

    public bool IsHolding { get { return holding; } }
    public string Message { get; private set; } = "";

    public float GetAngleDeg(int joint) { return MyMath.RadiansToDegrees(angles[joint]); }

    public void RotateJoint(int joint, float direction, float dt)
    {
        float a = targetAngles[joint] + direction * MyMath.DegreesToRadians(jointSpeedDeg) * dt;
        targetAngles[joint] = GetHinge(joint).AngleConstraint(a);
    }

    public void RotateHeldObject(float direction, float dt)
    {
        if (holding) heldYaw += direction * MyMath.DegreesToRadians(rotateObjectSpeedDeg) * dt;
    }

    public void GrabOrRelease()
    {
        if (holding) Release();
        else Grab();
    }

    public void Grab()
    {
        MyVector3 grabPoint = ClawPosition() - new MyVector3(0f, clawHalfSize.y + 0.25f, 0f);
        float d = MyVector3.Distance(grabPoint, package.position);
        if (d > grabDistance) { Message = "Demasiado lejos del objeto"; return; }

        // Guardamos la pos relativa a la pinza para q el objeto no salte al cogerlo
        MyQuaternion clawInv = ClawRotation().Conjugate();
        MyVector3 packagePos = package.position;
        heldOffset = clawInv.Rotate(packagePos - ClawPosition());
        heldRotOffset = MyQuaternion.Multiply(clawInv, package.rotation).Normalize();

        holding = true;
        heldYaw = 0f;
        packageBody.isKinematic = true;
        Message = "Objeto cogido";
    }

    public void Release()
    {
        // Solo se suelta si sta cerca de lo q tiene debajo
        MyVector3 packagePos = package.position;
        MyVector3 origin = packagePos - new MyVector3(0f, 0.2f, 0f);
        RaycastHit hit;
        if (Physics.Raycast(origin, -MyVector3.up, out hit, 50f) && (origin.y - 0.05f) - hit.point.y > maxReleaseHeight)
        {
            Message = "Demasiado alto, baja la grúa para soltarlo";
            return;
        }

        holding = false;
        packageBody.isKinematic = false;
        packageBody.linearVelocity = MyVector3.zero;
        Message = "Objeto soltado";
    }

    private void Start()
    {
        lastValidPos = rb.position;
        lastValidRot = rb.rotation;

        for (int i = 0; i < 3; i++)
        {
            LineRenderer line = new GameObject("Link_" + i).AddComponent<LineRenderer>();
            line.transform.SetParent(transform);
            line.positionCount = 2;
            line.startWidth = 0.15f;
            line.endWidth = 0.15f;
            line.material = new Material(Shader.Find("Sprites/Default"));
            line.startColor = Color.white;
            line.endColor = Color.white;
            links.Add(line);
        }
    }

    private void Update()
    {
        float k = MyMath.Min(1f, smoothing * Time.deltaTime);
        float[] newAngles = new float[3];
        for (int i = 0; i < 3; i++)
            newAngles[i] = angles[i] + (targetAngles[i] - angles[i]) * k;

        string hitName;
        ComputeFK(transform.position, transform.rotation, angles);
        bool wasFree = IsFree(out hitName);

        ComputeFK(transform.position, transform.rotation, newAngles);
        if (IsFree(out hitName) || !wasFree)
        {
            angles = newAngles;
        }
        else
        {
            for (int i = 0; i < 3; i++) targetAngles[i] = angles[i];
            Message = "La grúa choca con " + hitName;
        }
    }

    // Si al mover el robot la grua choca se devuelve a la ultima pos valida
    private void FixedUpdate()
    {
        ComputeFK(rb.position, rb.rotation, angles);
        string hitName;
        if (IsFree(out hitName))
        {
            lastValidPos = rb.position;
            lastValidRot = rb.rotation;
        }
        else
        {
            rb.position = lastValidPos;
            rb.rotation = lastValidRot;
            rb.linearVelocity = MyVector3.zero;
            rb.angularVelocity = MyVector3.zero;
            Message = "La grúa choca con " + hitName;
        }
    }

    private void LateUpdate()
    {
        ComputeFK(transform.position, transform.rotation, angles);
        UpdateVisuals();
    }

    private void ComputeFK(MyVector3 bodyPos, MyQuaternion bodyRot, float[] a)
    {
        MyQuaternion[] local =
        {
            new MyQuaternion(baseHinge.axis, a[0]),
            new MyQuaternion(shoulderHinge.axis, a[1]),
            new MyQuaternion(elbowHinge.axis, a[2])
        };
        MyVector3[] linksLocal =
        {
            new MyVector3(0f, columnLength, 0f),
            new MyVector3(0f, arm1Length, 0f),
            new MyVector3(0f, arm2Length, 0f)
        };

        MyVector3 mount = bodyPos + bodyRot.Rotate(mountOffset);
        FK.ComputeChain(mount, bodyRot, local, linksLocal, positions, rotations);
    }

    // La pinza solo gira con la base
    private MyQuaternion ClawRotation() { return rotations[0]; }
    private MyVector3 ClawPosition() { return positions[3]; }

    private MyVector3 HeldPosition()
    {
        return ClawPosition() + ClawRotation().Rotate(heldOffset);
    }

    private MyQuaternion HeldRotation()
    {
        MyQuaternion q = MyQuaternion.Multiply(ClawRotation(), new MyQuaternion(MyVector3.up, heldYaw));
        return MyQuaternion.Multiply(q, heldRotOffset).Normalize();
    }

    private bool IsFree(out string hitName)
    {
        for (int i = 0; i < 3; i++)
            if (Blocked(Physics.OverlapCapsule(positions[i], positions[i + 1], 0.1f), out hitName)) return false;

        if (Blocked(Physics.OverlapBox(ClawPosition(), clawHalfSize, ClawRotation()), out hitName)) return false;

        if (holding)
        {
            Collider[] hits = Physics.OverlapBox(HeldPosition(), new MyVector3(0.24f, 0.24f, 0.24f), HeldRotation());
            foreach (Collider c in hits)
            {
                if (c.attachedRigidbody == packageBody) continue;
                hitName = c.name;
                return false;
            }
        }

        hitName = "";
        return true;
    }

    private bool Blocked(Collider[] hits, out string hitName)
    {
        foreach (Collider c in hits)
        {
            if (c.attachedRigidbody == rb || c.attachedRigidbody == packageBody) continue;
            hitName = c.name;
            return true;
        }
        hitName = "";
        return false;
    }

    private void UpdateVisuals()
    {
        baseBlock.position = positions[0] + rotations[0].Rotate(new MyVector3(0f, columnLength * 0.5f, 0f));
        baseBlock.rotation = rotations[0];
        shoulderBlock.position = positions[1];
        shoulderBlock.rotation = rotations[1];
        elbowBlock.position = positions[2];
        elbowBlock.rotation = rotations[2];
        claw.position = ClawPosition();
        claw.rotation = ClawRotation();

        for (int i = 0; i < links.Count; i++)
        {
            links[i].SetPosition(0, positions[i]);
            links[i].SetPosition(1, positions[i + 1]);
        }

        if (holding)
        {
            package.position = HeldPosition();
            package.rotation = HeldRotation();
        }
    }

    private Hinge2d GetHinge(int joint)
    {
        if (joint == 0) return baseHinge;
        if (joint == 1) return shoulderHinge;
        return elbowHinge;
    }
}
