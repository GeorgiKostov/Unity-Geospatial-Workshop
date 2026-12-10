using GeoMonsters.Geo;
using UnityEngine;

namespace GeoMonsters.Game
{
    /// <summary>One monster in the world: where it lives and what represents it on the map and in AR.</summary>
    public class Monster
    {
        public int Id;
        public MonsterSpecies Species;
        public GeoCoordinate Position;
        public bool Caught;

        // AR state
        public GameObject ArObject;
        public Component Anchor;        // ARGeospatialAnchor, or null in fallback mode
        public bool Resolving;
        public string AnchorInfo = "not placed";

        // Map state
        public RectTransform MapMarker;
    }

    /// <summary>The look of a monster. Built from primitives so the demo needs no art assets.</summary>
    [System.Serializable]
    public class MonsterSpecies
    {
        public string Name;
        public Color Color;
        public float Size;
        public bool HasHorns;

        public MonsterSpecies(string name, Color color, float size, bool hasHorns)
        {
            Name = name;
            Color = color;
            Size = size;
            HasHorns = hasHorns;
        }

        public static readonly MonsterSpecies[] All =
        {
            new MonsterSpecies("Blobbit", new Color(0.35f, 0.8f, 0.4f), 0.6f, false),
            new MonsterSpecies("Fluffon", new Color(0.95f, 0.55f, 0.2f), 0.7f, true),
            new MonsterSpecies("Glimmet", new Color(0.4f, 0.55f, 1f), 0.5f, false),
            new MonsterSpecies("Rumbler", new Color(0.75f, 0.3f, 0.85f), 0.9f, true),
            new MonsterSpecies("Pebblo", new Color(0.6f, 0.6f, 0.6f), 0.55f, true),
        };
    }

    /// <summary>Builds and animates a cute primitive monster that always turns to face the camera.</summary>
    public class MonsterVisual : MonoBehaviour
    {
        private Transform body;
        private float phase;

        /// <summary>Creates the monster mesh hierarchy under a new GameObject.</summary>
        public static MonsterVisual Create(MonsterSpecies species, Material baseMaterial, string label)
        {
            var root = new GameObject($"Monster {label}");
            var visual = root.AddComponent<MonsterVisual>();
            var collider = root.AddComponent<SphereCollider>();
            collider.radius = species.Size * 0.75f;
            collider.center = new Vector3(0, species.Size * 0.6f, 0);

            var bodyMaterial = new Material(baseMaterial) { color = species.Color };
            var white = new Material(baseMaterial) { color = Color.white };
            var black = new Material(baseMaterial) { color = new Color(0.1f, 0.1f, 0.1f) };

            visual.body = new GameObject("Body").transform;
            visual.body.SetParent(root.transform, false);
            float s = species.Size;
            AddPart(PrimitiveType.Sphere, visual.body, new Vector3(0, s * 0.55f, 0), new Vector3(s, s * 1.1f, s), bodyMaterial);
            // eyes look along +Z (forward)
            for (int side = -1; side <= 1; side += 2)
            {
                AddPart(PrimitiveType.Sphere, visual.body, new Vector3(side * s * 0.2f, s * 0.75f, s * 0.4f), Vector3.one * s * 0.25f, white);
                AddPart(PrimitiveType.Sphere, visual.body, new Vector3(side * s * 0.2f, s * 0.75f, s * 0.5f), Vector3.one * s * 0.12f, black);
                AddPart(PrimitiveType.Sphere, visual.body, new Vector3(side * s * 0.25f, s * 0.08f, s * 0.1f), new Vector3(s * 0.3f, s * 0.15f, s * 0.4f), bodyMaterial);
                if (species.HasHorns)
                {
                    var horn = AddPart(PrimitiveType.Cylinder, visual.body, new Vector3(side * s * 0.25f, s * 1.1f, 0), new Vector3(s * 0.08f, s * 0.18f, s * 0.08f), white);
                    horn.localRotation = Quaternion.Euler(0, 0, -side * 20f);
                }
            }
            visual.phase = Random.value * 10f;
            return visual;
        }

        private static Transform AddPart(PrimitiveType type, Transform parent, Vector3 position, Vector3 scale, Material material)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            Destroy(part.GetComponent<Collider>()); // one sphere collider on the root is enough
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            part.GetComponent<Renderer>().sharedMaterial = material;
            return part.transform;
        }

        private void Update()
        {
            AnimateBob();
            FaceCamera();
        }

        /// <summary>Idle hop so the monster feels alive.</summary>
        private void AnimateBob()
        {
            phase += Time.deltaTime * 3f;
            float hop = Mathf.Abs(Mathf.Sin(phase)) * 0.08f;
            float squash = 1f + Mathf.Sin(phase * 2f) * 0.04f;
            body.localPosition = new Vector3(0, hop, 0);
            body.localScale = new Vector3(squash, 2f - squash, squash);
        }

        /// <summary>Turns around the vertical axis only, so it stays upright on the ground.</summary>
        private void FaceCamera()
        {
            Camera cam = Camera.main;
            if (cam == null) return;
            Vector3 toCamera = cam.transform.position - transform.position;
            toCamera.y = 0;
            if (toCamera.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.LookRotation(toCamera.normalized, Vector3.up);
            }
        }
    }
}
