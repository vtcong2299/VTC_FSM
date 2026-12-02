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
idle.AddAction(new IdleAction(idle));
idle.AddTransition(10, chase);
fsm.Start(0);

fsm.Update(Time.deltaTime);
fsm.SendEvent(10);
```
