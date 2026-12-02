using System.IO;
using UnityEngine;

public class PhotogramRecorder : MonoBehaviour
{
    private Material tvMaterial;
    private WebCamTexture webcamTexture;
    private string generatedPhotogramsPath = "";
    private int captureCounter = 1;

    void Start()
    {
        tvMaterial = GetComponent<Renderer>().material;

        WebCamDevice[] devices = WebCamTexture.devices;
        if (devices.Length == 0)
        {
            Debug.LogError("No se ha encontrado ninguna cámara.");
            enabled = false;
            return;
        }

        string cameraName = devices[0].name;
        Debug.Log("Cámara seleccionada: " + cameraName);

        webcamTexture = new WebCamTexture(cameraName);
        tvMaterial.mainTexture = webcamTexture;

        Debug.Log("Pulsa S para iniciar, P para parar y X para capturar.");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            tvMaterial.mainTexture = webcamTexture;
            webcamTexture.Play();
            Debug.Log("Captura de vídeo iniciada");
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            webcamTexture.Stop();
            Debug.Log("Captura de vídeo detenida");
        }

        if (Input.GetKeyDown(KeyCode.X))
        {
            TakeSnapshot();
        }
    }

    void TakeSnapshot()
    {
        Texture2D snapshot = new Texture2D(webcamTexture.width, webcamTexture.height);
        snapshot.SetPixels(webcamTexture.GetPixels());
        snapshot.Apply();

        string file = generatedPhotogramsPath + captureCounter.ToString() + ".png";
        File.WriteAllBytes(file, snapshot.EncodeToPNG());
        Debug.Log("Fotograma guardado en: " + Path.GetFullPath(file));

        Destroy(snapshot);
        captureCounter++;
    }

    void OnDestroy()
    {
        if (webcamTexture != null && webcamTexture.isPlaying)
        {
            webcamTexture.Stop();
        }
    }
}