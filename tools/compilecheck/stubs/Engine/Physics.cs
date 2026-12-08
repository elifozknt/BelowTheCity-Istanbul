using System;

namespace UnityEngine
{
    public enum ForceMode { Force = 0, Acceleration = 5, Impulse = 1, VelocityChange = 2 }
    public enum RigidbodyInterpolation { None, Interpolate, Extrapolate }
    public enum CollisionDetectionMode { Discrete, Continuous, ContinuousDynamic, ContinuousSpeculative }
    [Flags] public enum RigidbodyConstraints { None = 0, FreezePositionX = 2, FreezePositionY = 4, FreezePositionZ = 8, FreezeRotationX = 16, FreezeRotationY = 32, FreezeRotationZ = 64, FreezePosition = 14, FreezeRotation = 112, FreezeAll = 126 }
    public enum QueryTriggerInteraction { UseGlobal, Ignore, Collide }
    public enum CollisionFlags { None = 0, Sides = 1, Above = 2, Below = 4 }

    public class Rigidbody : Component
    {
        public Vector3 linearVelocity { get; set; }
        public Vector3 angularVelocity { get; set; }
        public float linearDamping { get; set; }
        public float angularDamping { get; set; }
        public float mass { get; set; }
        public bool useGravity { get; set; }
        public bool isKinematic { get; set; }
        public bool detectCollisions { get; set; }
        public RigidbodyInterpolation interpolation { get; set; }
        public CollisionDetectionMode collisionDetectionMode { get; set; }
        public RigidbodyConstraints constraints { get; set; }
        public Vector3 centerOfMass { get; set; }
        public Vector3 worldCenterOfMass => default;
        public Vector3 position { get; set; }
        public Quaternion rotation { get; set; }
        public float maxAngularVelocity { get; set; }
        public float maxLinearVelocity { get; set; }
        public bool automaticCenterOfMass { get; set; }
        public void AddForce(Vector3 f) { }
        public void AddForce(Vector3 f, ForceMode m) { }
        public void AddRelativeForce(Vector3 f, ForceMode m) { }
        public void AddTorque(Vector3 t) { }
        public void AddTorque(Vector3 t, ForceMode m) { }
        public void AddRelativeTorque(Vector3 t, ForceMode m) { }
        public void AddForceAtPosition(Vector3 f, Vector3 p) { }
        public void AddForceAtPosition(Vector3 f, Vector3 p, ForceMode m) { }
        public void AddExplosionForce(float f, Vector3 p, float r) { }
        public void AddExplosionForce(float f, Vector3 p, float r, float up, ForceMode m) { }
        public void MovePosition(Vector3 p) { }
        public void MoveRotation(Quaternion r) { }
        public Vector3 GetPointVelocity(Vector3 p) => default;
        public void Sleep() { }
        public void WakeUp() { }
        public bool IsSleeping() => false;
        public void ResetCenterOfMass() { }
    }

    public class PhysicsMaterial : Object
    {
        public PhysicsMaterial() { } public PhysicsMaterial(string n) { }
        public float dynamicFriction { get; set; } public float staticFriction { get; set; } public float bounciness { get; set; }
        public PhysicsMaterialCombine frictionCombine { get; set; } public PhysicsMaterialCombine bounceCombine { get; set; }
    }
    public enum PhysicsMaterialCombine { Average, Minimum, Multiply, Maximum }

    public class Collider : Component
    {
        public bool enabled { get; set; }
        public bool isTrigger { get; set; }
        public Bounds bounds => default;
        public Rigidbody attachedRigidbody => null;
        public PhysicsMaterial sharedMaterial { get; set; }
        public PhysicsMaterial material { get; set; }
        public float contactOffset { get; set; }
        public Vector3 ClosestPoint(Vector3 p) => p;
        public Vector3 ClosestPointOnBounds(Vector3 p) => p;
        public bool Raycast(Ray r, out RaycastHit h, float d) { h = default; return false; }
    }
    public class BoxCollider : Collider { public Vector3 center { get; set; } public Vector3 size { get; set; } }
    public class SphereCollider : Collider { public Vector3 center { get; set; } public float radius { get; set; } }
    public class CapsuleCollider : Collider { public Vector3 center { get; set; } public float radius { get; set; } public float height { get; set; } public int direction { get; set; } }
    public class MeshCollider : Collider { public Mesh sharedMesh { get; set; } public bool convex { get; set; } }

