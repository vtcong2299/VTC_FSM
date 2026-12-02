# Changelog

Tất cả thay đổi đáng chú ý của VTC FSM được ghi ở đây.
Định dạng theo [Keep a Changelog](https://keepachangelog.com/vi/1.1.0/),
đánh số theo [Semantic Versioning](https://semver.org/lang/vi/).

## [1.1.0] - 2026-12-02

### Added
- `HasCurrentState`: phân biệt "chưa Start" với state id 0.

### Changed
- Đổi state trong `OnEnter`/`OnExit` được xếp hàng và chạy sau khi lần chuyển hiện tại xong. Mọi action
  của state mới đều nhận `OnEnter` trước khi chuyển tiếp, `OnExit` chỉ gọi cho state đã vào. Hơn 32 lần
  chuyển liên tiếp thì dừng và báo lỗi để tránh lặp vô hạn.
- `Destroy()` gọi `OnDestroy` cho action ở mọi state, không chỉ state hiện tại.
- `AddState` với id đã có trả về state cũ kèm cảnh báo thay vì null.
- `FSMState.AddAction` gọi lại với action đã có thì bỏ qua, không cảnh báo (constructor của
  `FSMAction` đã tự thêm).

### Fixed
- `SendEvent` trước `Start` ném `NullReferenceException`. Giờ chỉ cảnh báo.

## [1.0.1] - 2026-12-02

### Fixed
- Bộ tự cập nhật lấy git URL từ chính package đã cài thay cho danh sách ghi cứng, nên nhận ra mọi
  package `com.vtcong.*` cài qua GitHub, kể cả package mới như VTC UI.

## [1.0.0] - 2026-12-02

### Added
- Tách từ VTC Core 1.1.1 thành package riêng. Namespace, tên class và GUID của script giữ nguyên.
