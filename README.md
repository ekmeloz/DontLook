# 👀 Don't Look — Core Gameplay Prototype

> 🚧 **Core mechanics complete — UI not yet implemented**  
> A reaction-based camera game where looking in the wrong direction means instant loss.

---

## 🧩 Core Mechanics

- **Front Camera Tracking**  
  Uses the device's **front-facing camera** to detect the player's head orientation in real-time.

- **Direction Prompt**  
  The game randomly shows an **arrow direction** (e.g., left, right, up).

- **Opposite Reaction Rule**  
  The player must **look in any direction other than the shown arrow** to survive.

- **Lose Condition**  
  If the player’s head turns toward the **shown direction**, the game ends immediately.

- **Continuous Challenge**  
  Survive as long as possible while avoiding the shown direction.

---

## 📜 Current Status

✅ **Implemented**
- Camera capture & face tracking
- Random direction generation
- Head pose detection logic
- Lose/win state detection for each round

⚠️ **Missing / Not Implemented**
- User Interface (menus, score display, etc.)
- Sound effects & visual feedback
- Mobile deployment optimizations

---

## 📌 Developer Note

⚠️ **This project is in a “core complete” state** — meaning all main gameplay logic works,  
but no visual or interface layer has been implemented yet.

This repository is shared **for demonstration purposes** to showcase:
- Real-time camera integration
- Head pose detection & processing
- Game logic tied to computer vision input

---

## 🎥 Prototype Preview

[![Watch Prototype Video](assets/prototype_thumb.png)](https://your-prototype-video-link.com)

---

## 🛠 Technical Notes

- **Engine:** Unity
- **Language:** C#
- **Platform:** Mobile-ready
- **Tech:** OpenCV / ARKit / MediaPipe

---

## 📅 Next Steps

- [ ] Implement UI with score tracking
- [ ] Add animations & feedback cues
- [ ] Optimize camera performance for mobile
- [ ] Add difficulty scaling

---

## 📄 License

**Custom Demonstration License**  
Copyright (c) 2025 Ekmel Özalp

This project is provided **for demonstration purposes only**, specifically for showcasing  
development approach and coding style during job applications.

- Viewing and reading the code is allowed.
- Reproduction, modification, or redistribution is **not allowed** without written permission.

---

<p align="center">
🎯 Look anywhere... except where you’re told.  
</p>
