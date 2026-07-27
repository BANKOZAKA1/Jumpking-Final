using UnityEngine;

[ExecuteAlways]
[DisallowMultipleComponent]
[RequireComponent(typeof(SpriteRenderer))]
public sealed class PlatformTextureFit : MonoBehaviour
{
    private static readonly int PlatformWorldSizeId =
        Shader.PropertyToID("_PlatformWorldSize");
    private static readonly int PlatformWorldUId =
        Shader.PropertyToID("_PlatformWorldU");
    private static readonly int PlatformWorldVId =
        Shader.PropertyToID("_PlatformWorldV");

    private SpriteRenderer platformRenderer;
    private MaterialPropertyBlock propertyBlock;
    private Vector2 lastWorldSize = new Vector2(-1f, -1f);
    private Vector3 lastXAxis;
    private Vector3 lastYAxis;
    private bool lastFlipX;
    private bool lastFlipY;

    private void OnEnable()
    {
        ApplyTextureFit(true);
    }

    private void OnValidate()
    {
        ApplyTextureFit(true);
    }

    private void LateUpdate()
    {
        ApplyTextureFit(false);
    }

    private void ApplyTextureFit(bool force)
    {
        if (!platformRenderer)
            platformRenderer = GetComponent<SpriteRenderer>();

        if (!platformRenderer)
            return;

        Vector2 worldSize = platformRenderer.bounds.size;
        Vector3 xAxis = transform.TransformVector(Vector3.right);
        Vector3 yAxis = transform.TransformVector(Vector3.up);

        if (!force
            && Approximately(worldSize, lastWorldSize)
            && Approximately(xAxis, lastXAxis)
            && Approximately(yAxis, lastYAxis)
            && platformRenderer.flipX == lastFlipX
            && platformRenderer.flipY == lastFlipY)
        {
            return;
        }

        bool localXIsHorizontal =
            Mathf.Abs(xAxis.x) >= Mathf.Abs(xAxis.y);

        Vector4 worldU;
        Vector4 worldV;

        if (localXIsHorizontal)
        {
            worldU = AxisTransform(
                useU: true,
                positive: xAxis.x >= 0f,
                sourceFlipped: platformRenderer.flipX);
            worldV = AxisTransform(
                useU: false,
                positive: yAxis.y >= 0f,
                sourceFlipped: platformRenderer.flipY);
        }
        else
        {
            worldU = AxisTransform(
                useU: false,
                positive: yAxis.x >= 0f,
                sourceFlipped: platformRenderer.flipY);
            worldV = AxisTransform(
                useU: true,
                positive: xAxis.y >= 0f,
                sourceFlipped: platformRenderer.flipX);
        }

        if (propertyBlock == null)
            propertyBlock = new MaterialPropertyBlock();

        platformRenderer.GetPropertyBlock(propertyBlock);
        propertyBlock.SetVector(
            PlatformWorldSizeId,
            new Vector4(
                Mathf.Max(worldSize.x, 0.0001f),
                Mathf.Max(worldSize.y, 0.0001f),
                0f,
                0f));
        propertyBlock.SetVector(PlatformWorldUId, worldU);
        propertyBlock.SetVector(PlatformWorldVId, worldV);
        platformRenderer.SetPropertyBlock(propertyBlock);

        lastWorldSize = worldSize;
        lastXAxis = xAxis;
        lastYAxis = yAxis;
        lastFlipX = platformRenderer.flipX;
        lastFlipY = platformRenderer.flipY;
    }

    private static Vector4 AxisTransform(
        bool useU,
        bool positive,
        bool sourceFlipped)
    {
        bool forward = positive != sourceFlipped;
        float coefficient = forward ? 1f : -1f;
        float offset = forward ? 0f : 1f;
        return useU
            ? new Vector4(coefficient, 0f, offset, 0f)
            : new Vector4(0f, coefficient, offset, 0f);
    }

    private static bool Approximately(Vector2 a, Vector2 b)
    {
        return (a - b).sqrMagnitude < 0.000001f;
    }

    private static bool Approximately(Vector3 a, Vector3 b)
    {
        return (a - b).sqrMagnitude < 0.000001f;
    }
}
