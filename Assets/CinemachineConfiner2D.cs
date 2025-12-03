using UnityEngine;
using Cinemachine;

/// <summary>
/// Custom Cinemachine Confiner 2D (for Unity 2022.3 + Cinemachine 2.x)
/// Restricts camera movement inside a BoxCollider2D area.
/// </summary>
[RequireComponent(typeof(CinemachineVirtualCamera))]
[SaveDuringPlay]
[AddComponentMenu("Cinemachine/Extensions/Confiner2D (Custom)")]
public class CinemachineConfiner2D : CinemachineExtension
{
    public Collider2D confinerCollider; // Collider vùng camera được phép di chuyển
    public float damping = 0.1f;

    private Vector3 velocity = Vector3.zero;

    protected override void PostPipelineStageCallback(
        CinemachineVirtualCameraBase vcam,
        CinemachineCore.Stage stage,
        ref CameraState state,
        float deltaTime)
    {
        if (confinerCollider == null || stage != CinemachineCore.Stage.Body)
            return;

        Vector3 desiredPosition = state.CorrectedPosition;
        Vector3 confinedPos = confinerCollider.ClosestPoint(desiredPosition);

        // Di chuyển mượt khi chạm rìa
        Vector3 smoothedPos = Vector3.SmoothDamp(desiredPosition, confinedPos, ref velocity, damping);
        state.PositionCorrection += smoothedPos - desiredPosition;
    }
}
