using MFramework.Event;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 输入系统控制器类，采用单例模式实现
/// 负责管理和处理游戏中的各种输入操作
/// </summary>
public class InputSystemController
    : Singleton<InputSystemController>,
        IEventReceiver<GameModeChangedEvent>
{
    private CharacterInputActions _inputActions;

    public CharacterInputActions InputActions => _inputActions;

    private ActiveMap _activeMap = ActiveMap.None;

    private bool _isInitialized = false;

    protected override void Awake()
    {
        base.Awake();
        _inputActions ??= new CharacterInputActions();
    }

    void OnEnable()
    {
        EventBus.Subscribe<GameModeChangedEvent>(this);
        _inputActions.Player.Enable();
    }

    void OnDisable()
    {
        EventBus.Unsubscribe<GameModeChangedEvent>(this);
        _inputActions.Player.Disable();
    }

    void OnDestroy()
    {
        _inputActions.Dispose();
    }

    public Vector2 GetMovementInput()
    {
        return _inputActions.Player.Move.ReadValue<Vector2>();
    }

    public bool GetPlayerConfirmPressed()
    {
        return _inputActions.Player.Confirm.WasPressedThisFrame();
    }

    public bool GetAttackPressed()
    {
        return _inputActions.Player.Attack.WasPressedThisFrame();
    }

    #region 事件实现

    public void OnEvent(GameModeChangedEvent evt)
    {
        Debug.Log(evt.newMode.ToString());
    }

    #endregion
}
