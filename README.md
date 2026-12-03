# Multimodal Interfaces in Unity3D: Microphone and Camera

This report documents the implementation of an academic Unity3D application
that uses the input components of the device: the **microphone** and the
**camera** of the computer. The project reuses the warriors scene from previous
practices, adds sound effects when a warrior reaches its goal, and places a 
entral screen with speakers in an open space. The speakers play back what the 
microphone records, and the screen shows what the webcam captures, with the 
possibility of saving still frames as PNG images.

## Objective

The practice requires working with the input components offered by the
`UnityEngine` namespace:

- **Sound effects:** play one of the provided sounds through an `AudioSource`
  when a warrior reaches a goal in the warriors scene.
- **Microphone:** create a scene in an open space with a central screen and
  speakers that, when the **R** key is pressed, play the sound captured by the
  device microphone (`Microphone.Start` / `Microphone.End`).
- **Camera:** show the images captured by the camera on the screen of the same
  scene by means of a `WebCamTexture` assigned to the `mainTexture` of the
  screen material, allowing the user to start, stop and capture frames.
- **Camera name:** print the name of the camera in use in the console.
- **Snapshots:** capture isolated frames into a `Texture2D` and store them as
  PNG files.

As recommended in the assignment, both scripts first retrieve the list of
available devices (`Microphone.devices` and `WebCamTexture.devices`) to handle
the case in which there is no device and to select the one that is used.

## System Architecture and Component Configuration

### Scene Hierarchy Overview

The scene combines the warriors scene of previous practices with the new
multimedia elements: two speakers and a TV that acts as the central screen.

![screenshot-1.png](./screenshots/screenshot-1.png)

*Figure 1: Scene Hierarchy showing the Main Camera, Directional Light, Plane,
Cube, Cylinder, the shield, the knights (`FootmanPolyart`), the villains
(`FreeLichPolyart`), the speakers (`Speaker2`) and the TV (`TV LED 30¨`).*

- **Cube:** player controlled with the keyboard (`CubePlayer`).
- **Cylinder:** reference object that raises an event when the cube gets
  close to it (`CylinderProximityNotifier`).
- **Knights and villains:** humanoids that walk towards the shield when the
  event is raised (`HumanoidObserver`). They are tagged `Knight` and
  `Villain` respectively.
- **Shield (`shield3 Obj`):** goal of the warriors. It holds an `AudioSource`
  and the `Sound` script, which plays a sound when something reaches it.
- **Speakers (`Speaker2`):** hold an `AudioSource` and the `AudioRecorder`
  script that plays back the microphone recording.
- **TV (`TV LED 30¨`):** central screen. Its `Renderer` material receives the
  webcam texture through the `PhotogramRecorder` script.

## Scripts

### System Requirements

The specifications required playing a sound when a warrior reaches its goal,
playing back the microphone through the speakers when pressing **R**, and
showing the camera on the screen with keys to start (**S**), stop (**P**) and
capture frames (**X**). The behavior is distributed between three C# scripts:
`Sound.cs`, `AudioRecorder.cs` and `PhotogramRecorder.cs`. The scripts
inherited from the warriors scene (`CubePlayer.cs`,
`CylinderProximityNotifier.cs` and `HumanoidObserver.cs`) are kept unchanged.

### Sound.cs

`Sound.cs` retrieves the `AudioSource` of the shield in `Start`. In
`OnCollisionEnter`, the private method `ClipFor` selects the clip associated
with the tag of the object that reached the shield (`Cube`, `Knight` or
`Villain`) and returns `null` for any other object. If a clip is found, it is
played with `AudioSource.PlayOneShot`, so several warriors arriving at the same
time can overlap their sounds without cutting each other off.

### AudioRecorder.cs

`AudioRecorder.cs` follows the structure of the `Recorder` template of the
assignment:

- In `Start`, it retrieves the `AudioSource` of the speaker and checks
  `Microphone.devices`. If there is no microphone, it logs an error and
  disables the component; otherwise it selects the first device and prints
  its name in the console.
- In `Update`, it checks the following keys:
  - **R pressed:** stops any previous playback and starts recording with
    `Microphone.Start(microphone, false, 10, 44100)`. The returned `AudioClip`
    (up to 10 seconds, no loop, 44100 Hz) is assigned to the `AudioSource`.
  - **R released:** ends the recording with `Microphone.End` and plays the
    clip through the speakers with `AudioSource.Play`.
  - **E pressed:** lets the user stop the microphone: it stops the playback
    and ends the capture with `Microphone.End`.

Recording while the key is held and playing back when it is released avoids
hearing the speakers while recording, which would cause feedback between the
speakers and the microphone.

### PhotogramRecorder.cs

`PhotogramRecorder.cs` follows the structure of the `TV` template of the
assignment:

- In `Start`, it obtains the material of the screen through
  `GetComponent<Renderer>().material` and checks `WebCamTexture.devices`. If
  there is no camera, it logs an error and disables the component; otherwise
  it **prints the camera name in the console** and creates a `WebCamTexture`
  for it. Snapshots are saved in `Application.persistentDataPath`.
- In `Update`, it checks the following keys:
  - **S:** assigns the `WebCamTexture` to the `mainTexture` of the material
    and starts the capture with `Play()`.
  - **P:** stops the capture with `Stop()`.
  - **X:** if the camera is playing, captures the current frame.
- `CaptureFrame` creates a `Texture2D` with the size of the webcam texture,
  copies the frame as a block of pixels with `SetPixels(GetPixels())`, applies
  the changes and writes the texture to `<counter>.png` with
  `EncodeToPNG` and `File.WriteAllBytes`. The counter is then increased so
  that each snapshot gets its own file, and the temporary texture is destroyed
  to free memory.

Keys are read with `GetKeyDown` instead of `GetKey`, so that each press
triggers the action only once instead of on every frame the key is held
(otherwise holding **X** would save dozens of identical frames).

## System Testing

The application was tested in Play Mode on a computer with a microphone and a
webcam. The following behaviors were verified:

![screenshot-2.png](./screenshots/screenshot-2.png)

*Figure 2: Console output showing the names of the selected microphone and
camera and the paths of the saved frames.*

![screenshot-3.png](./screenshots/screenshot-3.png)

*Figure 3: Example of a frame captured with the **X** key and stored as a PNG
image.*

## Demo

Sound played when the warriors reach the shield: [video-1.mp4](./videos/video-1.mp4)

Camera image shown on the central screen and frame capture:

> **![gif-1.gif](./gifs/gif-1.gif)**

## Other Information

This code was developed by
* [Cristhian Adoney Cruz Delgado](https://github.com/CristhianCruzDelgado)

Contact emails
* <alu0101648293@ull.edu.es>

This code was designed for Intelligent Interfaces, \
signature of the Computer Engineering degree, \
that is studied at the Universidad de La Laguna.

_4 December 2026_
