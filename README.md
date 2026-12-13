

\# 🏎️ AR Sports Racing



!\[Unity](https://img.shields.io/badge/Unity-6.5-black?logo=unity)

!\[C#](https://img.shields.io/badge/Language-C%23-purple)

!\[Platform](https://img.shields.io/badge/Platform-Mobile-blue)

!\[Status](https://img.shields.io/badge/Status-In%20Development-orange)



\## 📖 Giới thiệu dự án



AR Sports Racing là dự án game đua xe 3D cá nhân được phát triển bằng Unity và C#.



Dự án ban đầu sử dụng công nghệ thực tế tăng cường (AR), với định hướng chuyển đổi sang game đua xe 3D truyền thống trong các giai đoạn phát triển tiếp theo.



Mục tiêu của dự án là nâng cao kỹ năng lập trình gameplay, vật lý xe, thiết kế giao diện và quản lý hệ thống cuộc đua.





\## 📸 Hình ảnh gameplay



\### Toàn cảnh đường đua



!\[Overview](Screenshots/Overview.png)



\### Trải nghiệm gameplay



!\[Gameplay](Screenshots/Gameplay.png)



\### Hệ thống vật lý xe



!\[WheelCollider](Screenshots/WheelCollider.png)



\### Giao diện HUD



!\[HUD](Screenshots/HUD.png)



\## 🛠️ Công nghệ sử dụng



| Công nghệ | Mục đích |

|---|---|

| Unity 6.5 | Game Engine |

| C# | Lập trình gameplay |

| WheelCollider | Vật lý bánh xe |

| Rigidbody | Vật lý xe |

| Input System | Hệ thống điều khiển |

| TextMeshPro | Giao diện HUD |

| Vuforia | Công nghệ AR trong prototype ban đầu |

| Blender | Thiết kế mô hình 3D |

| Git \& GitHub | Quản lý phiên bản |



\## 🎮 Các chức năng đã thực hiện



\### Hệ thống điều khiển xe



\- Tăng tốc và phanh.

\- Điều khiển hướng di chuyển.

\- Vật lý xe sử dụng WheelCollider.

\- Đồng bộ mô hình bánh xe.

\- Camera theo dõi xe.



\### Hệ thống HUD



\- Hiển thị tốc độ xe.

\- Hiển thị vòng đua.

\- Hiển thị thời gian cuộc đua.



\### Hệ thống quản lý cuộc đua



\- Quản lý trạng thái cuộc đua.

\- Giai đoạn chuẩn bị và xuất phát.

\- Hệ thống Checkpoint.

\- Quản lý vòng đua.

\- Đồng bộ thời gian cuộc đua.



\### Hệ thống AR ban đầu



\- Nhận diện Image Target bằng Vuforia.

\- Hiển thị đường đua trong môi trường thực tế tăng cường.



\## 📂 Cấu trúc mã nguồn



```text

Assets/

├── Scripts/

│   ├── CameraTheoXe.cs

│   ├── Checkpoint.cs

│   ├── DieuKhienXe.cs

│   ├── DongBoBanhXe.cs

│   ├── DongBoMiniMap.cs

│   ├── HieuUngNut.cs

│   ├── KiemTraViPham.cs

│   ├── NutDieuKhien.cs

│   ├── QuanLyCheDoChoi.cs

│   ├── QuanLyCheckpoint.cs

│   ├── QuanLyHUD.cs

│   ├── QuanLyThoiGian.cs

│   ├── QuanLyVongDua.cs

│   └── QuanLyXuatPhat.cs

├── Scenes/

├── Mô hình/

├── Vật liệu/

├── Font Chữ/

└── Ảnh/

Packages/

ProjectSettings/

```



\## 🚀 Định hướng phát triển



\- \[x] Hệ thống vật lý xe.

\- \[x] Hệ thống điều khiển xe.

\- \[x] Camera theo dõi xe.

\- \[x] HUD tốc độ, vòng đua và thời gian.

\- \[x] Hệ thống Checkpoint.

\- \[x] Hệ thống xuất phát.

\- \[ ] Chuyển đổi sang game đua xe 3D truyền thống.

\- \[ ] Loại bỏ sự phụ thuộc vào Image Target.

\- \[ ] Phát triển AI đối thủ.

\- \[ ] Hệ thống xếp hạng.

\- \[ ] Hoàn thiện trải nghiệm gameplay.

\- \[ ] Tối ưu hiệu suất.



\## 📥 Hướng dẫn mở dự án



1\. Clone Repository về máy tính.

2\. Cài đặt Unity 6.5 (6000.5.1f1).

3\. Cài đặt Git LFS để tải đầy đủ tài nguyên.

4\. Bổ sung gói Vuforia Engine 11.4.4 vào thư mục Packages.

5\. Mở dự án bằng Unity Hub.

6\. Bổ sung cấu hình Vuforia và dữ liệu Image Target nếu sử dụng chức năng AR.



\### Lưu ý



Phiên bản hiện tại chưa thể chạy đầy đủ ngay sau khi clone do một số thành phần Vuforia không được phân phối trong Repository.



Các file License Key, dữ liệu Image Target, gói SDK Vuforia và thư mục Build đã được loại trừ khỏi Git.



\## 📜 Tài nguyên và giấy phép



\- Các mô hình xe và đường đua được xây dựng phục vụ dự án cá nhân.

\- Font Rajdhani sử dụng giấy phép SIL Open Font License.

\- Các thư viện và công nghệ bên thứ ba tuân theo giấy phép tương ứng.



\## 👨‍💻 Tác giả



\*\*VŨ NGỌC TRUNG KIÊN\*\*



\- Game Development Student — VTC Academy.

\- Định hướng: Unity Game Developer.

\- GitHub: \[SamuelKien1998](https://github.com/SamuelKien1998)



\---



Developed with Unity and C#.



