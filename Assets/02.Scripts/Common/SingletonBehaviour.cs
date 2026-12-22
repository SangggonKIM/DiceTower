using UnityEngine;

// 상속만 하면 씬에 하나만 남는 싱글톤이 되게 해 주는 공통 부모 클래스
public abstract class SingletonBehaviour<T> : MonoBehaviour where T : SingletonBehaviour<T>
{
    private static T _instance;
    public static T Instance => _instance;

    protected virtual void Awake()
    {
        // 이미 다른 인스턴스가 있으면 자신을 지운다
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject); // allow-instantiate
            return;
        }

        // 자신을 인스턴스로 등록한다
        _instance = (T)this;
    }

    protected virtual void OnDestroy()
    {
        // 등록된 인스턴스가 자신이면 비운다
        if (_instance == this)
        {
            _instance = null;
        }
    }
}