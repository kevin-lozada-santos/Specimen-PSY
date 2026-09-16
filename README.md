# Project PSY

Unity XR prototype for controller-free object interaction using hand tracking and physics.

Users can levitate, pull, hold, and throw a virtual object through tracked hand poses and motion.

## Features

- Hand-pose detection with `XRHandSubsystem`
- Open-hand levitation
- Closed-hand pull and grab behavior
- Physics-based release and throwing
- Smoothed object movement to reduce tracking noise
- Rigidbody-based interaction with Unity physics
- OpenXR-compatible XR setup

## Technical focus

The project translates noisy real-world hand-tracking input into stable game interactions. Gesture state, motion smoothing, physics response, release behavior, and positional constraints are coordinated so the object remains responsive without feeling disconnected from the user's movement.

## Stack

- Unity 2022.3.22f1
- C#
- XR Hands
- XR Interaction Toolkit
- OpenXR
- Unity Physics

## Demo

[Watch the demo on YouTube](https://www.youtube.com/watch?v=RDy7KrBNRgk)

## Setup

```bash
git clone https://github.com/kevin-lozada-santos/Project-PSY.git
```

Open the repository with a compatible Unity 2022.3 installation and configure an OpenXR runtime with hand-tracking support.

Hardware behavior depends on the target headset and runtime configuration.
