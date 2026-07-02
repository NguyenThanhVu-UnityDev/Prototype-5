# Prototype 5

Một bản prototype trò chơi chém hoa quả 3D (slice game) tập trung vào xây dựng Giao diện Người dùng (User Interface - UI), được hoàn thành trong lộ trình Junior Programmer Pathway của Unity.

Dự án này tập trung vào việc thiết kế giao diện UI động bao gồm tính toán điểm số hiển thị, nút cài đặt độ khó khi khởi động game, các menu tạm dừng, và màn hình kết thúc game kết hợp xử lý các tương tác chuột trực tiếp trên không gian 3D.

## Demo Gameplay
![Demo Gameplay](Screenshots/DemoGameplay.gif)

## Những Điều Tôi Đã Học Được

### [Lesson 5.1 - Create a UI and Buttons](https://learn.unity.com/pathway/junior-programmer/unit/user-interface/tutorial/lesson-5-1-create-a-ui-and-buttons?version=6.0)

**Tính năng mới**

- Khởi tạo dự án, thiết lập Canvas hiển thị và nhập các tài nguyên starter package.
- Thiết lập hệ thống chữ hiển thị điểm số trên màn hình bằng TextMesh Pro.
- Xây dựng màn hình kết thúc game (Game Over) hiển thị nút khởi động lại (Restart) cho phép tải lại scene hiện tại khi nhấp vào.

**Khái niệm & kỹ năng mới**

- **Canvas & TextMesh Pro:** Cách cấu hình và định vị các thành phần văn bản chất lượng cao trong không gian UI của Canvas.
- **Sự kiện Nút bấm (Button onClick Events):** Đăng ký các hàm sự kiện như tải lại scene thông qua `SceneManager.LoadScene` trực tiếp trong component UI Button.
- **Tách biệt hiển thị:** Điều khiển bật/tắt (active/inactive) các panel giao diện bằng cách thay đổi thuộc tính hiển thị của GameObject cha chứa chúng.

### [Lesson 5.2 - Click on Objects](https://learn.unity.com/pathway/junior-programmer/unit/user-interface/tutorial/5-2-detect-mouse-clicks-on-objects?version=6.0)

**Tính năng mới**

- Triển khai cơ chế chém/phá hủy các vật thể (trái cây) bằng cách nhấp chuột trực tiếp lên chúng trong không gian 3D.
- Tạo ra các hiệu ứng hạt (particle burst) phát nổ tại vị trí trái cây bị phá hủy.
- Trừ điểm số của người chơi nếu để các quả trái cây tốt rơi xuống vượt biên dưới màn hình mà không kịp chém.

**Khái niệm & kỹ năng mới**

- **Bắt tương tác chuột (Mouse Interactions):** Sử dụng phương thức tích hợp sẵn `OnMouseDown` của Unity trên các đối tượng có Collider để phát hiện lượt click của người dùng.
- **Vật lý va chạm cảm biến (Sensor Triggers):** Thiết lập một vùng cảm biến (Trigger) ở biên dưới đấu trường để nhận dạng các quả bị bỏ lỡ và gọi hàm xử lý tương ứng.

### [Lesson 5.3 - Keep Score](https://learn.unity.com/pathway/junior-programmer/unit/user-interface/tutorial/5-3-keep-score?version=6.0)

**Tính năng mới**

- Xây dựng lớp GameManager chịu trách nhiệm quản lý điểm số hiện tại của người chơi.
- Đồng bộ hóa dữ liệu điểm số thực tế với chuỗi ký tự hiển thị trên màn hình UI mỗi khi có vật thể bị chém hoặc bỏ lỡ.
- Đổi trạng thái biến boolean để chặn mọi tương tác sinh vật thể và click chuột sau khi trò chơi kết thúc.

**Khái niệm & kỹ năng mới**

- **Giao tiếp dữ liệu tập trung (Centralized State):** Thiết lập GameManager làm bộ điều phối trung tâm để lưu trữ điểm số và trạng thái vòng đời của game.
- **Định dạng văn bản động:** Nối chuỗi văn bản điểm số một cách chính xác mỗi khi dữ liệu thay đổi.

### [Lesson 5.4 - Game Difficulty](https://learn.unity.com/pathway/junior-programmer/unit/user-interface/tutorial/lesson-5-4-introduce-difficulty-settings?version=6.0)

**Tính năng mới**

- Thiết lập màn hình khởi động (Start Screen) hiển thị các nút chọn độ khó: Dễ (Easy), Trung bình (Medium), Khó (Hard).
- Nhấp chọn độ khó sẽ bắt đầu sinh các vật thể với tốc độ tương ứng (độ khó càng cao, vật thể sinh ra càng nhanh).

**Khái niệm & kỹ năng mới**

- **Ủy thác sự kiện (Event Delegation via Code):** Đăng ký sự kiện click chuột bằng code thông qua `Button.onClick.AddListener` thay vì kéo thả thủ công trong Editor.
- **Tham số hóa tốc độ (Parameterization):** Truyền các hệ số tỉ lệ tốc độ từ nút bấm độ khó vào Spawn Manager để điều chỉnh thời gian trễ giữa các lượt sinh.
