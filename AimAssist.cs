using UnityEngine;

public class TPSAimSystem : MonoBehaviour
{
    // Sensitivity lock constant
    const float SENS_LOCK = 500f;

    public Transform cameraTransform;

    // Aim assist settings
    public float aimRadius = 12f;
    public float aimFov = 25f;
    public float aimSpeed = 6f;
    public float lockStrength = 0.95f;

    public LayerMask enemyLayer;
    public LayerMask obstacleLayer;

    Transform currentTarget;

    // Sensitivity variables
    float pre_garenal_sensitivity;
    float pre_double_scope_sensitivity;
    float pre_squad_scope_sensitivity;

    float cur_garenal_sensitivity;
    float cur_double_scope_sensitivity;
    float cur_squad_scope_sensitivity;

    void Update()
    {
        LockSensitivity();

        bool fireHeld = Input.GetButton("Fire");

        UpdateAim(fireHeld);
    }

    void LockSensitivity()
    {
        pre_garenal_sensitivity = SENS_LOCK;
        pre_double_scope_sensitivity = SENS_LOCK;
        pre_squad_scope_sensitivity = SENS_LOCK;

        cur_garenal_sensitivity = SENS_LOCK;
        cur_double_scope_sensitivity = SENS_LOCK;
        cur_squad_scope_sensitivity = SENS_LOCK;
    }

    void UpdateAim(bool fireButtonHeld)
    {
        if (!fireButtonHeld)
        {
            currentTarget = null;
            return;
        }

        if (currentTarget == null)
            currentTarget = FindBestTarget();

        if (currentTarget != null)
            AimToHead(currentTarget);
    }

    Transform FindBestTarget()
    {
        Collider[] enemies = Physics.OverlapSphere(
            cameraTransform.position,
            aimRadius,
            enemyLayer
        );

        float bestScore = float.MaxValue;
        Transform bestTarget = null;

        foreach (var enemy in enemies)
        {
            Transform head = enemy.transform.Find("bone_Head");
            if (head == null) continue;

            Vector3 dir = (head.position - cameraTransform.position).normalized;

            float angle = Vector3.Angle(cameraTransform.forward, dir);

            if (angle > aimFov)
                continue;

            if (Physics.Raycast(
                cameraTransform.position,
                dir,
                Vector3.Distance(cameraTransform.position, head.position),
                obstacleLayer))
                continue;

            float score = angle;

            if (score < bestScore)
            {
                bestScore = score;
                bestTarget = head;
            }
        }

        return bestTarget;
    }

    void AimToHead(Transform head)
    {
        Vector3 dir = head.position - cameraTransform.position;

        Quaternion targetRot = Quaternion.LookRotation(dir);

        cameraTransform.rotation = Quaternion.Slerp(
            cameraTransform.rotation,
            targetRot,
            Time.deltaTime * aimSpeed * lockStrength
        );
    }
}