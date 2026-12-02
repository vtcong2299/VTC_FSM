using System.Collections.Generic;
using UnityEngine;

namespace Vtcong.FSM
{
	///<summary>
	/// Máy trạng thái: gồm các FSMState, mỗi state có các FSMAction và bảng chuyển state theo event id.
	///</summary>
	public class FSM
	{
		private const int MaxChainedTransitions = 32;

		private readonly string name;
		public FSMState currentState;
		public FSMState previousState;
		private readonly Dictionary<int, FSMState> stateMap;

		// đổi state yêu cầu trong lúc đang OnEnter/OnExit được xếp hàng, chạy sau khi lần chuyển hiện tại xong
		private readonly Queue<(int EventId, FSMState State)> pending = new Queue<(int, FSMState)>();
		private bool transitioning;

		public string Name => name;

		/// <summary>FSM đã Start và đang ở một state.</summary>
		public bool HasCurrentState => currentState != null;

		public FSM(string name)
		{
			this.name = name;
			stateMap = new Dictionary<int, FSMState>();
		}

		/// <summary>Thêm state. Id đã tồn tại thì cảnh báo và trả về state cũ.</summary>
		public FSMState AddState(int id)
		{
			if (stateMap.TryGetValue(id, out var existing))
			{
				Debug.LogWarning($"[FSM {name}] Đã có state {id}.");
				return existing;
			}

			var state = new FSMState(id, this);
			stateMap[id] = state;
			return state;
		}

		///<summary>Vào state đầu tiên.</summary>
		public void Start(int stateId)
		{
			if (!stateMap.TryGetValue(stateId, out var state))
			{
				Debug.LogError($"[FSM {name}] Không có state {stateId}.");
				return;
			}

			ChangeToState(state);
		}

		///<summary>
		/// Gọi OnExit của state hiện tại rồi OnEnter của state mới. Gọi trong lúc đang OnEnter/OnExit thì
		/// lần đổi state này được chạy ngay sau khi lần chuyển hiện tại xong.
		///</summary>
		public void ChangeToState(FSMState state)
		{
			if (state == null)
			{
				Debug.LogError($"[FSM {name}] ChangeToState(null).");
				return;
			}

			pending.Enqueue((0, state));
			if (!transitioning) RunPending();
		}

		///<summary>Chỉ gọi OnEnter của các action trong state, không đổi state hiện tại. Nên dùng ChangeToState.</summary>
		public void EnterState(FSMState state)
		{
			var actions = state.GetActions();
			for (var i = 0; i < actions.Count; i++) actions[i].OnEnter();
		}

		///<summary>Đổi state theo bảng chuyển của state hiện tại.</summary>
		public void SendEvent(int eventId)
		{
			if (transitioning)
			{
				pending.Enqueue((eventId, null));
				return;
			}

			if (currentState == null)
			{
				Debug.LogWarning($"[FSM {name}] SendEvent({eventId}) trước khi Start.");
				return;
			}

			var target = currentState.GetTransition(eventId);
			if (target == null)
			{
				Debug.LogWarning($"[FSM {name}] State {currentState.GetId()} không có chuyển state cho event {eventId}.");
				return;
			}

			ChangeToState(target);
		}

		///<summary>Gọi trong Update của MonoBehaviour.</summary>
		public void Update(float dt)
		{
			var state = currentState;
			if (state == null) return;

			var actions = state.GetActions();
			for (var i = 0; i < actions.Count && currentState == state; i++) actions[i].OnUpdate(dt);
		}

		///<summary>Gọi trong FixedUpdate của MonoBehaviour.</summary>
		public void FixUpdate(float dt)
		{
			var state = currentState;
			if (state == null) return;

			var actions = state.GetActions();
			for (var i = 0; i < actions.Count && currentState == state; i++) actions[i].OnFixUpdate(dt);
		}

		///<summary>Gọi OnDestroy của action ở mọi state.</summary>
		public void Destroy()
		{
			foreach (var state in stateMap.Values)
			{
				var actions = state.GetActions();
				for (var i = 0; i < actions.Count; i++) actions[i].OnDestroy();
			}
		}

		/// <summary>Id state hiện tại, 0 nếu chưa Start (dùng HasCurrentState để phân biệt với state id 0).</summary>
		public int GetCurrentState() => currentState == null ? 0 : currentState.GetId();

		/// <summary>Id state trước đó, 0 nếu chưa có.</summary>
		public int GetPreviousState() => previousState == null ? 0 : previousState.GetId();

		private void RunPending()
		{
			transitioning = true;
			try
			{
				var chained = 0;
				while (pending.Count > 0)
				{
					var (eventId, state) = pending.Dequeue();
					if (state == null)
					{
						state = currentState?.GetTransition(eventId);
						if (state == null)
						{
							Debug.LogWarning($"[FSM {name}] State {GetCurrentState()} không có chuyển state cho event {eventId}.");
							continue;
						}
					}

					if (++chained > MaxChainedTransitions)
					{
						Debug.LogError($"[FSM {name}] Hơn {MaxChainedTransitions} lần đổi state liên tiếp trong OnEnter/OnExit, có thể bị lặp vô hạn. Dừng ở state {GetCurrentState()}.");
						pending.Clear();
						break;
					}

					if (currentState != null)
					{
						var exitActions = currentState.GetActions();
						for (var i = 0; i < exitActions.Count; i++) exitActions[i].OnExit();
					}

					previousState = currentState;
					currentState = state;

					var enterActions = state.GetActions();
					for (var i = 0; i < enterActions.Count; i++) enterActions[i].OnEnter();
				}
			}
			catch
			{
				pending.Clear();
				throw;
			}
			finally
			{
				transitioning = false;
			}
		}
	}
}
