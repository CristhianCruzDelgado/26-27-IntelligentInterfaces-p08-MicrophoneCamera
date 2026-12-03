using UnityEngine;

public class AudioRecorder : MonoBehaviour
{
    private AudioSource audioSource;
    private string microphone;
    private int recordSeconds = 10;
    private int frequency = 44100;
    private bool isRecording = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (Microphone.devices.Length == 0)
        {
            Debug.LogError("No microphone was found.");
            enabled = false;
            return;
        }

        microphone = Microphone.devices[1];
        Debug.Log("Selected microphone: " + microphone);
        Debug.Log("Hold R to record; release it to play the recording through the speakers. Press E to stop.");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            StartRecording();
        }

        if (isRecording && Input.GetKeyUp(KeyCode.R))
        {
            PlayRecording();
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            StopMicrophone();
        }
    }

    private void StartRecording()
    {
        audioSource.Stop();
        audioSource.clip = Microphone.Start(microphone, false, recordSeconds, frequency);
        isRecording = true;
        Debug.Log("Recording... release R to play it back");
    }

    private void PlayRecording()
    {
        isRecording = false;
        Microphone.End(microphone);
        audioSource.Play();
        Debug.Log("Playing recording");
    }

    private void StopMicrophone()
    {
        isRecording = false;
        audioSource.Stop();
        Microphone.End(microphone);
        Debug.Log("Microphone stopped");
    }
}