    public class CharacterController : Collider
    {
        public CollisionFlags Move(Vector3 motion) => CollisionFlags.None;
        public bool SimpleMove(Vector3 s) => false;
        public bool isGrounded => false;
        public Vector3 velocity => default;
        public float radius { get; set; }
        public float height { get; set; }
        public Vector3 center { get; set; }
        public float slopeLimit { get; set; }
        public float stepOffset { get; set; }
        public float skinWidth { get; set; }
        public float minMoveDistance { get; set; }
        public CollisionFlags collisionFlags => CollisionFlags.None;
        public bool enableOverlapRecovery { get; set; }
        public bool detectCollisions { get; set; }
    }

    public struct WheelFrictionCurve
    {
        public float extremumSlip { get; set; } public float extremumValue { get; set; }
        public float asymptoteSlip { get; set; } public float asymptoteValue { get; set; } public float stiffness { get; set; }
    }
    public struct JointSpring { public float spring; public float damper; public float targetPosition; }
    public struct WheelHit
    {
        public Collider collider { get; set; } public Vector3 point { get; set; } public Vector3 normal { get; set; }
        public Vector3 forwardDir { get; set; } public Vector3 sidewaysDir { get; set; } public float force { get; set; }
        public float forwardSlip { get; set; } public float sidewaysSlip { get; set; }
    }
    public class WheelCollider : Collider
    {
        public Vector3 center { get; set; }
        public float radius { get; set; }
        public float suspensionDistance { get; set; }
        public JointSpring suspensionSpring { get; set; }
        public float forceAppPointDistance { get; set; }
        public float mass { get; set; }
        public float wheelDampingRate { get; set; }
        public WheelFrictionCurve forwardFriction { get; set; }
        public WheelFrictionCurve sidewaysFriction { get; set; }
        public float motorTorque { get; set; }
        public float brakeTorque { get; set; }
        public float steerAngle { get; set; }
        public bool isGrounded => false;
        public float rpm => 0f;
        public float sprungMass => 0f;
        public void GetWorldPose(out Vector3 pos, out Quaternion quat) { pos = default; quat = default; }
        public bool GetGroundHit(out WheelHit hit) { hit = default; return false; }
        public void ConfigureVehicleSubsteps(float speedThreshold, int stepsBelow, int stepsAbove) { }
    }

    public struct ContactPoint { public Vector3 point => default; public Vector3 normal => default; public Collider otherCollider => null; public Collider thisCollider => null; }
    public class Collision
    {
        public Collider collider => null; public GameObject gameObject => null; public Transform transform => null;
        public Rigidbody rigidbody => null; public Vector3 relativeVelocity => default; public Vector3 impulse => default;
        public int contactCount => 0; public ContactPoint GetContact(int i) => default; public ContactPoint[] contacts => new ContactPoint[0];
    }
    public class ControllerColliderHit
    {
        public CharacterController controller => null; public Collider collider => null; public Rigidbody rigidbody => null;
        public GameObject gameObject => null; public Transform transform => null; public Vector3 point => default;
        public Vector3 normal => default; public Vector3 moveDirection => default; public float moveLength => 0f;
    }

    public struct RaycastHit
    {
        public Collider collider => null; public Vector3 point { get; set; } public Vector3 normal { get; set; }
        public float distance { get; set; } public Transform transform => null; public Rigidbody rigidbody => null;
        public Vector2 textureCoord => default; public int triangleIndex => 0;
    }

