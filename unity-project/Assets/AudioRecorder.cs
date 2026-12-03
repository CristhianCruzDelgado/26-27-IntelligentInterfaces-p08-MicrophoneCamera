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
            Debug.LogError("No se ha encontrado ningún micrófono.");
            enabled = false;
            return;
        }

        microphone = Microphone.devices[0];
        Debug.Log("Micrófono seleccionado: " + microphone);
        Debug.Log("Mantén pulsada R para grabar; al soltarla se reproduce por los altavoces. E para parar.");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            audioSource.Stop();
            audioSource.clip = Microphone.Start(microphone, false, recordSeconds, frequency);
            isRecording = true;
            Debug.Log("Grabando... suelta R para reproducir");
        }

        if (isRecording && Input.GetKeyUp(KeyCode.R))
        {
            isRecording = false;
            Microphone.End(microphone);
            audioSource.Play();
            Debug.Log("Reproduciendo grabación");
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            isRecording = false;
            audioSource.Stop();
            Microphone.End(microphone);
            Debug.Log("Micrófono detenido");
        }
    }
}
