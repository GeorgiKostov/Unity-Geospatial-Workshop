using System.Collections;
using GeoMonsters.UI;
using Google.XR.ARCoreExtensions;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;

namespace GeoMonsters.Showcase
{
    /// <summary>
    /// Cloud Anchors: share one anchor between phones, or come back to it later, indoors too.
    /// Unlike Geospatial anchors they do not need Street View: ARCore uploads a visual feature map
    /// of the spot (HostCloudAnchorAsync) and others find it again by its id (ResolveCloudAnchorAsync).
    /// With an API key the id lives 1 day; up to 365 days needs keyless (OAuth) authentication.
    /// </summary>
    public class CloudAnchorsMode : DemoMode
    {
        private const string PrefsKey = "GeoMonsters.CloudAnchorId";

        private readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
        private ARAnchor localAnchor;
        private GameObject resolvedObject;
        private string status = "Tap a detected surface (the white grid) to place a cube.";
        private bool busy;

        public override string TabName => "CLOUD";
        public override bool ShowPlanes => true;

        public override string Description =>
            "Cloud Anchors: place a cube, walk around it so ARCore learns the spot, then HOST it. Another phone (or you, tomorrow) " +
            "can RESOLVE the id and the cube appears in the same place. Works indoors, no Street View needed. API key = 1 day lifetime.";

        public override void Enter()
        {
            UI.SetActions(
                new ActionSpec("HOST", () => { if (!busy) StartCoroutine(Host()); }, ShowcaseUI.Green),
                new ActionSpec("RESOLVE", () => { if (!busy) StartCoroutine(Resolve()); }),
                new ActionSpec("COPY ID", CopyId, ShowcaseUI.Gray),
                new ActionSpec("PASTE ID", PasteId, ShowcaseUI.Gray));
            SetVisible(true);
        }

        public override void Exit()
        {
            SetVisible(false);
        }

        public override void Tick()
        {
            string quality = "";
            if (localAnchor != null && ARSession.state == ARSessionState.SessionTracking)
            {
                Transform cam = Ctx.ArCamera.transform;
                FeatureMapQuality q = Ctx.AnchorManager.EstimateFeatureMapQualityForHosting(new Pose(cam.position, cam.rotation));
                string color = q == FeatureMapQuality.Good ? "#5fe35f" : q == FeatureMapQuality.Sufficient ? "#c8e35f" : "#ff6b6b";
                quality = $"\nMap quality from here: <color={color}><b>{q}</b></color>  (walk slowly around the cube)";
            }
            string id = PlayerPrefs.GetString(PrefsKey, "");
            string saved = string.IsNullOrEmpty(id) ? "none" : id.Substring(0, Mathf.Min(14, id.Length)) + "...";
            UI.SetCard($"{status}{quality}\nSaved id: <b>{saved}</b>   Planes: {Ctx.PlaneManager.trackables.count}");
        }

        public override void OnTap(Vector2 screenPosition)
        {
            if (busy) return;
            if (!Ctx.RaycastManager.Raycast(screenPosition, hits, TrackableType.PlaneWithinPolygon)) return;
            if (localAnchor != null) Destroy(localAnchor.gameObject);

            var plane = hits[0].trackable as ARPlane;
            localAnchor = plane != null
                ? Ctx.AnchorManager.AttachAnchor(plane, hits[0].pose)
                : new GameObject("Anchor").AddComponent<ARAnchor>();
            if (plane == null) localAnchor.transform.SetPositionAndRotation(hits[0].pose.position, hits[0].pose.rotation);

            AddCube(localAnchor.transform, new Color(1f, 0.85f, 0.2f), "local");
            status = "Cube placed. Walk around it for a few seconds, then HOST.";
        }

        private IEnumerator Host()
        {
            if (localAnchor == null)
            {
                UI.ShowMessage("Place a cube first.");
                yield break;
            }
            busy = true;
            status = "Hosting... (uploading the visual map of this spot)";
            HostCloudAnchorPromise promise = Ctx.AnchorManager.HostCloudAnchorAsync(localAnchor, 1);
            yield return promise;
            HostCloudAnchorResult result = promise.Result;
            busy = false;
            if (result.CloudAnchorState != CloudAnchorState.Success)
            {
                status = $"<color=#ff6b6b>Host failed: {result.CloudAnchorState}</color>";
                yield break;
            }
            PlayerPrefs.SetString(PrefsKey, result.CloudAnchorId);
            PlayerPrefs.Save();
            status = "<color=#5fe35f>Hosted!</color> COPY ID and send it to another phone, or RESOLVE later.";
        }

        private IEnumerator Resolve()
        {
            string id = PlayerPrefs.GetString(PrefsKey, "");
            if (string.IsNullOrEmpty(id))
            {
                UI.ShowMessage("No saved id. HOST one or PASTE an id.");
                yield break;
            }
            busy = true;
            status = "Resolving... look around the place where it was hosted.";
            ResolveCloudAnchorPromise promise = Ctx.AnchorManager.ResolveCloudAnchorAsync(id);
            yield return promise;
            ResolveCloudAnchorResult result = promise.Result;
            busy = false;
            if (result.CloudAnchorState != CloudAnchorState.Success || result.Anchor == null)
            {
                status = $"<color=#ff6b6b>Resolve failed: {result.CloudAnchorState}</color>";
                yield break;
            }
            if (resolvedObject != null) Destroy(resolvedObject);
            resolvedObject = result.Anchor.gameObject;
            AddCube(result.Anchor.transform, new Color(0.3f, 0.9f, 1f), "resolved");
            status = "<color=#5fe35f>Resolved!</color> The blue cube is the hosted anchor.";
        }

        private void AddCube(Transform parent, Color color, string label)
        {
            GameObject cube = CreatePrimitive(PrimitiveType.Cube, color, Vector3.one * 0.2f);
            cube.transform.SetParent(parent, false);
            cube.transform.localPosition = new Vector3(0, 0.1f, 0);
            CreateLabel(parent, label, 0.3f, color);
        }

        private void SetVisible(bool visible)
        {
            if (localAnchor != null) localAnchor.gameObject.SetActive(visible);
            if (resolvedObject != null) resolvedObject.SetActive(visible);
        }

        private void CopyId()
        {
            string id = PlayerPrefs.GetString(PrefsKey, "");
            if (string.IsNullOrEmpty(id)) return;
            GUIUtility.systemCopyBuffer = id;
            UI.ShowMessage("Cloud anchor id copied.\nSend it to another phone.");
        }

        private void PasteId()
        {
            string id = GUIUtility.systemCopyBuffer?.Trim();
            if (string.IsNullOrEmpty(id) || id.Contains(" ") || id.Length < 10)
            {
                UI.ShowMessage("Clipboard holds no anchor id.");
                return;
            }
            PlayerPrefs.SetString(PrefsKey, id);
            PlayerPrefs.Save();
            status = "Id pasted. Press RESOLVE at the hosting spot.";
        }

        public override string DebugInfo => $"Cloud: local anchor {(localAnchor != null ? localAnchor.trackingState.ToString() : "none")}";
    }
}
