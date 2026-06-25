using UnityEngine;

public class DissolveDriver : MonoBehaviour
{
    public Renderer targetRenderer;
    public string propertyname = "_Disolve_Amount";

    private int propertyId;

    public float duration = 1.5f;
    public bool pingPong = false;

    private float elapsed;

    private MaterialPropertyBlock block;


    private void Awake()
    {
        propertyId = Shader.PropertyToID(propertyname);
        block = new();
    }

    // Update is called once per frame
    void Update()
    {
        elapsed += Time.deltaTime;
        float amount = pingPong ? Mathf.PingPong(elapsed / duration, 1f) : Mathf.Clamp01(elapsed / duration);
        targetRenderer.GetPropertyBlock(block);
        block.SetFloat(propertyId, amount);
        targetRenderer.SetPropertyBlock(block);
    }
}