using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace RenCSharp
{
    /// <summary>
    /// class for mass-spawned objects that you don't need to keep specific track of.
    /// </summary>
    public static class Object_Pooling
    {
        private static Dictionary<GameObject, Pool> _thePools = new();

        public static GameObject Spawn(GameObject obj, Vector3 position, Quaternion rotation)
        {
            _thePools ??= new();

            if (_thePools.ContainsKey(obj) == false)
            {
                _thePools.Add(obj, new Pool(obj));
            }

            return _thePools[obj].Spawn(position, rotation);
        }

        public static GameObject Spawn<T>(GameObject obj, Vector3 position, Quaternion rotation) where T : class
        {
            _thePools ??= new();
            if (!_thePools.ContainsKey(obj))
            {
                _thePools.Add(obj, new SharePool<T>(obj));
            }
            return _thePools[obj].Spawn(position, rotation);
        }

        public static T SpawnComponent<T>(GameObject obj, Vector3 position, Quaternion rotation) where T : Component
        {
            _thePools ??= new Dictionary<GameObject, Pool>();

            if (_thePools.ContainsKey(obj) == false)
            {
                _thePools.Add(obj, new Pool(obj));
            }

            return _thePools[obj].Spawn(position, rotation).GetComponent<T>();
        }

        public static T SpawnComponent<T, U>(GameObject obj, Vector3 position, Quaternion rotation) where T : Component where U : class
        {
            _thePools ??= new();

            if (!_thePools.ContainsKey(obj))
            {
                _thePools.Add(obj, new SharePool<U>(obj));
            }

            return _thePools[obj].Spawn(position, rotation).GetComponent<T>();
        }

        public static IEnumerator DespawnOverTime(GameObject obj, float timeToDespawn, bool b = false)
        {
            float t = 0;
            while (obj != null && t <= timeToDespawn && obj.activeInHierarchy)
            {
                t += Time.deltaTime;
                yield return null;
            }

            if (obj != null && obj.activeInHierarchy) Despawn(obj, b);
        }

        public static async Awaitable DespawnOverTimeAsync(GameObject obj, float timeToDespawn, bool b = false)
        {
            float t = 0;
            while(obj != null && t <= timeToDespawn && obj.activeInHierarchy)
            {
                t += Time.deltaTime;
                await Awaitable.NextFrameAsync();
            }
            if (obj != null && obj.activeInHierarchy) Despawn(obj, b);
        }

        public static void Despawn(GameObject obj, bool b = false)
        {
            if (obj.TryGetComponent(out IRemovableObject id)) //?
            {
                id?.OnRemove(b); 
            }
            
            if(obj.TryGetComponent(out PoolMember pm))
            {
                pm.MyPool.Despawn(obj);
            }
            else
            {
                GameObject.Destroy(obj);
            }
        }

        public static void DeletePool(GameObject obj)
        {
            if (!_thePools.ContainsKey(obj)) return;
            _thePools[obj].DeleteAll();
            _thePools.Remove(obj);
        }

        public static void ClearAllPools()
        {
            foreach(KeyValuePair<GameObject, Pool> kvp in _thePools)
            {
                kvp.Value.DeleteAll();
            }
            _thePools.Clear();
        }

        public class Pool
        {
            protected readonly GameObject _prefab;
            protected readonly Stack<GameObject> _inactiveObjects;
            protected int _count = 0;

            public Pool(GameObject prefab)
            {
                _prefab = prefab;
                _inactiveObjects = new Stack<GameObject>();
            }

            public virtual GameObject Spawn(Vector3 position, Quaternion rotation)
            {
                GameObject obj;

                if (_inactiveObjects.Count == 0)
                {
                    obj = GameObject.Instantiate(_prefab, position, rotation);
                    obj.name = _prefab.name + "_" + _count;
                    obj.AddComponent<PoolMember>().MyPool = this;
                    _count++;
                }
                else
                {
                    obj = _inactiveObjects.Pop();
                }

                if (obj == null)
                {
                    return Spawn(position, rotation);
                }

                obj.SetActive(true);
                obj.transform.SetPositionAndRotation(position, rotation);

                return obj;
            }

            public void Despawn(GameObject obj)
            {
                obj.SetActive(false);
                _inactiveObjects.Push(obj);
            }

            public virtual void DeleteAll()
            {
                for (int i = _inactiveObjects.Count - 1; i >= 0; i--)
                {
                    GameObject.DestroyImmediate(_inactiveObjects.Pop());
                }
            }
        }

        public class SharePool<T> : Pool where T : class
        {
            protected T _sharedElement;
            public T SharedElement { get { return _sharedElement; } set { _sharedElement = value; } }
            public SharePool(GameObject prefab) : base(prefab)
            {
                Debug.Log("Created new shared pool");
            }

            public SharePool(GameObject prefab, T sharedElement) : base(prefab)
            {
                _sharedElement = sharedElement;
            }

            public override void DeleteAll()
            {
                base.DeleteAll();
                _sharedElement = null;
            }
        }
        public class PoolMember : MonoBehaviour
        {
            private Pool _myPoo;
            public Pool MyPool { get { return _myPoo; } set { _myPoo = value; } }
        }
    }
    
}
