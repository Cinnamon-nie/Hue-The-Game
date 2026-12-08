# Hue The Game

## Tổng quan về Game

**Hue The Game** là trò chơi giải đố logic theo lưới ô vuông 2D, nơi bạn điều khiển một khối lập phương có khả năng biến đổi sắc độ qua từng bước di chuyển. Nhiệm vụ của bạn là tìm ra lộ trình phối màu chính xác trên bàn cờ để mở khóa các chướng ngại vật và chạm tới ô đích với màu sắc trùng khớp yêu cầu.

Với thao tác điều hướng bốn hướng theo từng ô lưới, người chơi từng bước tương tác với các ô gạch màu, gương phản chiếu, cọ vẽ và cổng dịch chuyển. Câu đố nằm ở quy luật biến đổi của **Vòng tròn màu RYB**: mỗi lần bước qua một ô màu, sắc độ hiện tại của nhân vật sẽ hòa trộn hoặc đảo ngược sang một màu mới. Số bước đi bị giới hạn khiến việc tính toán thứ tự đi qua từng ô trở thành chìa khóa của lời giải.

Repository này là mã nguồn dự án **Hue The Game**, được phát triển bằng **Unity** và **C#** với đồ họa **2D Pixel Art** tối giản, gồm 50 màn chơi được thiết kế thủ công.

| Đặc điểm | Nội dung |
| :--- | :--- |
| **Thể loại** | Puzzle · Logic · Giải đố theo lưới (Grid-based) |
| **Hình thức** | Game 2D Pixel Art, chơi theo từng màn (35 màn chơi) |
| **Tương tác chính** | Điều hướng D-Pad 4 hướng theo ô lưới, thu phóng và kéo quan sát bản đồ |
| **Thử thách** | Đạt đúng màu sắc của ô đích trong giới hạn số bước đi cho phép |

---

## Một màn chơi diễn ra như thế nào?

Bạn bắt đầu bằng việc quan sát toàn bộ bố cục bàn cờ: nhân vật đang mang màu gì, ô đích yêu cầu màu nào, các ô gạch màu nằm ở đâu và giới hạn bước đi là bao nhiêu. Từ đó, bạn hoạch định lộ trình phối màu qua từng ô chức năng để mở đường về đích.

Vòng chơi gồm năm bước:
1. **Quan sát mục tiêu:** Kiểm tra màu sắc yêu cầu của ô đích (`Goal`) và quy luật vòng tròn màu đang áp dụng.
2. **Đọc trước nước đi:** Quan sát bóng dự đoán (`TilePreviewer`) trên các ô lân cận để biết sắc độ sau khi phối màu.
3. **Di chuyển theo lưới:** Nhấn hoặc giữ phím điều hướng D-Pad để đi từng bước, tiêu tốn 1 lượt cho mỗi bước hợp lệ.
4. **Biến đổi & Mở đường:** Tương tác với gạch màu, gương, cọ vẽ hoặc dùng màu hiện tại để mở ổ khóa và đi qua cửa màu.
5. **Hoàn thành màn chơi:** Chạm vào ô đích với màu sắc trùng khớp trước khi số bước đi giảm về `0`.

---

## Không gian giải đố

### Bàn cờ & Hệ thống ô chức năng
Bàn cờ được cấu tạo từ lưới các ô vuông (`Grid Size = 1.0`), trong đó mỗi loại ô đảm nhận một vai trò riêng trong câu đố:

