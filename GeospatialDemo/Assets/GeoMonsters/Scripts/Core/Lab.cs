using GeoMonsters.Geo;
using GeoMonsters.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GeoMonsters.Core
{
    /// <summary>
    /// Base class for every lab. A lab is one scene with one script that inherits from this.
    ///
    /// What you get for free:
    /// - Core: the AR session, ARCore managers and the location service (see GeoCore.cs)
    /// - Hud:  title bar, status chip, step checklist, info card, buttons, messages (see LabHud.cs)
    /// - Geo:  where the phone is (GPS, ARCore Geospatial or the fake editor location)
    ///
    /// What you write: Title, Goal, and any of OnLabStart / OnLabUpdate / OnTap / OnLabEnd.
    /// </summary>
    public abstract class Lab : MonoBehaviour
    {
        protected GeoCore Core { get; private set; }
        protected LabHud Hud => Core.Hud;
        protected GeoLocationService Geo => Core.Geo;

        /// <summary>Shown in the title bar.</summary>
        public abstract string Title { get; }

        /// <summary>One line under the title: what this lab teaches.</summary>
        public abstract string Goal { get; }

        /// <summary>Show the detected AR planes (white grids) in this lab.</summary>
        protected virtual bool ShowPlanes => false;

        /// <summary>Called once when the lab opens. Set up buttons and steps here.</summary>
        protected virtual void OnLabStart() { }

        /// <summary>Called every frame.</summary>
        protected virtual void OnLabUpdate() { }

        /// <summary>Called when the screen is tapped somewhere that is not a button.</summary>
        protected virtual void OnTap(Vector2 screenPosition) { }

        /// <summary>Called when the lab closes. Undo anything you switched on (depth, semantics...).</summary>
        protected virtual void OnLabEnd() { }

        // ---------------- plumbing (you don't need to change this) ----------------

        private void Awake()
        {
            Core = GeoCore.Ensure(); // creates the shared AR + location setup the first time
        }

        private void Start()
        {
            if (Core == null) { enabled = false; return; }
            Core.OnLabStarted();
            Hud.ResetForNextLab(); // a clean screen, whatever the previous lab left behind
            Hud.ShowLab(Title, Goal, showBack: gameObject.scene.name != GeoCore.MenuScene);
            Core.SetPlanesVisible(ShowPlanes);
            OnLabStart();
        }

        private void Update()
        {
            if (Core.IsLeaving) return; // we are switching to another lab
            OnLabUpdate();
            if (Input.GetMouseButtonDown(0) && !IsPointerOverUi()) OnTap(Input.mousePosition);
        }

        private void OnDestroy()
        {
            if (Core != null) OnLabEnd();
        }

        private static bool IsPointerOverUi()
        {
            if (EventSystem.current == null) return false;
            if (Input.touchCount > 0) return EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId);
            return EventSystem.current.IsPointerOverGameObject();
        }

        // ---------------- helpers for labs ----------------

        /// <summary>A small coloured primitive (cube, sphere...). Handy for markers.</summary>
        protected GameObject CreatePrimitive(PrimitiveType type, Color color, Vector3 scale, bool keepCollider = false)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            if (!keepCollider) Destroy(go.GetComponent<Collider>());
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = new Material(Core.BaseMaterial) { color = color };
            return go;
        }

        /// <summary>A text label in the 3D world that always faces the camera.</summary>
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
            mesh.richText = true;
            mesh.anchor = TextAnchor.LowerCenter;
            mesh.alignment = TextAlignment.Center;
            mesh.color = color;
            go.AddComponent<FaceCamera>();
            return mesh;
        }
    }

    /// <summary>Turns a label towards the camera every frame and keeps it readable from far away.</summary>
    public class FaceCamera : MonoBehaviour
    {
        private void LateUpdate()
        {
            Camera cam = Camera.main;
            if (cam == null) return;
            Vector3 away = transform.position - cam.transform.position;
            if (away.sqrMagnitude < 0.0001f) return;
            transform.rotation = Quaternion.LookRotation(away, Vector3.up);
            transform.localScale = Vector3.one * Mathf.Clamp(away.magnitude / 10f, 1f, 6f);
        }
    }
}
