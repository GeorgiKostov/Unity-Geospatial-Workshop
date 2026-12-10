using System;
using System.Collections;
using System.IO;
using GeoMonsters.UI;
using Google.XR.ARCoreExtensions;
using UnityEngine;
using UnityEngine.UI;

namespace GeoMonsters.Showcase
{
    /// <summary>
    /// Recording &amp; Playback (ARRecordingManager / ARPlaybackManager): ARCore saves camera + motion sensors
    /// to an MP4 and can later replay it as if it were live. Great for class: record a walk outside once,
    /// then debug at your desk without going out again.
    /// </summary>
    public class RecordMode : DemoMode
    {
        private const string PrefsKey = "GeoMonsters.LastRecording";

        private Text recordButton;
        private string status = "Press RECORD, walk around, press STOP.";
        private bool busy;

        private bool IsRecording => Ctx.RecordingManager.RecordingStatus == RecordingStatus.OK;
        private string LastFile => PlayerPrefs.GetString(PrefsKey, "");

        public override string TabName => "RECORD";

        public override string Description =>
            "Recording & Playback: save the camera and motion sensors of a session to an MP4, then replay it later instead of the live camera. " +
            "Record a walk outside once, debug indoors. The other tabs work on the replay too.";

        public override void Enter()
        {
            Text[] labels = UI.SetActions(
                new ActionSpec(IsRecording ? "STOP" : "RECORD", ToggleRecording, ShowcaseUI.Red),
                new ActionSpec("REPLAY LAST", () => { if (!busy) StartCoroutine(SwitchSource(LastFile)); }, ShowcaseUI.Green),
                new ActionSpec("LIVE CAMERA", () => { if (!busy) StartCoroutine(SwitchSource(null)); }, ShowcaseUI.Gray));
            recordButton = labels[0];
        }

        public override void Tick()
        {
            string file = string.IsNullOrEmpty(LastFile) ? "none" : Path.GetFileName(LastFile);
            UI.SetCard($"{status}\nRecording: <b>{Ctx.RecordingManager.RecordingStatus}</b>   " +
                       $"Playback: <b>{Ctx.PlaybackManager.PlaybackStatus}</b>\nLast file: {file}");
        }

        private void ToggleRecording()
        {
            if (IsRecording)
            {
                RecordingResult stop = Ctx.RecordingManager.StopRecording();
                status = stop == RecordingResult.OK ? "<color=#5fe35f>Saved.</color> REPLAY LAST plays it back." : $"Stop: {stop}";
                recordButton.text = "RECORD";
                return;
            }

            string path = Path.Combine(Application.persistentDataPath, $"session-{DateTime.Now:yyyyMMdd-HHmmss}.mp4");
            var config = ScriptableObject.CreateInstance<ARCoreRecordingConfig>();
            config.Mp4DatasetUri = new Uri(path);
            config.AutoStopOnPause = true;
            RecordingResult start = Ctx.RecordingManager.StartRecording(config);
            if (start == RecordingResult.OK)
            {
                PlayerPrefs.SetString(PrefsKey, path);
                PlayerPrefs.Save();
                status = "<color=#ff6b6b>● Recording...</color> walk around, then STOP.";
                recordButton.text = "STOP";
            }
            else
            {
                status = $"<color=#ff6b6b>Could not record: {start}</color>";
            }
        }

        /// <summary>The session must be paused to swap the camera source, then resumed.</summary>
        private IEnumerator SwitchSource(string file)
        {
            if (file != null && (string.IsNullOrEmpty(file) || !File.Exists(file)))
            {
                UI.ShowMessage("No recording yet.");
                yield break;
            }
            if (IsRecording) ToggleRecording();
            busy = true;
            Ctx.Session.enabled = false;
            yield return null;
            PlaybackResult result = Ctx.PlaybackManager.SetPlaybackDatasetUri(file == null ? null : new Uri(file));
            yield return null;
            Ctx.Session.enabled = true;
            busy = false;
            status = result == PlaybackResult.OK
                ? (file == null ? "Back to the live camera." : "<color=#5fe35f>Replaying.</color> Switch tabs: everything runs on the recording.")
                : $"<color=#ff6b6b>Playback: {result}</color>";
        }

        public override string DebugInfo => $"Recordings folder: {Application.persistentDataPath}";
    }
}