| Loại ô | Vai trò trong câu đố |
| :--- | :--- |
| **Nền không màu — Colorless Platform** | Ô di chuyển cơ bản, không làm thay đổi màu sắc hiện tại của nhân vật. |
| **Ô màu — Colored Platform** | Hòa trộn màu của ô với màu hiện tại của nhân vật. Sau khi bước qua, ô mất màu và trở thành nền thường. |
| **Gạch nhiều lớp — Layered Platform** | Chứa nhiều tầng màu xếp chồng; mỗi lần bước qua sẽ phối với màu ở lớp trên cùng và bóc tách lớp đó. |
| **Gương — Mirror** | Đảo ngược màu hiện tại của nhân vật sang màu đối diện trên vòng tròn màu (không áp dụng khi nhân vật không màu). |
| **Cọ vẽ — Paint Brush** | Nếu cọ chưa có màu, nó sẽ hút lấy màu trên người nhân vật (biến nhân vật thành `Colorless`). Nếu cọ đã có màu, nó sẽ phối màu với nhân vật. |
| **Khiên sơn — Paint Shield** | Bảo vệ nhân vật khỏi bị đổi màu trong một lần bước lên ô phối màu tiếp theo. |
| **Ổ khóa — Lock** | Chướng ngại vật chặn đường; chỉ mở khóa và biến mất khi nhân vật mang đúng màu của ổ khóa. |
| **Cửa màu — Colored Door** | Chỉ cho phép nhân vật đi xuyên qua khi đang mang màu trùng khớp với màu của cửa. |
| **Cổng dịch chuyển — Portal** | Đưa nhân vật dịch chuyển tức thì sang cổng cùng màu còn lại nếu nhân vật mang đúng màu cổng. |
| **Ô đích — Goal** | Điểm kết thúc màn chơi; nhân vật chỉ có thể bước vào khi đạt đúng màu yêu cầu của đích. |

---

## Quy luật phối màu hoạt động ra sao?

### Vòng tròn màu RYB 3 cấp độ
Hệ thống phối màu của game được xây dựng dựa trên mô hình **Vòng tròn màu RYB** (Đỏ – Vàng – Xanh dương), mở rộng dần độ phức tạp qua 3 cấp độ:

| Cấp độ vòng màu | Số lượng màu | Thành phần sắc độ |
| :--- | :--- | :--- |
| **Cấp 1 (3 màu)** | 3 màu cơ bản | Red, Yellow, Blue |
| **Cấp 2 (6 màu)** | 6 màu bậc 1 & bậc 2 | Red, Purple, Blue, Green, Yellow, Orange |
| **Cấp 3 (12 màu)** | 12 màu đầy đủ | Bổ sung 6 màu bậc 3 (PurpleRed, BluePurple, GreenBlue, YellowGreen, OrangeYellow, RedOrange) |

### Nguyên tắc hòa trộn & Triệt tiêu màu
Khi nhân vật mang màu **A** bước vào ô mang màu **B** trên vòng tròn gồm **N** màu, kết quả được tính theo khoảng cách ngắn nhất **D** giữa hai màu trên vòng tròn:

| Trường hợp | Điều kiện | Kết quả màu mới |
| :--- | :--- | :--- |
| **Vào/ra trạng thái không màu** | Một trong hai bên là `Colorless` | Nhận nguyên vẹn màu của bên còn lại |
| **Trùng màu hoặc liền kề** | $D = 0$ hoặc $D = 1$ | Giữ nguyên màu (nếu trùng) hoặc chuyển sang màu đích **B** (nếu liền kề) |
| **Cách nhau một khoảng chẵn** | $D > 1$ và $D$ chẵn | Hòa trộn thành màu nằm chính giữa **A** và **B** trên cung ngắn nhất |
| **Cách nhau một khoảng lẻ** | $D > 1$ và $D$ lẻ | Không thể hòa trộn — bị chặn bước đi và hiện cảnh báo |
| **Màu đối đỉnh (Tương phản)** | $N$ chẵn và $D = N / 2$ | Hai màu đối nghịch triệt tiêu lẫn nhau, nhân vật trở về trạng thái **`Colorless`** |

### Một ví dụ về quyết định lộ trình
Giả sử ô đích yêu cầu màu **Xanh lá (Green)** ở vòng màu Cấp 2, nhưng trên bản đồ chỉ có ô **Vàng (Yellow)**, ô **Xanh dương (Blue)** và một **Cửa màu Đỏ (Red Door)** chắn ngang đường.

