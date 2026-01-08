using UnityEngine;

public class RockVariation : MonoBehaviour
{
    [Tooltip("Don't put this number too high or they will \"float\" above the snow")]
    [Range(0, 0.75f)] private float _MaxUpwardsOffset = 0.75f;

    private void Awake()
    {

    }
    void Start()
    {
        RandomizeDepthIntoTheSnow(); // doesn't work, I'd have to use a container and move its child
        RandomizeFacingDirection(); 
    }

    private void RandomizeDepthIntoTheSnow()
    {
        transform.position = new Vector2(transform.position.x, transform.position.y + Random.Range(0, _MaxUpwardsOffset));
    }

    private void RandomizeFacingDirection()
    {
        float flip = (Random.value > 0.5f) ? -1f : 1f;
        transform.localScale = new Vector2(flip * transform.localScale.x, transform.localScale.y);
    }
    

}
