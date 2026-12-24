# Extreme Car Driving Simulator 4.0: decompiled code

C# recovered with ILSpy from the Android game `com.aim.racing` 4.0, made in Unity 4.6 by AxesInMotion. This is not the
original source: local variable names (`num`, `flag`, `array2`) were made up by the decompiler, and comments are lost.

| Folder | What it is |
| --- | --- |
| `Assembly-CSharp` | The game itself, plus store/ad/social plugins and NGUI |
| `Assembly-CSharp-firstpass` | Plugins: Unibill, Unity Ads, anti-cheat |
| `Assembly-UnityScript`, `Assembly-UnityScript-firstpass` | Unity's standard scripts, shown as C# |

Good places to start in `Assembly-CSharp`:

- Car physics: `CarControl.cs`, `CarWheel.cs`, `CarVisuals.cs`, `CarSettings.cs`
- Input: `CarMain.cs`, `GameLogic.cs`, `CarSteeringWheel.cs`
- Traffic: `CarController.cs`, `AIContoller.cs`, `Crossing.cs`, `TrafficWaypoint.cs`
- Menus: `GUIMenuLogic.cs`, `GUIGameLogic.cs`, `GUIWorkshopLogic.cs`, `GUIStoreLogic.cs`

It holds no models, textures, sounds or scenes, so it does not build into a game by itself. The `.csproj` files expect the
game's DLLs in a `Managed` folder, which is not included. The developer's advertising IDs were replaced with `REMOVED`.

## Rights

The game and its code belong to AxesInMotion. The plugins (NGUI, Edy's Vehicle Physics, Prefab Evolution, Unibill,
Anti-Cheat Toolkit and others) belong to their authors. No licence to reuse any of it is given here.
Port to the web by Marki.
