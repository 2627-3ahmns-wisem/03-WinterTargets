using System.Collections;
using UnityEngine;

public class Target : MonoBehaviour
{
    public GameManager gameManager;

    //points for hitting this target (can be negative, e.g. ice block = -10)
    public int points = 10;

    //true for the power-up target: it gives no points but starts double points for a short time
    public bool isPowerUp = false;

    //movement speed in units per second (local units of the parent object)
    public float moveSpeed = 150f;

    //how long the target stays before it disappears (seconds)
    public float lifeTime = 3f;

    //border of the playing area (same values as the random spawn position in the GameManager)
    public float maxX = 365f;
    public float maxY = 202f;

    //the three possible hit animations
    public enum HitAnimationType { Puff, SpinUp, ShakeShrink }

    //which hit animation this target type uses (set per prefab in the Inspector)
    public HitAnimationType hitAnimation = HitAnimationType.Puff;

    //duration of the hit animation in seconds
    public float hitAnimationTime = 0.4f;

    //movement direction (length 1), chosen randomly at start
    private Vector2 direction;

    //makes sure a target is only counted once
    private bool wasHit = false;

    private void Start()
    {
        //create a reference to the GameManager script
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();

        //random direction: a random point on a circle with radius 1
        direction = Random.insideUnitCircle.normalized;

        //targets move now, so they stay a bit longer than the old 2 seconds
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        //a hit target stops moving while its hit animation plays
        if (wasHit)
        {
            return;
        }

        //move: direction * speed * time since last frame
        //Time.deltaTime makes the speed independent of the frame rate
        Vector2 position = transform.localPosition;
        position += direction * moveSpeed * Time.deltaTime;

        //bounce at the left / right border
        if (position.x > maxX || position.x < -maxX)
        {
            direction.x = -direction.x;
            position.x = Mathf.Clamp(position.x, -maxX, maxX);
        }

        //bounce at the top / bottom border
        if (position.y > maxY || position.y < -maxY)
        {
            direction.y = -direction.y;
            position.y = Mathf.Clamp(position.y, -maxY, maxY);
        }

        transform.localPosition = position;
    }

    private void OnMouseDown()
    {
        //no points if the target was already hit or the round is over
        if (wasHit || !gameManager.IsRunning())
        {
            return;
        }
        wasHit = true;

        if (isPowerUp)
        {
            //power-up: start double points in the GameManager
            gameManager.ActivatePowerUp();
        }
        else
        {
            //pass the points of this target to the GameManager (the GameManager also plays the hit sound)
            gameManager.IncrementScore(points);
        }

        //no more clicks on this target during the animation
        GetComponent<Collider2D>().enabled = false;

        //start the hit animation, the target is removed at the end of it
        StartCoroutine(HitAnimation());
    }

    //hit animation: depending on hitAnimation the target plays a different effect, then it is destroyed
    private IEnumerator HitAnimation()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        Vector3 startScale = transform.localScale;
        Vector3 startPosition = transform.localPosition;
        Color startColor = spriteRenderer.color;
        float time = 0f;

        while (time < hitAnimationTime)
        {
            time += Time.deltaTime;
            float progress = Mathf.Clamp01(time / hitAnimationTime); // 0 -> 1
            float alpha = 1f - progress;

            switch (hitAnimation)
            {
                case HitAnimationType.Puff:
                    //snowman: grows to 1.6 times the size and fades out ("puff")
                    transform.localScale = startScale * (1f + 0.6f * progress);
                    break;

                case HitAnimationType.SpinUp:
                    //present: spins once, jumps up and fades out
                    transform.localRotation = Quaternion.Euler(0f, 0f, 360f * progress);
                    transform.localPosition = startPosition + new Vector3(0f, 80f * progress, 0f);
                    transform.localScale = startScale * (1f + 0.3f * progress);
                    break;

                case HitAnimationType.ShakeShrink:
                    //ice block: shakes, shrinks to nothing and turns white ("cracks")
                    float shake = 12f * (1f - progress);
                    transform.localPosition = startPosition + new Vector3(Random.Range(-shake, shake), Random.Range(-shake, shake), 0f);
                    transform.localScale = startScale * (1f - progress);
                    startColor = Color.Lerp(startColor, Color.white, progress);
                    alpha = 1f;
                    break;
            }

            //fade out (alpha 1 -> 0)
            spriteRenderer.color = new Color(startColor.r, startColor.g, startColor.b, alpha);

            yield return null; // wait for the next frame
        }

        Destroy(gameObject);
    }
}
