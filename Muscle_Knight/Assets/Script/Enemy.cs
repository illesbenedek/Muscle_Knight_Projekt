using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Transform paleyr;
    public float chaseSpeed = 1.0f;
    public float jumpForce = 2f;

    public int health = 30;

    public LayerMask grundLayer;

    public float knockbackTime = 0.3f;

    private float knockbackTimer;

    private Rigidbody2D rb;
    private bool isGrunded;
    private bool shouldJump;

    public int dmg = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (knockbackTimer > 0)
        {
            knockbackTimer -= Time.deltaTime;
            return;
        }
        // 1. Megvizsgálja, hogy a karakter a földön van-e: lefelé küld egy 1 egység hosszú sugarat (Raycast), 
        // és ha eltalálja a megadott 'grundLayer' réteget, az 'isGrunded' értéke igaz (true lesz).
        isGrunded = Physics2D.Raycast(transform.position, Vector2.down, 1f, grundLayer);

        // 2. Kiszámítja, hogy merre van a játékos (paleyr): az X koordináták különbségének előjele 
        // megadja, hogy jobbra (1) vagy balra (-1) kell-e mozogni.
        float direction = Mathf.Sign(paleyr.position.x - transform.position.x);

        // 3. Megnézi, hogy van-e valami a játékos felett (fent, 3 egység távolságig), 
        // a játékos saját rétegén belül.
        bool isPayerAbove = Physics2D.Raycast(transform.position, Vector2.up, 3f, 1 << paleyr.gameObject.layer);

        // 4. Ha a karakter a földön van, akkor futnak le a mozgási és akadálykeresési logikák:
        if (isGrunded)
        {
            // Beállítja a vízszintes sebességet a játékos felé irányuló sebességgel, 
            // miközben megőrzi az eddigi függőleges (Y) sebességet.
            rb.linearVelocity = new Vector2(direction * chaseSpeed, rb.linearVelocity.y);

            // Előre (a mozgás irányába) lő egy sugarat (2 egység távolságra), hogy lássa, van-e fal vagy akadály előtte.
            RaycastHit2D grundInFront = Physics2D.Raycast(transform.position, new Vector2(direction, 0), 2f, grundLayer);

            // A karakter előtti pontból lefelé lő egy sugarat (2 egység távolságra), hogy ellenőrizze, van-e alatta talaj (ha nincs, az szakadék/szél).
            RaycastHit2D gapAhead = Physics2D.Raycast(transform.position + new Vector3(direction, 0, 0), Vector2.down, 2f, grundLayer);

            // Felfelé lő egy sugarat (3 egység távolságra), hogy ellenőrizze, van-e plafon/platform a feje felett.
            RaycastHit2D platformAbove = Physics2D.Raycast(transform.position, Vector2.up, 3f, grundLayer);


            // Ha NINCS akadály közvetlenül előtte, DE a sugár alapján szakadék/szél érkezik (gapAhead), akkor ugrásra jelöli ki.
            if (!grundInFront.collider && gapAhead.collider)
            {
                shouldJump = true;
            }
            // VAGY ha a játékos fent van ÉS van egy platform a fejünk felett, akkor is ugrásra jelöli ki.
            else if (isPayerAbove && platformAbove.collider)
            {
                shouldJump = true;
            }
        }
    }

    private void FixedUpdate()
    {
        // Ha a karakter a földön van ÉS az ugrás jelző (shouldJump) igaz:
        if (isGrunded && shouldJump)
        {

            // Visszaállítja az ugrás jelzőt hamisra, hogy ne ugorjon végtelen cikluson keresztül.
            shouldJump = false;

            // Kiszámítja a pontos irányvektort a játékos és a saját pozíciója között, majd normalizálja (1-es hosszúságúvá teszi).
            Vector2 direction = (paleyr.position - transform.position).normalized;

            // Megszorozza az irányt az ugrás erejével.
            Vector2 jumpDirection = direction * jumpForce;

            // Hirtelen erőt (impulzust) ad a Rigidbody-hoz, létrehozva az ugrást (vízszintes irány + fix függőleges jumpForce).
            rb.AddForce(new Vector2(jumpDirection.x, jumpForce), ForceMode2D.Impulse);
        }
    }

 

    public void TakeDamage(int damage)
    {
        health -= damage;

        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }

    public void Knockback(Vector2 direction, float force)
    {
        knockbackTimer = knockbackTime;
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(direction * force, ForceMode2D.Impulse);
    }



}

