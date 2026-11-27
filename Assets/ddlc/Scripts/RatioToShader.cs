using RenCSharp;
using UnityEngine;
using UnityEngine.UI;
[RequireComponent(typeof(RectTransform))]
[ExecuteAlways]
public class RatioToShader : MonoBehaviour, IFirstSpawn
{
    [SerializeField, Tooltip("Recalculate the width to height ratio in update.")] private bool updateRatioUpdate;
    /// <summary>
    /// Y / X
    /// </summary>
    private float ratio;
    private Material mat;
    private RectTransform me;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnSpawn()
    {
        me = GetComponent<RectTransform>();
        if (mat == null)
        {
            Image img = GetComponent<Image>();
            mat = new Material(img.material);
            img.material = mat;
        }
        ratio = me.rect.height / me.rect.width;
        mat.SetFloat("_Ratio", ratio);
    }

    private void OnDestroy()
    {
        DestroyImmediate(mat);
    }

    // Update is called once per frame
    void Update()
    {
        if (!updateRatioUpdate) return;
        ratio = me.rect.height / me.rect.width;
        mat.SetFloat("_Ratio", ratio);
    }
}
