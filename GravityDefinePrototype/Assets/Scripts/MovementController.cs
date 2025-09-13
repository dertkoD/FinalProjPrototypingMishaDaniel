using UnityEngine;

public class MovementController : MonoBehaviour
{
    [Header("Assign")]
    public WheelJoint2D driveJoint;   // заднее колесо (WheelJoint2D на колесе)
    public Rigidbody2D rb;            // Rigidbody2D рамы

    [Header("Engine")]
    public bool forwardIsNegative = true;
    public float forwardSpeedDeg = 1000f;
    public float reverseSpeedDeg = 800f;
    public float maxMotorTorque = 9000f;

    [Header("Lean / Balance")]
    public float keyLeanTorque = 70f;
    public float airLeanMultiplier = 1.3f;
    public float maxAngularVelDeg = 900f;

    [Header("Ground heuristic")]
    public float groundVelYThreshold = 2.5f;
    public float groundedAngVelThreshold = 500f;

    public KeyCode fwd1 = KeyCode.W,    fwd2 = KeyCode.UpArrow;
    public KeyCode back1 = KeyCode.S,   back2 = KeyCode.DownArrow;
    public KeyCode leanL1 = KeyCode.A,  leanL2 = KeyCode.LeftArrow;
    public KeyCode leanR1 = KeyCode.D,  leanR2 = KeyCode.RightArrow;

    void FixedUpdate()
    {
        if (!driveJoint || !rb) return;

        bool fwd   = Input.GetKey(fwd1)  || Input.GetKey(fwd2);
        bool back  = Input.GetKey(back1) || Input.GetKey(back2);
        bool leanL = Input.GetKey(leanL1) || Input.GetKey(leanL2);
        bool leanR = Input.GetKey(leanR1) || Input.GetKey(leanR2);
        if (fwd && back) { fwd = back = false; }

        var m = driveJoint.motor;
        float sign = forwardIsNegative ? -1f : 1f;

        if (fwd)  { m.motorSpeed = sign * forwardSpeedDeg;  m.maxMotorTorque = maxMotorTorque; driveJoint.useMotor = true;  driveJoint.motor = m; }
        else if (back) { m.motorSpeed = -sign * reverseSpeedDeg; m.maxMotorTorque = maxMotorTorque; driveJoint.useMotor = true; driveJoint.motor = m; }
        else driveJoint.useMotor = false;

        float leanInput = (leanR ? 1f : 0f) - (leanL ? 1f : 0f);
        bool grounded = Mathf.Abs(rb.linearVelocity.y) < groundVelYThreshold && Mathf.Abs(rb.angularVelocity) < groundedAngVelThreshold;
        float torque = keyLeanTorque * leanInput * (grounded ? 1f : airLeanMultiplier);

        rb.AddTorque(-torque, ForceMode2D.Force);
        rb.angularVelocity = Mathf.Clamp(rb.angularVelocity, -maxAngularVelDeg, maxAngularVelDeg);
    }
}
