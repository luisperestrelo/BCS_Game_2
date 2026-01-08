using UnityEngine;

public class ObstacleAddVariation : MonoBehaviour
{
    [Tooltip("Don't put this number too high or they will be completely covered by the snow")]
    [Range(0, 1.5f)] 
    [SerializeField] private float _MaxDepthIntoTheSnowOffset = 0.75f;

    private SpriteRenderer _spriteRenderer;


    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();

    }
    void Start()
    {
        RandomizeDepthIntoTheSnow(); // I was too lazy to add container parents for rocks since they already look good
                                     // (and I wouldn't learn anything from doing that),  so for rocks it doesn't work
                                     // since their transform position will be set by the Spawner, whereas if they have a container parent
                                     // the spawner sets this parent's position and we can offset the child's transform (where this script lives)
        RandomizeFacingDirection();
        RandomizeColourSlightly();
    }

    private void RandomizeDepthIntoTheSnow()
    {
        transform.position = new Vector2(transform.position.x, transform.position.y - Random.Range(0, _MaxDepthIntoTheSnowOffset));
    }

    private void RandomizeFacingDirection()
    {
        float flip = (Random.value > 0.5f) ? -1f : 1f;
        transform.localScale = new Vector2(flip * transform.localScale.x, transform.localScale.y);
    }
    
    private void RandomizeColourSlightly()
    {
        if (_spriteRenderer == null) return;

        Color originalColor = _spriteRenderer.color;

        float h, s, v;
        Color.RGBToHSV(originalColor, out h, out s, out v);

        h += Random.Range(-0.02f, 0.02f); //could always expose this in the inspector to try different values, but this is fine for now
        s += Random.Range(-0.1f, 0.1f); 
        v += Random.Range(-0.15f, 0.1f);  

        // 5. Apply it back
        _spriteRenderer.color = Color.HSVToRGB(h, s, v);

    }

}
