# Project PSY — XR Hand-Tracking Interaction System

A Unity XR prototype exploring **natural hand-driven object manipulation** without traditional controllers. The interaction model lets a player levitate, pull, hold, and throw a physics object using tracked hand poses and motion.

This project is part of my broader work across **XR interaction, real-time systems, AI developer tooling, and agent infrastructure**.

## What I built

- **Hand-pose interaction logic** using `XRHandSubsystem`
- **Levitation** triggered from an open-hand pose
- **Pull / grab behavior** driven by a closed-hand pose
- **Physics-based throwing** using tracked release motion
- **Smoothed object movement** to reduce noisy hand-tracking motion
- **Unity physics integration** so interaction remains physically responsive instead of behaving like a scripted animation
- **OpenXR-based implementation** intended for modern standalone XR hardware

## Engineering focus

The interesting part of this project is not the block itself — it is the interaction boundary between noisy real-world hand tracking and deterministic game behavior.

The system has to translate imperfect tracked input into actions that still feel intentional. That means balancing gesture recognition, smoothing, physics response, release behavior, and positional constraints without making the object feel disconnected from the player.

## Technology

- **Unity 2022.3.22f1**
- **C#**
- **XR Hands**
- **XR Interaction Toolkit**
- **OpenXR**
- **Unity physics / Rigidbody interaction**

## Demo

[![Watch the demo on YouTube](https://img.shields.io/badge/Watch-Demo-red?logo=youtube)](https://www.youtube.com/watch?v=RDy7KrBNRgk)

## Run the project

```bash
git clone https://github.com/kevin-lozada-santos/Project-PSY.git
```

Open the repository as a Unity project with a compatible Unity 2022.3 installation and an OpenXR-capable XR setup.

Hardware support depends on the headset, runtime, and hand-tracking configuration available on the target device.

## What this demonstrates

This project shows experience with:

- real-time interaction systems
- spatial input and noisy sensor data
- gameplay-oriented state transitions
- physics-driven UX
- Unity / C# architecture
- XR debugging and iteration

## Other selected work

- **[Brain Scanner walkthrough](https://github.com/kevin-lozada-santos/brain-scanner-walkthrough)** — public evidence and demos for a hosted MCP developer tool that maps project relationships for coding agents.
- **[Territorial Multiplayer](https://github.com/kevin-lozada-santos/territorial-multiplayer)** — browser multiplayer game work spanning WebRTC, matchmaking, Firebase fallback, and Cloudflare signaling infrastructure.
- **[Codex Timer Skill](https://github.com/kevin-lozada-santos/codex-timer-skill)** — an execution-contract skill for time-bounded AI coding-agent work.

---

Built by **Kevin Lozada Santos**.