using UnityEngine;
using UnityEngine.UI;
using PoolMember = RenCSharp.Object_Pooling.PoolMember;
namespace RenCSharp
{
    [RequireComponent(typeof(RectTransform))]
    [ExecuteAlways]
    public class RatioToShader : MonoBehaviour
    {
        [SerializeField, Tooltip("Recalculate the width to height ratio in update.")] private bool updateRatioUpdate;
        [SerializeField] private RectTransform me;
        /// <summary>
        /// Y / X
        /// </summary>
        private float ratio;
        private Material mat;
       
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        private void OnEnable()
        {
            if(me == null) me = GetComponent<RectTransform>();
            if (mat == null)
            {
                Image img = me.GetComponent<Image>();
                if (TryGetComponent(out PoolMember pm) && pm.MyPool is Object_Pooling.SharePool<Material>)
                {
                    Object_Pooling.SharePool<Material> share = pm.MyPool as Object_Pooling.SharePool<Material>;
                    if (share.SharedElement == null) share.SharedElement = new Material(img.material);
                    mat = share.SharedElement;
                }
                else mat = new Material(img.material);
                img.material = mat;
            }
            ratio = me.rect.height / me.rect.width;
            mat.SetFloat("_Ratio", ratio);
        }

        public Material Type()
        {
            return null;
        }

        private void OnDestroy()
        {
            if (!TryGetComponent(out PoolMember pm)) DestroyImmediate(mat);
        }

        // Update is called once per frame
        void Update()
        {
            if (!updateRatioUpdate) return;
            ratio = me.rect.height / me.rect.width;
            mat.SetFloat("_Ratio", ratio);
        }
    }
}
