# Turbo Drift Prototype

## Setup Instructions

1.  **Create Unity Project**:
    - Open Unity Hub.
    - Create a new 3D Project (URP recommended for mobile, but Standard works too).
    - Name it "TurboDrift".

2.  **Import Assets**:
    - Copy the `Assets` folder from this generated output into your Unity Project's root directory.

3.  **Scene Setup**:
    - Open the default SampleScene.
    - **Ground**: Create a Plane, scale it up (100, 1, 100).
    - **Car**: 
        - Create a Cube or import a car model.
        - Add a `Rigidbody` component (Mass: 1500).
        - Add the `CarController` script.
        - Assign Wheel transforms if you have them, or leave empty for physics-only test.
        - Tag this object as "Player".
    - **Camera**:
        - Select Main Camera.
        - Add `CameraFollow` script.
        - Drag the Car object into the `Target` field.
    - **Game Manager**:
        - Create an empty GameObject named "GameManager".
        - Add `GameManager` script.
    - **UI**:
        - Create a Canvas.
        - Add `UIManager` script.
        - Create Panels for Menu, HUD, Pause, Results and assign them to the script.

4.  **Play**:
    - Press Play in Editor.
    - Use WASD or Arrow Keys to drive. Space for Handbrake.

## Controls
- **Steer**: A/D or Left/Right
- **Accelerate**: W or Up
- **Brake/Reverse**: S or Down
- **Handbrake**: Space
