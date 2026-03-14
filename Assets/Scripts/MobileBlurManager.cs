using UnityEngine;

public class MobileBlurManager : MonoBehaviour
{
    [SerializeField] private Camera m_uiCamera;

    public RenderTexture CreateBlurredSnapshot()
    {
        int downSampleFactor = 8;
        int width = Screen.width / downSampleFactor;
        int height = Screen.height / downSampleFactor;

        RenderTexture rt = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32);
        rt.filterMode = FilterMode.Bilinear;

        RenderTexture tempTarget = m_uiCamera.targetTexture;
        m_uiCamera.targetTexture = rt;
        m_uiCamera.Render();
        m_uiCamera.targetTexture = tempTarget;

        return rt;
    }

    public void ReleaseSnapshot(RenderTexture rt)
    {
        if(rt != null)
        {
            RenderTexture.ReleaseTemporary(rt);
        }
    }
}
