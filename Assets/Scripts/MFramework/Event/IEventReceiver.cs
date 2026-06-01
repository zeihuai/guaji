namespace MFramework.Event;

/// <summary>
/// 事件接收者接口
/// 想监听某个事件的类需要实现此接口
/// 例如：public class UIManager : MonoBehaviour, IEventReceiver<PlayerDiedEvent>
/// </summary>
/// <typeparam name="TEvent">要监听的事件类型，必须实现 IEvent</typeparam>
public interface IEventReceiver<TEvent> where TEvent : IEvent
{
  /// <summary>
  /// 当事件被发布时，EventBus 会调用此方法通知接收者
  /// </summary>
  void OnEvent(TEvent evt);
}
