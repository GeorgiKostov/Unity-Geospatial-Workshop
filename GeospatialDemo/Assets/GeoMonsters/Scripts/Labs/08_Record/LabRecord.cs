using System;
using System.Collections;
using System.IO;
using GeoMonsters.Core;
using GeoMonsters.UI;
using Google.XR.ARCoreExtensions;
using UnityEngine;
using UnityEngine.UI;

namespace GeoMonsters.Labs
{
    /// <summary>
    /// LAB 8: RECORD &amp; REPLAY
    /// ARCore can save the camera image and motion sensors of a session to an MP4,
    /// and later play that file back instead of the live camera, as if you were standing there again.
    /// Record a walk outside once, then test at your desk.
    ///
    /// Key APIs:
    /// - ARRecordingManager.StartRecording / StopRecording, with an ARCoreRecordingConfig (where to save the MP4)
    /// - ARPlaybackManager.SetPlaybackDatasetUri: replay a file (null = live camera). Only allowed while the session is paused.
    /// - RecordingStatus / PlaybackStatus: what is happening right now
    ///
    /// Try this:
    /// 1) Put the place in the file name, e.g. with Geo.Current.Position, so you can tell your recordings apart.
    /// 2) Add a button that lists every session-*.mp4 in the folder (Directory.GetFiles) and replays the one you pick.
    /// 3) Set AutoStopOnPause to false and see what happens when you switch apps while recording.
    ///
    /// Get the files onto your laptop: adb pull the folder shown on the card.
    /// Docs: https://developers.google.com/ar/develop/unity-arf/recording-and-playback/developer-guide
    /// </summary>
    public class LabRecord : Lab
    {
        private const string PrefsKey = "GeoMonsters.LastRecording"; // remembers the last file between app starts

        private Text recordButton;
        private string status = "Press RECORD, walk around, press STOP.";
        private bool switching;

        private bool IsRecording => Core.RecordingManager.RecordingStatus == RecordingStatus.OK;
        private bool IsReplaying => Core.PlaybackManager.PlaybackStatus != PlaybackStatus.None;
        private static string LastFile => PlayerPrefs.GetString(PrefsKey, "");

        public override string Title => "Record & Replay";
        public override string Goal => "Record a walk outside once, then replay it at your desk";

        protected override void OnLabStart()
        {
            Hud.SetSteps("Press RECORD and walk around", "Press STOP to save the video",
                "Press REPLAY LAST to play it back", "Press LIVE CAMERA to go back");
            recordButton = Hud.SetActions(
                new ActionSpec("RECORD", ToggleRecording, Theme.Red),
                new ActionSpec("REPLAY LAST", () => SwitchTo(LastFile), Theme.Green),
                new ActionSpec("LIVE CAMERA", () => SwitchTo(null), Theme.Gray))[0];
        }

        protected override void OnLabEnd()
        {
            // The AR session outlives this lab. Stop a recording, but keep a replay running on purpose:
            // that is the point of this lab. Record outside, replay inside, then open the other labs.
            // LIVE CAMERA (back in this lab) switches to the real camera again.
            if (IsRecording) Core.RecordingManager.StopRecording();
        }

        protected override void OnLabUpdate()
        {
            string file = LastFile == "" ? "none" : Path.GetFileName(LastFile);
            string ended = Core.PlaybackManager.PlaybackStatus == PlaybackStatus.FinishedSuccess
                ? "\nThe recording has ended. Press REPLAY LAST or LIVE CAMERA." : "";
            Hud.SetCard($"{status}{ended}\nRecording <b>{Core.RecordingManager.RecordingStatus}</b>   " +
                        $"Playback <b>{Core.PlaybackManager.PlaybackStatus}</b>\nLast file: {file}\n" +
                        $"<size=26>Folder: {Application.persistentDataPath}</size>");
        }

        private void ToggleRecording()
        {
            if (IsRecording)
            {
                StopRecording();
                return;
            }

            // Tell ARCore where to save the MP4, and to stop by itself if the app goes to the background
            string path = Path.Combine(Application.persistentDataPath, $"session-{DateTime.Now:yyyyMMdd-HHmmss}.mp4");
            var config = ScriptableObject.CreateInstance<ARCoreRecordingConfig>();
            config.Mp4DatasetUri = new Uri(path);
            config.AutoStopOnPause = true;
            RecordingResult result = Core.RecordingManager.StartRecording(config);
            if (result != RecordingResult.OK)
            {
                status = $"<color=#EB5454>Could not record: {result}</color>";
                return;
            }
            PlayerPrefs.SetString(PrefsKey, path);
            PlayerPrefs.Save();
            status = "<color=#EB5454>● Recording.</color> Walk around slowly, then press STOP.";
            recordButton.text = "STOP";
            Hud.CompleteStep(0);
        }

        private void StopRecording()
        {
            RecordingResult result = Core.RecordingManager.StopRecording();
            status = result == RecordingResult.OK
                ? "<color=#5BD17A>Saved.</color> Press REPLAY LAST to play it back."
                : $"<color=#EB5454>Could not stop: {result}</color>";
            recordButton.text = "RECORD";
            if (result == RecordingResult.OK) Hud.CompleteStep(1);
        }

        private void SwitchTo(string file)
        {
            if (switching) return;
            if (file != null && !File.Exists(file))
            {
                Hud.ShowMessage("No recording yet: press RECORD first.");
                return;
            }
            Core.StartCoroutine(SwitchSource(file)); // on Core, so the session is resumed even if the lab closes meanwhile
        }

        /// <summary>Swaps where ARCore gets its images from: a file, or the live camera (file = null).</summary>
        private IEnumerator SwitchSource(string file)
        {
            if (IsRecording) StopRecording();
            bool wasReplaying = IsReplaying;
            switching = true;
            Core.Session.enabled = false; // pause the AR session: ARCore only allows the swap while paused
            yield return null;
            PlaybackResult result = Core.PlaybackManager.SetPlaybackDatasetUri(file == null ? null : new Uri(file));
            yield return null;
            Core.Session.enabled = true; // resume: ARCore now reads from the file (or the camera again)
            switching = false;
            if (this == null) yield break; // the lab was closed meanwhile: leave the next lab's HUD alone

            if (result != PlaybackResult.OK)
            {
                status = $"<color=#EB5454>Playback failed: {result}</color>";
                yield break;
            }
            if (file != null)
            {
                status = "<color=#5BD17A>Replaying.</color> ARCore now sees the recording instead of the camera.";
                Hud.CompleteStep(2);
            }
            else
            {
                status = "Back to the live camera.";
                if (wasReplaying) Hud.CompleteStep(3);
            }
        }
    }
}
