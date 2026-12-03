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
            Debug.LogError("No camera was found.");
            enabled = false;
            return;
        }

        string cameraName = WebCamTexture.devices[0].name;
        Debug.Log("Selected camera: " + cameraName);

        webcamTexture = new WebCamTexture(cameraName);
        savePath = Application.persistentDataPath;

        Debug.Log("Press S to start, P to stop and X to capture.");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            StartVideoCapture();
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            StopVideoCapture();
        }

        if (Input.GetKeyDown(KeyCode.X) && webcamTexture.isPlaying)
        {
            CaptureFrame();
        }
    }

    private void StartVideoCapture()
    {
        tvMaterial.mainTexture = webcamTexture;
        webcamTexture.Play();
        Debug.Log("Video capture started");
    }

    private void StopVideoCapture()
    {
        webcamTexture.Stop();
        Debug.Log("Video capture stopped");
    }

    private void CaptureFrame()
    {
        Texture2D snapshot = new Texture2D(webcamTexture.width, webcamTexture.height);
        snapshot.SetPixels(webcamTexture.GetPixels());
        snapshot.Apply();

        string file = Path.Combine(savePath, captureCounter + ".png");
        File.WriteAllBytes(file, snapshot.EncodeToPNG());
        Debug.Log("Frame saved to: " + file);

        Destroy(snapshot);
        captureCounter++;
    }
}
