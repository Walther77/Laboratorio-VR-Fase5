# Laboratorio VR – Phase 5

## 1. Project Description

Laboratorio VR is an interactive Virtual Reality project developed using Unity 6.3 LTS.

The project provides an immersive virtual laboratory environment where users can explore the scene, interact with virtual objects, and experience object manipulation through VR controller simulation.

The main objective is to demonstrate fundamental Virtual Reality development concepts, immersive interaction, and object manipulation using XR technologies.

## 2. Technologies Used

- **Unity 6.3 LTS** - Game engine and development environment.
- **C#** - Programming language used for interaction scripts.
- **XR Interaction Toolkit** - VR interaction and object manipulation.
- **OpenXR** - Cross-platform XR support.
- **Android Build Support** - Android APK generation and deployment.
- **Meta Quest SDK** - Meta Quest development integration, subject to the installed project configuration.

## 3. Project Features

- Interactive virtual laboratory environment.
- VR controller simulation.
- Object interaction and collection.
- Object grabbing, manipulation, and release.
- Interactive main menu.
- Virtual environment exploration.
- Android APK build.

## 4. Project Structure

The repository contains the following main folders:

- `Assets/` - Scenes, scripts, materials, prefabs, and project resources.
- `Packages/` - Unity packages and project dependencies.
- `ProjectSettings/` - Project configuration settings.

## 5. How to Build and Install the APK

### Requirements

- Unity 6.3 LTS.
- Android Build Support.
- XR Interaction Toolkit.
- OpenXR configuration.
- Compatible Android-based VR device.

### Build Instructions

1. Open Unity Hub.
2. Select Add Project from Disk.
3. Choose the Laboratorio VR project folder.
4. Open the project using Unity 6.3 LTS.
5. Wait for Unity to import all assets and packages.
6. Open File → Build Profiles.
7. Select Android as the target platform.
8. Verify that the correct scene is included in the Scene List.
9. Review Android Player Settings.
10. Configure the APK signing settings.
11. Select Build to generate the APK file.

### Installation Instructions

1. Download the APK file.
2. Transfer it to a compatible Android device.
3. Enable installation from authorized external sources if required.
4. Install the APK.
5. Launch the application.
6. Test the virtual environment and object interactions.

## 6. APK Digital Signature Verification

The Android APK was digitally signed using a custom Java Keystore.

The signature was verified using the Android SDK `apksigner` tool.

- **Keystore file:** `DEMO2-release.keystore`
- **Key alias:** `demo2release`
- **Signature scheme:** APK Signature Scheme v2
- **Signing algorithm:** RSA
- **Key size:** 2048 bits
- **Verification result:** Successful (`Verifies: true`)
- **Number of signers:** 1

The APK passed the cryptographic signature verification process.

## 7. Project Downloads

- **Android APK:** [Download APK](https://1drv.ms/u/c/2a4bcc5d2fa3b5d2/IQBn_P_AlV6LTpnaMKyCAlVUAVi5H8B2-OYnmvC6jEglzR4?e=o6qMO4)
- **Unity Source Code:** [Download Unity Project ZIP](https://1drv.ms/u/c/2a4bcc5d2fa3b5d2/IQA7ShmjOqHZR5JtTUizquSsAU9ejRoZKBhUuszA1DBAGXU?e=M90CXv)
- **GitHub Repository:** https://github.com/Walther77/Laboratorio-VR-Fase5
- **International Showcase:** https://walther77.itch.io/laboratorio-vr-fase-5

## 8. Known Issues

- Physical Meta Quest headset testing has not yet been performed.
- Performance measurements on physical VR hardware remain pending.
- Device compatibility may vary depending on hardware and XR configuration.

## 9. Future Improvements

- Optimize performance for standalone VR devices.
- Improve visual quality and environmental details.
- Expand interactive laboratory activities.
- Add additional objects and interaction mechanics.
- Improve audio and animation feedback.
- Perform additional testing on Meta Quest hardware.

## 10. AI Tools Used

ChatGPT was used as an educational support tool during project development for technical guidance, troubleshooting, documentation organization, and explanations of Unity and XR concepts.

Generative AI was also used to create promotional visual material for the project presentation.

The development, implementation, and final validation of the project remain the responsibility of the student.

## 11. Author

**Walther77**

Virtual Reality Development – Phase 5

Universidad Nacional Abierta y a Distancia (UNAD).
