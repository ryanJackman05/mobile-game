using UnityEngine;

// Scrolls textures for "stationary" world elements
public class ScrollWithWorld : MonoBehaviour
{
    [SerializeField] Material material;
    Renderer _renderer;

    private Vector2 scrollMult;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _renderer  = GetComponent<Renderer>();
        _renderer.material = Instantiate(material);
        scrollMult = Vector2.up / _renderer.material.mainTextureScale.y;
    }

    // Swap the texture set (biome switch) without a jump: the scroll offset carries over.
    public void SetMaterial(Material next)
    {
        if (next == null || next == material || _renderer == null) return;
        var old = _renderer.material;
        Vector2 offset = old.mainTextureOffset;
        material = next;
        _renderer.material = Instantiate(next);
        _renderer.material.mainTextureOffset = offset;
        scrollMult = Vector2.up / _renderer.material.mainTextureScale.y;
        Destroy(old);
    }

    // Update is called once per frame
    void Update()
    {
        if (material != null && !LifecycleGuard.IsPaused){
            _renderer.material.mainTextureOffset += scrollMult * (GameManager.currentSpeed * Time.deltaTime);
        }
    }
}
