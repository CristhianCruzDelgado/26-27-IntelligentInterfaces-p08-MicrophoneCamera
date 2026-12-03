using System.IO;
using UnityEngine;

public class PhotogramRecorder : MonoBehaviour
{
    private Material tvMaterial;
    private WebCamTexture webcamTexture;
    private string savePath;
    private int captureCounter = 1;

    void Start()
    {
        tvMaterial = GetComponent<Renderer>().material;

        if (WebCamTexture.devices.Length == 0)
        {
            Debug.LogError("No se ha encontrado ninguna cámara.");
            enabled = false;
            return;
        }

        string cameraName = WebCamTexture.devices[0].name;
        Debug.Log("Cámara seleccionada: " + cameraName);

        webcamTexture = new WebCamTexture(cameraName);
        savePath = Application.persistentDataPath;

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

        if (Input.GetKeyDown(KeyCode.X) && webcamTexture.isPlaying)
        {
            Texture2D snapshot = new Texture2D(webcamTexture.width, webcamTexture.height);
            snapshot.SetPixels(webcamTexture.GetPixels());
            snapshot.Apply();

            string file = Path.Combine(savePath, captureCounter + ".png");
            File.WriteAllBytes(file, snapshot.EncodeToPNG());
            Debug.Log("Fotograma guardado en: " + file);

            Destroy(snapshot);
            captureCounter++;
        }
    }
}