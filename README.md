# VTC FSM

Máy trạng thái: `FSM` giữ các `FSMState`, mỗi state có các `FSMAction` với
`OnEnter` / `OnUpdate` / `OnFixUpdate` / `OnExit`. Chuyển state bằng transition theo event id.

## Cài đặt

Unity > **Window > Package Manager > + > Add package from git URL**:

```
https://github.com/vtcong2299/VTC_FSM.git
```

Không phụ thuộc package nào khác. Assembly runtime: `vtcong.fsm.runtime`.

## Cập nhật

Mỗi lần mở Unity Editor, package kiểm tra tất cả các package `com.vtcong.*` đang cài qua git URL.
Có bản mới hơn trên GitHub thì hiện hộp thoại: **Cập nhật**, **Để sau** hoặc **Bỏ qua bản này**.
Cài bằng git URL **không gắn tag** để nút Update của Package Manager lấy được bản mới.

## Dùng

```csharp
using Vtcong.FSM;

public class IdleAction : FSMAction
{
    public IdleAction(FSMState owner) : base(owner) { }
    public override void OnEnter() { }
}

var fsm = new FSM("Enemy");
var idle = fsm.AddState(0);
var chase = fsm.AddState(1);
new IdleAction(idle); // constructor của FSMAction tự thêm action vào state
idle.AddTransition(10, chase);
fsm.Start(0);

fsm.Update(Time.deltaTime);
fsm.SendEvent(10);
```

- Gọi `SendEvent`/`ChangeToState` trong `OnEnter` hoặc `OnExit` được xếp hàng, chạy sau khi lần
  chuyển hiện tại xong: mọi action của state mới đều nhận `OnEnter` trước.
- `GetCurrentState()` trả 0 khi chưa `Start`; dùng `HasCurrentState` nếu có state id 0.
- `Destroy()` gọi `OnDestroy` cho action ở mọi state.
