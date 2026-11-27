using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public sealed class SwimMotion : MonoBehaviour {
    private static readonly int BoundsId = Shader.PropertyToID("_SwimBounds");
    private static readonly int MotionId = Shader.PropertyToID("_SwimMotion");

    [SerializeField] private bool kick;
    [SerializeField] private float cyclesPerSecond = 1.15f;
    [SerializeField] private float amplitude = 0.055f;

    private Sprite meshSprite;

    private void Awake() {
        var spriteRenderer = GetComponent<SpriteRenderer>();
        Sprite source = spriteRenderer.sprite;
        Vector2 size = source.rect.size;
        Vector2 pivot = source.pivot;
        float pixelsPerUnit = source.pixelsPerUnit;
        meshSprite = Sprite.Create(source.texture, source.rect, pivot / size, pixelsPerUnit, 0, SpriteMeshType.FullRect);
        meshSprite.name = source.name;

        int columns = kick ? 20 : 14;
        int rows = kick ? 16 : 4;
        int stride = columns + 1;
        var vertices = new Vector2[stride * (rows + 1)];
        var triangles = new ushort[columns * rows * 6];
        int triangle = 0;

        for (int y = 0; y <= rows; y++) {
            for (int x = 0; x <= columns; x++) {
                int index = y * stride + x;
                vertices[index] = new Vector2(size.x * x / columns, size.y * y / rows);
                if (x == columns || y == rows) continue;

                triangles[triangle++] = (ushort)index;
                triangles[triangle++] = (ushort)(index + stride);
                triangles[triangle++] = (ushort)(index + 1);
                triangles[triangle++] = (ushort)(index + 1);
                triangles[triangle++] = (ushort)(index + stride);
                triangles[triangle++] = (ushort)(index + stride + 1);
            }
        }

        meshSprite.OverrideGeometry(vertices, triangles);
        spriteRenderer.sprite = meshSprite;

        // Offset pooled fish independently without using the gameplay random sequence.
        float phase = Mathf.Repeat((GetInstanceID() & 1023) * 0.618034f, 1f) * 2f * Mathf.PI;
        var properties = new MaterialPropertyBlock();
        spriteRenderer.GetPropertyBlock(properties);
        properties.SetVector(BoundsId, new Vector4(-pivot.x, -pivot.y, size.x, size.y) / pixelsPerUnit);
        properties.SetVector(MotionId, new Vector4(cyclesPerSecond, phase, amplitude, kick ? 1f : 0f));
        spriteRenderer.SetPropertyBlock(properties);
    }

    private void OnDestroy() => Destroy(meshSprite);
}