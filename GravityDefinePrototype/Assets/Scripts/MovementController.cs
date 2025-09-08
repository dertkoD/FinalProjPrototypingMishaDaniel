using UnityEngine;

public class MovementController : MonoBehaviour
{
    [Header("Assign")]
    public HingeJoint2D driveJoint;  // Driven wheel
    public Rigidbody2D _rb;

    [Header("Engine")]
    public bool forwardIsNegative = true; // In many 2D setups, forward hinge speed is negative; flip if inverted
    public float forwardSpeedDeg = 1000f; // Target motor speed (deg/s) while holding forward
    public float reverseSpeedDeg = 800f;  // Target motor speed (deg/s) while holding backward
    public float maxMotorTorque = 9000f;  // Motor strength 

    [Header("Lean / Balance")]
    public float keyLeanTorque = 70f;     // Torque applied to the frame from A/D keys
    public float airLeanMultiplier = 1.3f;// Lean is stronger in the air
    public float maxAngularVelDeg = 900f; // Clamp frame spin speed (deg/s) to avoid helicoptering

    [Header("Ground heuristic")]
    public float groundVelYThreshold = 2.5f;       // If |vertical velocity| < this → likely grounded
    public float groundedAngVelThreshold = 500f;   // If |angular velocity|   < this → likely grounded

    // Key bindings
    public KeyCode fwd1 = KeyCode.W,    fwd2 = KeyCode.UpArrow;
    public KeyCode back1 = KeyCode.S,   back2 = KeyCode.DownArrow;
    public KeyCode leanL1 = KeyCode.A,  leanL2 = KeyCode.LeftArrow;
    public KeyCode leanR1 = KeyCode.D,  leanR2 = KeyCode.RightArrow;

    void FixedUpdate()
    {
        if (!driveJoint) return;

        // --- INPUT ---
        bool fwd   = Input.GetKey(fwd1)  || Input.GetKey(fwd2);
        bool back  = Input.GetKey(back1) || Input.GetKey(back2);
        bool leanL = Input.GetKey(leanL1) || Input.GetKey(leanL2);
        bool leanR = Input.GetKey(leanR1) || Input.GetKey(leanR2);

        // If both drive keys are pressed, cancel each other (dont move)
        if (fwd && back) { fwd = back = false; }

        // --- DRIVE ---
        var m = driveJoint.motor;
        float sign = forwardIsNegative ? -1f : 1f; // Direction helper for your scene orientation

        if (fwd)
        {
            // Drive forward while key is held
            m.motorSpeed = sign * forwardSpeedDeg;
            m.maxMotorTorque = maxMotorTorque;
            driveJoint.useMotor = true;
            driveJoint.motor = m; // apply modified motor
        }
        else if (back)
        {
            // Drive backward while key is held (same rear wheel)
            m.motorSpeed = -sign * reverseSpeedDeg;
            m.maxMotorTorque = maxMotorTorque;
            driveJoint.useMotor = true;
            driveJoint.motor = m; // apply modified motor
        }
        else
        {
            // No drive keys → disable motor for free coasting
            driveJoint.useMotor = false;
        }

        // --- LEAN / BALANCE ---
        // Combine left/right lean into -1..+1
        float leanInput = (leanR ? 1f : 0f) - (leanL ? 1f : 0f);

        bool grounded = LikelyGrounded();
        float torque = keyLeanTorque * leanInput * (grounded ? 1f : airLeanMultiplier);

        // Apply torque to the frame
        _rb.AddTorque(-torque, ForceMode2D.Force);

        // Limit spin rate to keep the bike controllable
        _rb.angularVelocity = Mathf.Clamp(_rb.angularVelocity, -maxAngularVelDeg, maxAngularVelDeg);
    }

    // Very cheap is grounded heuristic
    // low vertical and angular speeds → likely touching ground.
    bool LikelyGrounded()
    {
        return Mathf.Abs(_rb.linearVelocity.y) < groundVelYThreshold &&
               Mathf.Abs(_rb.angularVelocity) < groundedAngVelThreshold;
    }
}
