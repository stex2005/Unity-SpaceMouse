# Unity SpaceMouse

---

We're currently working on lots of things! Please leave a comment to help us identify what features to build next.

---

## Introduction

This Unity project provides 6DOF (6 Degrees of Freedom) control for 3D objects using a SpaceMouse device. The project allows you to control object translation and rotation in real-time with configurable settings for sensitivity, deadband, and movement modes. The SpaceMouse input is processed through Unity's Input System and applied to target GameObjects with support for both local and global coordinate systems.

## Features

- **6DOF Control**: Full 6 degrees of freedom control (3 translation + 3 rotation axes)
- **Configurable Settings**: Adjustable gain and deadband for both translation and rotation
- **Movement Modes**: Support for both first-person (local) and global coordinate systems
- **Lock Controls**: Optional locking of translation or rotation axes
- **Real-time Logging**: Configurable debug logging of SpaceMouse input data
- **Unity Input System**: Modern Unity Input System integration for reliable device handling

## Prerequisites

- Unity 2020.3 or newer
- 3Dconnexion SpaceMouse device (SpaceNavigator, SpaceMouse Pro, etc.)
- Windows, macOS, or Linux (device driver support required)

## Setup Instructions

### 0. Connect to GitHub with SSH

- Check for existing SSH keys [(link)](https://docs.github.com/en/authentication/connecting-to-github-with-ssh/checking-for-existing-ssh-keys)
- Generate a new SSH key and add it to the ssh-agent [(link)](https://docs.github.com/en/authentication/connecting-to-github-with-ssh/generating-a-new-ssh-key-and-adding-it-to-the-ssh-agent)
- Add a new SSH key to your GitHub account [(link)](https://docs.github.com/en/authentication/connecting-to-github-with-ssh/adding-a-new-ssh-key-to-your-github-account)

### 1. Clone the Repository

Clone the repository to your local machine:

```bash
git clone <repository-url>
```

### 2. Install SpaceMouse Drivers

Before using the project, ensure you have the appropriate SpaceMouse drivers installed:

- **Windows**: Download and install 3Dconnexion drivers from [3Dconnexion website](https://www.3dconnexion.com/support/)
- **macOS**: Install 3Dconnexion drivers from the Mac App Store or 3Dconnexion website
- **Linux**: Install spacenavd driver: `sudo apt-get install spacenavd` (Ubuntu/Debian)

## Unity Packages Installation

### 1. SpaceNavigator Package

The project uses the SpaceNavigator Unity package for SpaceMouse integration:

1. Using Unity 2020.2 or later, open the Package Manager from `Window` -> `Package Manager`.
2. In the Package Manager window, find and click the + button in the upper lefthand corner of the window. Select `Add package from git URL....`

    ![image](https://user-images.githubusercontent.com/29758400/110989310-8ea36180-8326-11eb-8318-f67ee200a23d.png)

3. Enter the git URL for the SpaceNavigator package: `https://github.com/PatHightree/SpaceNavigator.git`
4. Click `Add`.

The full package is also available on the Unity Asset Store.
If you want to install a specific version, download it from the [GitHub releases page](https://github.com/PatHightree/SpaceNavigator/releases) and install it via the disk method.

## Usage

### Basic Setup

1. **Add SpaceMouseManager**: Attach the `SpaceMouseManager` script to a GameObject in your scene
2. **Set Target Object**: Assign the GameObject you want to control to the `Target Object` field
3. **Configure Settings**: Adjust the translation and rotation gain values as needed
4. **Test Control**: Use your SpaceMouse to control the target object

### Configuration Options

#### SpaceMouse Settings
- **Translation Gain**: Multiplier for translation sensitivity (default: 1.0)
- **Translation Deadband**: Minimum input threshold for translation (default: 0.001)
- **Rotation Gain**: Multiplier for rotation sensitivity (default: 1.0)
- **Rotation Deadband**: Minimum input threshold for rotation (default: 0.001)

#### Movement Modes
- **First Person View**: When enabled, movement is relative to the object's local coordinate system
- **Lock Translation**: Disable translation control while keeping rotation
- **Lock Rotation**: Disable rotation control while keeping translation

#### Logging
- **Enable Log**: Toggle debug logging of SpaceMouse input
- **Log Cycle**: Time interval between log outputs (default: 1.0 seconds)

## Contributing

We welcome contributions! Please feel free to submit issues and pull requests to help improve this project.
