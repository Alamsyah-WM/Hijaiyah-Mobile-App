
using System.Collections;
using UnityEngine;
using UnityEngine.Android;
using TMPro;

public class ARLearningUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text instructionText;
    [SerializeField] private GameObject audioButtons;

    [Header("Example Pronunciation")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip exampleAudio;

    [Header("Recording")]
    [SerializeField] private int maxRecordingSeconds = 10;

    private bool isRecording = false;
    private AudioClip recordedAudio;
    private string microphoneDevice;
    private Coroutine recordingTimer;

    private void Start()
    {
        ShowScanningUI();
    }

    public void ShowScanningUI()
    {
        StopRecording();

        instructionText.text =
            "Arahkan kamera ke permukaan datar";

        audioButtons.SetActive(false);
    }

    public void ShowLetterUI(
        string arabicLetter,
        string pronunciation,
        AudioClip pronunciationAudio)
    {
        StopRecording();

        exampleAudio = pronunciationAudio;

        instructionText.text =
            $"Ucapkan: {arabicLetter} ({pronunciation})";

        audioButtons.SetActive(true);
    }

    // Call this when the 3D Ba letter appears
    public void OnLetterBPlaced()
    {
        ShowLetterUI("ب", "Ba", exampleAudio);
    }

    // SPEAKER BUTTON
    public void PlayExampleAudio()
    {
        if (isRecording)
        {
            Debug.Log("Stop recording before playing audio.");
            return;
        }

        if (audioSource == null || exampleAudio == null)
        {
            Debug.LogWarning("Example audio is missing.");
            return;
        }

        audioSource.Stop();
        audioSource.PlayOneShot(exampleAudio);
    }

    // MICROPHONE BUTTON
    public void ToggleRecording()
    {
        if (isRecording)
        {
            StopRecording();
        }
        else
        {
            StartCoroutine(StartRecording());
        }
    }

    private IEnumerator StartRecording()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (!Permission.HasUserAuthorizedPermission(
            Permission.Microphone))
        {
            Permission.RequestUserPermission(
                Permission.Microphone);

            yield return new WaitUntil(() =>
                Permission.HasUserAuthorizedPermission(
                    Permission.Microphone) ||
                !Application.isFocused);

            if (!Permission.HasUserAuthorizedPermission(
                Permission.Microphone))
            {
                instructionText.text =
                    "Izin mikrofon diperlukan";
                yield break;
            }
        }
#endif

        if (Microphone.devices.Length == 0)
        {
            instructionText.text =
                "Mikrofon tidak tersedia";
            yield break;
        }

        audioSource.Stop();

        microphoneDevice = Microphone.devices[0];

        recordedAudio = Microphone.Start(
            microphoneDevice,
            false,
            maxRecordingSeconds,
            44100
        );

        if (recordedAudio == null)
        {
            instructionText.text =
                "Gagal memulai rekaman";
            yield break;
        }

        isRecording = true;
        instructionText.text = "Sedang merekam...";

        recordingTimer = StartCoroutine(
            AutoStopRecording()
        );
    }

    private IEnumerator AutoStopRecording()
    {
        yield return new WaitForSeconds(
            maxRecordingSeconds
        );

        recordingTimer = null;
        StopRecording();
    }

    private void StopRecording()
    {
        if (!isRecording)
            return;

        if (recordingTimer != null)
        {
            StopCoroutine(recordingTimer);
            recordingTimer = null;
        }

        Microphone.End(microphoneDevice);
        isRecording = false;

        instructionText.text =
            "Rekaman selesai. Ucapkan: ب (Ba)";
    }

    private void OnDisable()
    {
        StopRecording();
    }
}
