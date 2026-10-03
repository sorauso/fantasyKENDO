using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class DebugColliderGizmo : MonoBehaviour
{
    [SerializeField] private Color gizmoColor = new Color(0, 1, 0, 0.4f); // 緑（透過）

    // Sceneビュー上で常に色付きの箱を描画する
    private void OnDrawGizmos()
    {
        BoxCollider2D box = GetComponent<BoxCollider2D>();
        if (box == null || !box.enabled) return;

        Gizmos.color = gizmoColor;

        // オブジェクトのスケールやOffsetを考慮して位置・サイズを計算
        Vector3 center = transform.TransformPoint(box.offset);
        Vector3 size = new Vector3(box.size.x * transform.lossyScale.x, box.size.y * transform.lossyScale.y, 0.1f);

        // 塗りつぶし箱を描画
        Gizmos.DrawCube(center, size);
        // 枠線を描画
        Gizmos.color = new Color(gizmoColor.r, gizmoColor.g, gizmoColor.b, 1.0f);
        Gizmos.DrawWireCube(center, size);
    }
}