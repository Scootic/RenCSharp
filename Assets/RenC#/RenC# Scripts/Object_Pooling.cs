using System.Collections;
using System.Collections.Generic;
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
            _thePools ??= new Dictionary<GameObject, Pool>();

            if (_thePools.ContainsKey(obj) == false)
            {
                if(!obj.TryGetComponent(out IFirstSpawn ifs))_thePools.Add(obj, new Pool(obj));
                //else _thePools.Add(obj, new SharePool<Rigidbody>(obj))
            }

            return _thePools[obj].Spawn(position, rotation);
        }

        public static T Spawn<T>(GameObject obj, Vector3 position, Quaternion rotation) where T : Component
        {
            _thePools ??= new Dictionary<GameObject, Pool>();

            if (_thePools.ContainsKey(obj) == false)
            {
                _thePools.Add(obj, new Pool(obj));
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

        private class Pool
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
        }

        //private class SharePool<T> : Pool where T : class
        //{

        //}

        private class PoolMember : MonoBehaviour
        {
            private Pool _myPoo;
            public Pool MyPool { get { return _myPoo; } set { _myPoo = value; } }
        }
    }
}
