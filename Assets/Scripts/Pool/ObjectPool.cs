using System.Collections.Generic;
using UnityEngine;

public class ObjectPool<T> : MonoBehaviour where T : Component
{
    [SerializeField] private T prefab;

    private Queue<T> pool = new Queue<T>();

    public int poolSize = 20;


    protected virtual void Start()
    {
        Init(prefab, poolSize);
    }

    //初始化对象池
    protected void Init(T _prefab, int _poolSize = 20)
    {
        prefab = _prefab;
        poolSize = _poolSize;

        for (int i = 0; i < poolSize; i++)
        {
            T item = Instantiate(prefab, transform);
            item.gameObject.SetActive(false);
            pool.Enqueue(item);
        }
    }

    //取出对象
    public T Get()
    {
        if (pool.Count == 0)
        {
            T item = Instantiate(prefab, transform);
            item.gameObject.SetActive(false);
            pool.Enqueue(item);
        }

        T obj = pool.Dequeue();
        obj.gameObject.SetActive(true);

        return obj;
    }

    //回收对象
    public void Return(T obj)
    {
        if (obj == null) return;

        obj.gameObject.SetActive(false);
        pool.Enqueue(obj);
    }
}