Nếu vội vàng phối Vàng và Xanh dương thành Xanh lá ngay từ đầu, bạn sẽ không thể đi qua Cửa màu Đỏ. Thay vào đó, bạn cần tận dụng **Cọ vẽ trống (Paint Brush)** để cất tạm màu sắc sau khi qua cửa, hoặc dùng **Khiên sơn (Paint Shield)** để đi xuyên qua một ô màu bất lợi trên đường mà không làm hỏng sắc độ đã phối chuẩn.

---

## Dự đoán nước đi, Di chuyển và Lượt đi

### Bóng dự đoán (`TilePreviewer`)
Trước khi bạn quyết định bước đi, hệ thống tự động quét 2 ô theo bốn hướng xung quanh nhân vật và hiển thị chỉ báo trực quan ngay phía trên các ô có thể tương tác:
* **Bóng nhân vật nhuộm màu:** Cho biết chính xác sắc độ bạn sẽ nhận được nếu bước vào ô đó.
* **Dấu chéo cảnh báo:** Báo hiệu nước đi không hợp lệ (hai màu không thể hòa trộn hoặc nhân vật đang `Colorless` khi định bước vào Gương).

### Chi phí bước đi
| Thao tác | Chi phí |
| :--- | :--- |
| Bước sang một ô hợp lệ lân cận | **1 lượt** |
| Dịch chuyển qua cặp cổng màu (tính chung với bước vào cổng) | **1 lượt** |
| Va vào khoảng trống, ổ khóa, cửa sai màu hoặc ô không thể phối màu | **0 lượt** (bị chặn lại và phát cảnh báo) |

---

## Khi nào thắng hoặc thua?

* **Chiến thắng:** Bạn bước vào ô đích (`Goal`) với màu sắc trùng khớp hoàn toàn với màu của đích. Nước đi cuối cùng vẫn mang lại chiến thắng nếu chạm đích đúng màu khi số lượt vừa giảm về `0`. Hoàn thành màn chơi giúp bạn mở khóa màn kế tiếp và nhận thưởng **Prism** (kèm thưởng thêm nếu còn dư trên 5 bước).
* **Thất bại:** Số bước đi (`Steps`) giảm về `0` khi nhân vật chưa thể bước vào ô đích. Bạn có thể chơi lại ngay lập tức để thử một thứ tự phối màu khác.

---

## Booster: thêm lựa chọn khi gặp khó

Trò chơi cung cấp hai vật phẩm bổ trợ được mở khóa dần theo tiến trình và có thể mua thêm trong **Shop** bằng **Prism**:

### Undo — Hoàn tác nước đi *(Mở khóa tại Level 8)*
Khôi phục toàn bộ trạng thái trước bước đi gần nhất trong lịch sử và hoàn lại **1 lượt**. Thao tác Undo không chỉ đưa nhân vật về vị trí và màu sắc cũ, mà còn phục hồi trạng thái Khiên sơn và khôi phục lại các ô màu, ổ khóa, lớp gạch hoặc cọ vẽ vừa bị tiêu hao ở nước đi đó.

### Steps — Bổ sung 10 bước đi *(Mở khóa tại Level 17)*
Cộng thêm **10 lượt di chuyển** cho màn chơi hiện tại. Đây là lựa chọn hữu ích khi bạn đã nhìn ra chuỗi phối màu chính xác nhưng thiếu hụt số bước để hoàn thành lộ trình về đích.

---

## Tiến trình và trải nghiệm

* **Hệ thống kinh tế & Lưu trữ:** Toàn bộ số màn đã mở khóa (`UnlockedLevel`), lượng `Prism` tích lũy và số lượng `Undo` / `Steps` đều được lưu tự động giữa các phiên chơi thông qua `PlayerPrefs`.
* **Phản hồi thị giác & Âm thanh:** Màu nền của cả màn chơi chuyển sắc êm dịu theo màu hiện tại của nhân vật (`BackgroundColorChanger`), kết hợp mây trôi, sao lấp lánh, hoạt ảnh nảy khi phối màu và hệ thống âm thanh `AudioManager` với danh sách nhạc nền ngẫu nhiên cùng tùy chỉnh âm lượng độc lập cho **Master**, **Music** và **SFX**.

---
