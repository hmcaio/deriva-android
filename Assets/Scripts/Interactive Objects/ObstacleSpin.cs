// SPDX-License-Identifier: GPL-3.0-or-later
using UnityEngine;

// Spins a position-locked obstacle as its 2014 Rigidbody did under its ConstantForce. The body
// has to be kinematic to keep its concave collider, and forces do not move kinematic bodies,
// so the torque, damping and mass are read from those components and integrated here.
[RequireComponent(typeof(Rigidbody), typeof(ConstantForce))]
public class ObstacleSpin : MonoBehaviour
{
    // Both of the mesh at scale 1, as a solid of uniform density
    [SerializeField] float gyrationSquared;  //About the torque axis, through the centre of mass
    [SerializeField] Vector3 centreOfMass;

    Rigidbody body;
    Vector3 axis, centre;
    float acceleration, speed;  //rad/s² and rad/s

    void Start()
    {
        body = GetComponent<Rigidbody>();
        Vector3 torque = GetComponent<ConstantForce>().relativeTorque;
        float scale = transform.lossyScale.x;  //The obstacles are scaled uniformly

        axis = torque.normalized;
        acceleration = torque.magnitude / (body.mass * gyrationSquared * scale * scale);
        centre = transform.TransformPoint(centreOfMass);
    }

    void FixedUpdate()
    {
        speed += acceleration * Time.fixedDeltaTime;
        speed *= 1f - body.angularDamping * Time.fixedDeltaTime;
        speed = Mathf.Min(speed, body.maxAngularVelocity);

        Quaternion turned = body.rotation * Quaternion.AngleAxis(speed * Mathf.Rad2Deg * Time.fixedDeltaTime, axis);
        body.MoveRotation(turned);
        body.MovePosition(centre - turned * Vector3.Scale(centreOfMass, transform.lossyScale));
    }
}
