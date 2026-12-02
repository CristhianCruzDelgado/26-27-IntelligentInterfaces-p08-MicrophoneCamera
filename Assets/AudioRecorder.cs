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

        string[] devices = Microphone.devices;
        if (devices.Length == 0)
        {
            Debug.LogError("No se ha encontrado ningún micrófono.");
            enabled = false;
            return;
        }

        microphone = devices[0];
        Debug.Log("Micrófono seleccionado: " + microphone);

        Microphone.GetDeviceCaps(microphone, out int minFreq, out int maxFreq);
        if (maxFreq > 0)
        {
            frequency = Mathf.Clamp(frequency, minFreq, maxFreq);
        }

        audioSource.loop = false;
        Debug.Log("Mantén pulsada R para grabar; al soltarla se reproduce por los altavoces. E para parar.");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            StartMicrophone(false);
        }

        if (isRecording && (Input.GetKeyUp(KeyCode.R) || !Microphone.IsRecording(microphone)))
        {
            StopAndPlayRecording();
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            StopMicrophone();
        }
    }

    void StartMicrophone(bool loop)
    {
        audioSource.Stop();
        audioSource.clip = Microphone.Start(microphone, loop, recordSeconds, frequency);
        isRecording = true;
        Debug.Log("Micrófono iniciado... suelta R para reproducir");
    }

    void StopAndPlayRecording()
    {
        isRecording = false;
        int samples = Microphone.GetPosition(microphone);
        AudioClip recording = audioSource.clip;

        if (Microphone.IsRecording(microphone))
        {
            Microphone.End(microphone);
        }
        else
        {
            samples = recording.samples;
        }

        if (samples <= 0)
        {
            Debug.LogWarning("No se ha grabado audio.");
            return;
        }

        float[] data = new float[samples * recording.channels];
        recording.GetData(data, 0);
        AudioClip trimmed = AudioClip.Create("Grabacion", samples, recording.channels, recording.frequency, false);
        trimmed.SetData(data, 0);

        audioSource.clip = trimmed;
        audioSource.Play();
        Debug.Log("Reproduciendo grabación (" + (samples / (float)recording.frequency).ToString("F1") + " s)");
    }

    void StopMicrophone()
    {
        isRecording = false;
        audioSource.Stop();
        if (Microphone.IsRecording(microphone))
        {
            Microphone.End(microphone);
            Debug.Log("Micrófono detenido");
        }
    }

    void OnDestroy()
    {
        if (!string.IsNullOrEmpty(microphone) && Microphone.IsRecording(microphone))
        {
            Microphone.End(microphone);
        }
    }
}