    public static class Physics
    {
        public const int DefaultRaycastLayers = -5;
        public const int AllLayers = -1;
        public const int IgnoreRaycastLayer = 4;
        public static Vector3 gravity { get; set; } = new Vector3(0, -9.81f, 0);
        public static bool autoSyncTransforms { get; set; }
        public static bool Raycast(Vector3 o, Vector3 d) => false;
        public static bool Raycast(Vector3 o, Vector3 d, float max) => false;
        public static bool Raycast(Vector3 o, Vector3 d, float max, int mask) => false;
        public static bool Raycast(Vector3 o, Vector3 d, float max, int mask, QueryTriggerInteraction q) => false;
        public static bool Raycast(Vector3 o, Vector3 d, out RaycastHit h) { h = default; return false; }
        public static bool Raycast(Vector3 o, Vector3 d, out RaycastHit h, float max) { h = default; return false; }
        public static bool Raycast(Vector3 o, Vector3 d, out RaycastHit h, float max, int mask) { h = default; return false; }
        public static bool Raycast(Vector3 o, Vector3 d, out RaycastHit h, float max, int mask, QueryTriggerInteraction q) { h = default; return false; }
        public static bool Raycast(Ray r, out RaycastHit h, float max) { h = default; return false; }
        public static bool Raycast(Ray r, out RaycastHit h, float max, int mask) { h = default; return false; }
        public static bool Raycast(Ray r, out RaycastHit h, float max, int mask, QueryTriggerInteraction q) { h = default; return false; }
        public static bool Linecast(Vector3 a, Vector3 b) => false;
        public static bool Linecast(Vector3 a, Vector3 b, int mask) => false;
        public static bool Linecast(Vector3 a, Vector3 b, int mask, QueryTriggerInteraction q) => false;
        public static bool Linecast(Vector3 a, Vector3 b, out RaycastHit h) { h = default; return false; }
        public static bool Linecast(Vector3 a, Vector3 b, out RaycastHit h, int mask) { h = default; return false; }
        public static bool Linecast(Vector3 a, Vector3 b, out RaycastHit h, int mask, QueryTriggerInteraction q) { h = default; return false; }
        public static bool SphereCast(Vector3 o, float r, Vector3 d, out RaycastHit h, float max) { h = default; return false; }
        public static bool SphereCast(Vector3 o, float r, Vector3 d, out RaycastHit h, float max, int mask) { h = default; return false; }
        public static bool SphereCast(Vector3 o, float r, Vector3 d, out RaycastHit h, float max, int mask, QueryTriggerInteraction q) { h = default; return false; }
        public static bool CapsuleCast(Vector3 a, Vector3 b, float r, Vector3 d, out RaycastHit h, float max, int mask) { h = default; return false; }
        public static bool CapsuleCast(Vector3 a, Vector3 b, float r, Vector3 d, out RaycastHit h, float max, int mask, QueryTriggerInteraction q) { h = default; return false; }
        public static bool CheckSphere(Vector3 p, float r) => false;
        public static bool CheckSphere(Vector3 p, float r, int mask) => false;
        public static bool CheckSphere(Vector3 p, float r, int mask, QueryTriggerInteraction q) => false;
        public static bool CheckCapsule(Vector3 a, Vector3 b, float r) => false;
        public static bool CheckCapsule(Vector3 a, Vector3 b, float r, int mask) => false;
        public static bool CheckCapsule(Vector3 a, Vector3 b, float r, int mask, QueryTriggerInteraction q) => false;
        public static bool CheckBox(Vector3 c, Vector3 he, Quaternion o, int mask, QueryTriggerInteraction q) => false;
        public static Collider[] OverlapSphere(Vector3 p, float r) => new Collider[0];
        public static Collider[] OverlapSphere(Vector3 p, float r, int mask) => new Collider[0];
        public static Collider[] OverlapSphere(Vector3 p, float r, int mask, QueryTriggerInteraction q) => new Collider[0];
        public static int OverlapSphereNonAlloc(Vector3 p, float r, Collider[] res) => 0;
        public static int OverlapSphereNonAlloc(Vector3 p, float r, Collider[] res, int mask) => 0;
        public static int OverlapSphereNonAlloc(Vector3 p, float r, Collider[] res, int mask, QueryTriggerInteraction q) => 0;
        public static int OverlapBoxNonAlloc(Vector3 c, Vector3 he, Collider[] res, Quaternion o, int mask, QueryTriggerInteraction q) => 0;
        public static int RaycastNonAlloc(Vector3 o, Vector3 d, RaycastHit[] res, float max, int mask, QueryTriggerInteraction q) => 0;
        public static int SphereCastNonAlloc(Vector3 o, float r, Vector3 d, RaycastHit[] res, float max, int mask, QueryTriggerInteraction q) => 0;
        public static RaycastHit[] RaycastAll(Vector3 o, Vector3 d, float max, int mask) => new RaycastHit[0];
        public static RaycastHit[] RaycastAll(Vector3 o, Vector3 d, float max, int mask, QueryTriggerInteraction q) => new RaycastHit[0];
        public static void IgnoreCollision(Collider a, Collider b) { }
        public static void IgnoreCollision(Collider a, Collider b, bool ignore) { }
        public static void IgnoreLayerCollision(int a, int b, bool ignore) { }
        public static bool GetIgnoreLayerCollision(int a, int b) => false;
        public static void SyncTransforms() { }
        public static bool ComputePenetration(Collider a, Vector3 pa, Quaternion ra, Collider b, Vector3 pb, Quaternion rb, out Vector3 dir, out float dist) { dir = default; dist = 0; return false; }
    }
}
