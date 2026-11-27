# 🏎️ RACECITY — 3D Mobile Car Racing Game

<p align="center">
  <img src="Screenshots/banner.png" alt="RACECITY Banner" width="100%"/>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Engine-Unity%206-000000?style=for-the-badge&logo=unity&logoColor=white" />
  <img src="https://img.shields.io/badge/Platform-Android-3DDC84?style=for-the-badge&logo=android&logoColor=white" />
  <img src="https://img.shields.io/badge/Language-C%23-239120?style=for-the-badge&logo=csharp&logoColor=white" />
  <img src="https://img.shields.io/badge/Status-In%20Development-orange?style=for-the-badge" />
</p>

<p align="center">
  <b>A 3D mobile car racing game built with Unity 6 — featuring realistic car physics, AI opponents, multiple weather maps, and a garage car selection system.</b>
</p>

---

## 📸 Screenshots

<p align="center">
  <img src="Screenshots/garage.jpeg" alt="Garage" width="30%"/>
  <img src="Screenshots/gameplay_day.jpeg" alt="Day Race" width="30%"/>
  <img src="Screenshots/gameplay_night.jpeg" alt="Night Race" width="30%"/>
</p>

<p align="center">
  <img src="Screenshots/map_selection.jpeg" alt="Car Selection" width="30%"/>
  <img src="Screenshots/speedometer.jpeg" alt="Speedometer HUD" width="30%"/>
  <img src="Screenshots/finish.jpg" alt="Finish Screen" width="30%"/>
</p>



---

## 🎮 Game Features

| Feature | Description |
|---|---|
| 🏁 **Realistic Car Physics** | WheelCollider-based driving with suspension, friction curves, 5-gear simulation, and downforce |
| 🤖 **AI Opponents** | Waypoint-based AI cars that race against you on the track |
| 🚗 **Car Selection** | Choose from multiple cars in an interactive 3D garage |
| 🌦️ **3 Weather Maps** | Race in Day, Night, or Rainy conditions on a city track |
| 📱 **Touch Controls** | Mobile-optimized on-screen buttons with input smoothing and dead zones |
| 🗺️ **Minimap** | Real-time top-down minimap showing routes and car positions |
| ⏱️ **Race Countdown** | 5-second countdown timer before race start |
| 🏆 **Win/Lose System** | Finish line trigger detects who crosses first |
| 📊 **Speedometer HUD** | Analog speedometer with rotating arrow needle |
| 🎵 **Dynamic Audio** | Engine sounds change based on speed and gear |

---

## 🏗️ Project Architecture

```
RACECITY
├── Scripts/
│   ├── Player/
│   │   └── PlayerCarController.cs    # Core car physics & driving
│   ├── AI/
│   │   ├── OpponentCar.cs            # AI car movement
│   │   ├── OpponentCarWaypoints.cs   # AI pathfinding along waypoints
│   │   └── Waypoint.cs               # Waypoint node (linked list)
│   ├── Camera/
│   │   ├── SmoothCameraFollow.cs     # Third-person chase camera
│   │   └── CameraViewScript.cs       # Intro camera sequence
│   ├── UI/
│   │   ├── Menu.cs                   # Pause/Resume & scene navigation
│   │   ├── CarSelection.cs           # Garage car picker
│   │   ├── Speedometer.cs            # Speed HUD with arrow
│   │   └── SkipButton.cs             # Skip intro sound
│   ├── Input/
│   │   └── MobileInput.cs            # Touch button input system
│   ├── GameLogic/
│   │   ├── Timer.cs                  # Race countdown system
│   │   └── Finish.cs                 # Win/Lose detection
│   ├── Minimap/
│   │   ├── Minimap.cs                # Top-down minimap camera
│   │   ├── MinimapMarker.cs          # Object tracking on minimap
│   │   └── MinimapWaypoint.cs        # Waypoint gizmos
│   └── Editor/
│       ├── WaypointEditor.cs         # Waypoint visualization
│       └── WaypointManagerWindow.cs  # Custom editor tool
└── Screenshots/                      # Game screenshots
```

---

## 🔧 Technical Details

### Car Physics System
The player car uses Unity's `WheelCollider` with **all-wheel drive (AWD)** and carefully tuned parameters:

```csharp
// 5-gear system with progressive torque
public float[] gearSpeeds = { 0f, 20f, 45f, 75f, 100f };
public float[] gearTorque = { 0.5f, 0.65f, 0.8f, 0.9f, 1.0f };

// Speed-dependent steering (reduces at high speed)
float steerReduction = speedRatio * speedRatio;
float targetMaxSteer = Mathf.Lerp(maxSteerAngle, highSpeedSteerAngle, steerReduction);
```

### Mobile Input System
Touch controls use static boolean flags for zero-allocation, real-time input:

```csharp
public class MobileInput : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public static bool isForward, isBackward, isLeft, isRight, isBrake;
}
```

### AI Opponent System
AI cars follow a **linked-list waypoint chain** with randomized path width:

```csharp
public Vector3 GetPosition()
{
    Vector3 minBound = transform.position + transform.right * waypointWidth / 2f;
    Vector3 maxBound = transform.position - transform.right * waypointWidth / 2f;
    return Vector3.Lerp(minBound, maxBound, Random.Range(0f, 1f));
}
```

---

## 🛠️ Built With

| Tool | Version |
|---|---|
| **Unity** | 6000.0.79f1 (Unity 6) |
| **C#** | .NET Standard |
| **Cinemachine** | 2.10.7 |
| **TextMesh Pro** | Included |
| **Adaptive Performance** | Included |
| **Target Platform** | Android (Min SDK 22) |

---

## 🗺️ Game Scenes

| Scene | Description |
|---|---|
| `Garage` | Main menu with 3D garage environment, car selection, and map picker |
| `scene_day` | City race track — bright daytime lighting |
| `scene_night` | City race track — night with street lights |
| `scene_overcast` | City race track — rainy/overcast weather |

---

## 📋 How to Use These Scripts

> ⚠️ This repository contains **only the C# scripts** from the project (not the full Unity project, as it's ~2 GB with assets).

To use these scripts in your own Unity project:

1. Create a new **Unity 6** project (3D Mobile template)
2. Copy the `Scripts/` folder into your `Assets/` directory
3. Set up your car with 4 `WheelCollider` components and assign them in `PlayerCarController`
4. Create on-screen buttons and attach `MobileInput` with the correct `ButtonType`
5. Create waypoint GameObjects with the `Waypoint` component for AI paths
6. Use the custom editor tool (**Waypoint → Waypoints Editor Tools**) to create waypoint chains

---

## 🤝 Contributing

This is a personal project, but suggestions and feedback are welcome! Feel free to:
- Open an **Issue** for bug reports or feature requests
- Submit a **Pull Request** with improvements
- ⭐ **Star** this repo if you found it helpful!

---

## 📜 License

This project is for **educational and portfolio purposes**.  
3D assets (cars, city environment, garage) are from third-party asset packs and are **not included** in this repository.

---

## 👤 Author

**SAADI**  
Unity Game Developer

---

<p align="center">
  <img src="Screenshots/gameplay_day.jpg" alt="Gameplay" width="60%"/>
  <br/>
  <i>🏁 Race through the city. Beat the AI. Win the race.</i>
</p>
