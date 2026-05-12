---

## 🎮 GETTING STARTED

1.  **Clone the repo**:
    ```bash
    git clone [https://github.com/StephenSouth13/AR_Invincible.git](https://github.com/StephenSouth13/AR_Invincible.git)
    ```
2.  **Open in Unity 6**: Đảm bảo ông đã cài đặt các gói **Android/iOS Build Support** và **AR Foundation**.
3.  **Setup Renderer**: Kiểm tra `PC_Renderer` và `Mobile_Renderer` để đảm bảo `AR Background Renderer Feature` đã được bật để hiển thị camera thực tế.
4.  **Build & Run**: Deploy lên thiết bị hỗ trợ AR và bắt đầu cuộc xâm chiếm của Viltrumite.

---

## 📜 LICENSE & DISCLAIMER

Dự án này là một tác phẩm **Fan Art / Phi thương mại** dựa trên tài sản trí tuệ của **Skybound Entertainment**.

*   **Property**: INVINCIBLE
*   **Status**: Chỉ dành cho mục đích Cá nhân/Giáo dục.
*   Chi tiết xem tại `logo.png` cho Giấy chứng nhận bản quyền Fan Art chính thức.

---

## 👨‍💻 ABOUT THE AUTHOR

**Stephen South (Quách Thành Long)**

*   **Role**: Full-stack Developer | System Architect | AI Engineer.
*   **Website**: [quachthanhlong.com](https://quachthanhlong.com)
*   **Interests**: SaaS Multi-tenant, AR/VR, và Marathon Running.Đây là bản `README.md` được thiết kế lại cực kỳ xịn sò, tối ưu hóa hiển thị hình ảnh và cấu trúc chuẩn Pro cho GitHub của ông. Tôi đã tích hợp các đường dẫn ảnh vào đúng vị trí để người xem nhìn vào là thấy ngay độ "khủng" của project.

---

# 🦸‍♂️ INVINCIBLE: THE GAME (AR EXPERIENCE) 💥

<p align="center">
  <img src="images/logo.png" alt="Invincible Logo" width="600">
</p>

[![Unity Version](https://img.shields.io/badge/Unity-6_LTS-black.svg?style=flat&logo=unity)](https://unity.com/)
[![License](https://img.shields.io/badge/License-Non--Commercial-orange.svg)](logo.png)
[![Developer](https://img.shields.io/badge/Developer-Stephen_South-blue.svg)](https://quachthanhlong.com)

**"Think, Mark! Think!"** – Tại sao phải xem phim khi ông có thể mang cuộc chiến của các Viltrumite vào ngay phòng khách nhà mình?

Đây là dự án **Augmented Reality (AR) Experience** mã nguồn mở được build trên nền tảng **Unity 6**. Project tập trung vào việc tối ưu hóa hiệu năng render nhân vật chất lượng cao trong môi trường thực tế tăng cường.

---

## 📸 PREVIEW

### 🖥️ HomeScreen Selection
Giao diện chọn nhân vật trực quan với hiệu ứng Snap Scrolling mượt mà.
<p align="center">
  <img src="images/homescreen.png" alt="HomeScreen" width="700">
</p>

### 🎭 Playable Characters
Dàn nhân vật huyền thoại được tối ưu hóa cho AR:
<p align="center">
  <img src="images/markgrayson.png" width="250" alt="Mark Grayson">
  <img src="images/conquest.png" width="250" alt="Conquest">
  <img src="images/immortal.png" width="250" alt="Immortal">
</p>

---

## 🚀 CORE FEATURES

*   **Advanced AR Integration**: Sử dụng **AR Foundation** để ánh xạ chính xác các Viltrumite vào không gian vật lý thực tế.
*   **Multi-tenant Character System**: Kiến trúc xử lý dữ liệu dựa trên ScriptableObjects, cho phép quản lý và persist dữ liệu nhân vật xuyên suốt các Scene.
*   **Interactive Mechanics**: Hệ thống **Input System** tùy chỉnh cho phép xoay nhân vật 360° và kích hoạt các đòn đánh đặc trưng (Trigger-based Animation) bằng tương tác chạm.
*   **High-Fidelity Graphics**: Tối ưu hóa trên **Universal Render Pipeline (URP)** của Unity 6, đảm bảo hình ảnh sắc nét nhưng vẫn duy trì 60 FPS trên thiết bị di động.
*   **Navigation Flow**: Luồng trải nghiệm hoàn chỉnh từ Home -> Selection -> AR Planet -> Back Navigation.

---

## 🛠 TECH STACK

*   **Engine**: Unity 6 (6000.3.12f1 LTS).
*   **Render Pipeline**: Universal Render Pipeline (URP).
*   **AR Tech**: AR Foundation (ARCore/ARKit).
*   **Programming**: C# (Advanced Task/Event-based logic).
*   **Dev Stack**: Next.js, Tailwind CSS, TypeScript, Supabase (Cho các tính năng mở rộng Cloud).

---

## 📂 PROJECT STRUCTURE
```text
Assets/
├── Scripts/            # Clean architecture (Manager, Switcher, Rotation, Navigation)
├── Models/             # Optimized 3D assets for Invincible, Immortal, and Conquest
├── Animation/          # Animator Controllers with Trigger-based Transitions
├── Settings/           # Pre-configured PC & Mobile Renderers (AR Background Features)
└── Scenes/             # HomeScreen (Selection) & Planet (AR Gameplay)
🎮 GETTING STARTED
Clone the repo:

Bash
git clone [https://github.com/StephenSouth13/AR_Invincible.git](https://github.com/StephenSouth13/AR_Invincible.git)
Open in Unity 6: Đảm bảo ông đã cài đặt các gói Android/iOS Build Support và AR Foundation.

Setup Renderer: Kiểm tra PC_Renderer và Mobile_Renderer để đảm bảo AR Background Renderer Feature đã được bật để hiển thị camera thực tế.

Build & Run: Deploy lên thiết bị hỗ trợ AR và bắt đầu cuộc xâm chiếm của Viltrumite.

📜 LICENSE & DISCLAIMER
Dự án này là một tác phẩm Fan Art / Phi thương mại dựa trên tài sản trí tuệ của Skybound Entertainment.

Property: INVINCIBLE

Status: Chỉ dành cho mục đích Cá nhân/Giáo dục.

Chi tiết xem tại logo.png cho Giấy chứng nhận bản quyền Fan Art chính thức.

👨‍💻 ABOUT THE AUTHOR
Stephen South (Quách Thành Long)

Role: Full-stack Developer | System Architect | AI Engineer.

Website: quachthanhlong.com

Interests: SaaS Multi-tenant, AR/VR, và Marathon Running.