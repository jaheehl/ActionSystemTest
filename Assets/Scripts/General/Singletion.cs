using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 泛型单例，第一个Singleton 是基础单例，保持单场景只存在一个，第二个PersistentSingleton，保证切换场景时单例不被销毁
/// OnApplicationQuit   内部方法，代表退出游戏时，清空单例对象记录，并且删除对象
/// </summary>
public abstract class Singleton<T> : StaticInstance<T> where T : MonoBehaviour
{
    protected override void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        base.Awake();
    }
}
public abstract class StaticInstance<T> : MonoBehaviour where T : MonoBehaviour
{
    public static T Instance { get; private set; }
    protected virtual void Awake() => Instance = this as T;

    protected virtual void OnApplicationQuit() 
    {
        Instance = null;
        Destroy(gameObject);
    }
}