using GeoMonsters.UI;
using UnityEngine;

namespace GeoMonsters.Showcase
{
    /// <summary>
    /// One tab of the showcase. Each mode demonstrates one ARCore feature.
    /// ShowcaseApp calls Enter when the tab opens, Tick every frame while it is open,
    /// OnTap for taps that did not hit the UI, and Exit when another tab opens.
    /// </summary>
    public abstract class DemoMode : MonoBehaviour
    {
        protected ShowcaseContext Ctx { get; private set; }
        protected ShowcaseUI UI => Ctx.UI;

        /// <summary>Short name on the tab button.</summary>
        public abstract string TabName { get; }

        /// <summary>What the tab shows and which API it uses (shown under the tabs).</summary>
        public abstract string Description { get; }

        public virtual void Init(ShowcaseContext context) => Ctx = context;
        public virtual void Enter() { }
        public virtual void Exit() { }
        public virtual void Tick() { }
        public virtual void OnTap(Vector2 screenPosition) { }

        /// <summary>Show detected AR planes (the white grids) while this tab is open.</summary>
        public virtual bool ShowPlanes => false;

        /// <summary>Extra lines for the debug panel.</summary>
        public virtual string DebugInfo => "";

        /// <summary>A small coloured primitive, handy for markers.</summary>
        protected GameObject CreatePrimitive(PrimitiveType type, Color color, Vector3 scale, bool keepCollider = false)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            if (!keepCollider) Destroy(go.GetComponent<Collider>());
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = new Material(Ctx.BaseMaterial) { color = color };
            return go;
        }

        /// <summary>A world-space text label that always faces the camera.</summary>
        protected static TextMesh CreateLabel(Transform parent, string text, float height, Color color)
        {
            var go = new GameObject("Label");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(0, height, 0);
            var mesh = go.AddComponent<TextMesh>();
            mesh.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            go.GetComponent<MeshRenderer>().sharedMaterial = mesh.font.material;
            mesh.text = text;
            mesh.characterSize = 0.05f;
            mesh.fontSize = 48;
            mesh.anchor = TextAnchor.LowerCenter;
            mesh.alignment = TextAlignment.Center;
            mesh.color = color;
            go.AddComponent<FaceCamera>();
            return mesh;
        }
    }

    /// <summary>Turns a label towards the camera every frame and keeps it readable at a distance.</summary>
    public class FaceCamera : MonoBehaviour
    {
        private void LateUpdate()
        {
            Camera cam = Camera.main;
            if (cam == null) return;
            Vector3 away = transform.position - cam.transform.position;
            if (away.sqrMagnitude < 0.0001f) return;
            transform.rotation = Quaternion.LookRotation(away, Vector3.up);
            float distance = away.magnitude;
            transform.localScale = Vector3.one * Mathf.Clamp(distance / 4f, 1f, 15f);
        }
    }
}
