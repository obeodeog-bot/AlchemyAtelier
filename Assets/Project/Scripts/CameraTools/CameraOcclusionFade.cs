using System.Collections.Generic;
using UnityEngine;

/// 카메라와 플레이어 사이의 벽/천장을 반투명 처리. 직접 구현으로 스킬 21 증거. 
/// 대상 머티리얼은 URP Lit(Surface=Transparent 가능)이어야 함. 간단히 렌더러를 끄는 방식도 선택 가능.
public class CameraOcclusionFade : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] LayerMask occluderMask;
    [SerializeField] float radius = 0.3f;
    [SerializeField] bool hideRenderer = true;     // true: 렌더러 숨김 (가장 간단/안정)

    readonly HashSet<Renderer> hidden = new();
    readonly HashSet<Renderer> now = new();

    void LateUpdate()
    {
        now.Clear();
        Vector3 from = transform.position, to = target.position + Vector3.up;
        foreach (var h in Physics.SphereCastAll(from, radius, (to - from).normalized,
                     Vector3.Distance(from, to), occluderMask, QueryTriggerInteraction.Ignore))
            foreach (var r in h.collider.GetComponentsInChildren<Renderer>()) now.Add(r);

        foreach (var r in now) if (hidden.Add(r)) Apply(r, true);
        hidden.RemoveWhere(r => { if (now.Contains(r)) return false; if (r) Apply(r, false); return true; });
    }

    void Apply(Renderer r, bool hide)
    {
        if (hideRenderer) r.shadowCastingMode = hide
            ? UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly
            : UnityEngine.Rendering.ShadowCastingMode.On;   // 그림자는 유지한 채 보이지 않게
    }
}
