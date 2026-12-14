using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public PlayerClassAcces playerClass;
    public BossClassAcces bossClass;
    [Header("UŒ‚w—ß‚ğó‚¯‚éƒ^ƒŒƒbƒg‚ğƒAƒ^ƒbƒ`")]
    public Turret[] turret;
    public Mortar_shell[] mortar_Shells;
    public Cannon[] cannons;
    private float angle; // ‰~üã‚ÌŒ»İˆÊ’u
    private float targetY = -0.9f;
    [SerializeField] private Transform center; // ‰~‚Ì’†S
    [Header("ƒ{ƒX‚©‚ç‚Ì”¼Œa")]
    [SerializeField] private float radius = 40f;
    [Header("Šî–{‚ÌˆÚ“®‘¬“x")]
    [SerializeField] public float defaultwarkspeed = 1.0f;
<<<<<<< HEAD
    private float turretgo = 0;
    private float mortargo = 0;
    private float cannongo = 0;
    private float moveInput;
=======
    [Header("UŒ‚•p“x")]
    [SerializeField] float attackSpan = 1;
    private float delta = 0;
<<<<<<< HEAD
<<<<<<< HEAD
>>>>>>> parent of d7d815d (ã‚¸ãƒ§ã‚¤ã‚³ãƒ³ã®ã‚¹ãƒ†ã‚£ãƒƒã‚¯å…¥åŠ›ã®å¯¾å¿œ)
=======
>>>>>>> parent of d7d815d (ã‚¸ãƒ§ã‚¤ã‚³ãƒ³ã®ã‚¹ãƒ†ã‚£ãƒƒã‚¯å…¥åŠ›ã®å¯¾å¿œ)
=======
>>>>>>> parent of d7d815d (ã‚¸ãƒ§ã‚¤ã‚³ãƒ³ã®ã‚¹ãƒ†ã‚£ãƒƒã‚¯å…¥åŠ›ã®å¯¾å¿œ)
    void Start()
    {
        // ƒvƒŒƒCƒ„[‚Æ‰~‚Ì’†S‚Æ‚ÌˆÊ’u‚Ì·‚ğ‹‚ß‚é
        Vector3 offset = transform.position - center.position;
        // ƒvƒŒƒCƒ„[‚Ì‰ŠúˆÊ’u‚©‚çA‰~üã‚ÌŠp“x‚ğ‹‚ß‚é
        angle = Mathf.Atan2(offset.z, offset.x);
        playerClass = GetComponent<PlayerClassAcces>();
        playerClass.player.speed = defaultwarkspeed;
    }
    void OnSprint(InputValue value)
    {
        // €–S‚Ü‚½‚ÍƒXƒ^ƒ“‚Ì‚Í“ü—Í‚ğˆêØó‚¯•t‚¯‚È‚¢
        if (playerClass.player.state == PlayerClass.State.death || playerClass.player.state == PlayerClass.State.stun)
        {
            return;
        }
        if (playerClass.player.spoterstate != PlayerClass.SpotterState.Equipment)
        {
            if (value.isPressed)//Spotterƒ{ƒ^ƒ“‚ª‰Ÿ‚³‚ê‚½
            {
                playerClass.player.speed = defaultwarkspeed * 1.3f;
            }
            else//Spotterƒ{ƒ^ƒ“‚ª—£‚³‚ê‚½
            {
                playerClass.player.speed = defaultwarkspeed;
            }
        }
    }
    void OnAttack(InputValue value)
    {
        // €–S‚Ü‚½‚ÍƒXƒ^ƒ“‚Ì‚Í“ü—Í‚ğˆêØó‚¯•t‚¯‚È‚¢
        if (playerClass.player.state == PlayerClass.State.death || playerClass.player.state == PlayerClass.State.stun)
        {
            return;
        }
        if (value.isPressed)//Attackƒ{ƒ^ƒ“‚ª‰Ÿ‚³‚ê‚½
        {
            //UŒ‚‚ÌƒXƒe[ƒ^ƒX‚ğ“ü‚ê‘Ö‚¦‚é
            if (playerClass.player.attackState == PlayerClass.AttackState.OnAttack)
            {
                playerClass.player.attackState = PlayerClass.AttackState.OffAttack;
            }
            else
            {
                playerClass.player.attackState = PlayerClass.AttackState.OnAttack;
            }
        }
    }
    void Update()
    {
        if (playerClass.player.state == PlayerClass.State.death || playerClass.player.state == PlayerClass.State.stun)
        {
            return;
        }
        if (Keyboard.current.iKey.wasPressedThisFrame)
        {
            playerClass.player.state = PlayerClass.State.death;
            return;
        }
        if (playerClass.player.attackState == PlayerClass.AttackState.OnAttack)
        {
            turretgo += Time.deltaTime;
            mortargo += Time.deltaTime;
            cannongo += Time.deltaTime;
        }
        if (playerClass.player.turretattackspan < turretgo)
        {
            for (int t = 0; t < turret.Length; ++t)
            {
                Transform target = turret[t].DetermineTarget();
                turretgo = 0;
                turret[t].ShootAt(target);
            }
        }
        if (playerClass.player.mortarattackspan < mortargo)
        {
            for (int m = 0; m < mortar_Shells.Length; ++m)
            {
                Transform target = mortar_Shells[m].boss;
                mortargo = 0;
                mortar_Shells[m].ShootAt(target);
            }
        }
        if (playerClass.player.cannonattackspan < cannongo)
        {
            for (int c = 0; c < cannons.Length; ++c)
            {
                Transform target = cannons[c].DetermineTarget();
                cannongo = 0;
                cannons[c].ShootAt(target);
            }
        }
        //ˆÚ“®ˆ—&•ûŒüˆ—---------------------------------------------------------------

        // ¶‰EƒL[‚Ì“ü—Íæ“¾
        float input = Input.GetAxisRaw("Horizontal");
        // “ü—Í•ûŒü‚É‰‚¶‚ÄŠp“x‚ğ•Ï‰»‚³‚¹‚é
        angle += playerClass.player.speed * input * Time.deltaTime;

        // Šp“x‚©‚çXÀ•W‚ğŒvZ
        float x = Mathf.Cos(angle) * radius;
        // Šp“x‚©‚çZÀ•W‚ğŒvZ
        float z = Mathf.Sin(angle) * radius;

        // ƒvƒŒƒCƒ„[‚ÌˆÊ’u‚ğ‰~üã‚ÌÀ•W‚ÉXV‚·‚é
        transform.position = new Vector3(
            center.position.x + x, // ‰~‚Ì’†S‚ÌXÀ•W‚ÉŒvZ‚µ‚½XÀ•W‚ğ‰Á‚¦‚é
            transform.position.y,  // YÀ•W‚Í‚»‚Ì‚Ü‚ÜˆÛ
            center.position.z + z  // ‰~‚Ì’†S‚ÌZÀ•W‚ÉŒvZ‚µ‚½ZÀ•W‚ğ‰Á‚¦‚é
        );

        // --- 1. í‚É‰~‚Ì’†S‚ğŒü‚­ƒx[ƒX‚Ì‰ñ“]‚ğŒvZ ---
        Vector3 directionToCenter = center.position - transform.position;
        directionToCenter.y = 0f; // ‚’á·‚ğ–³‹‚µ‚Ä…•½–Ê‚ÅŒvZ

        if (directionToCenter != Vector3.zero)
        {
            // ’†S‚ğŒü‚­•W€‚Ì‰ñ“]iŠî€j
            Quaternion baseRotation = Quaternion.LookRotation(directionToCenter);

            // --- 2. “ü—Í‚É‰‚¶‚ÄŒü‚«iƒIƒtƒZƒbƒgj‚ğ•ÏX ---
            float yawOffset = 0f;

            if (input == 0)
            {
                playerClass.player.direction = PlayerClass.Direction.center;
                playerClass.player.state = PlayerClass.State.normal;
                yawOffset = 0f; // ’†S‚ğ^‚Á’¼‚®Œü‚­
            }
            else if (input > 0)
            {
                playerClass.player.direction = PlayerClass.Direction.right;
                playerClass.player.state = PlayerClass.State.wark;
                yawOffset = 90f; // ’†S•ûŒü‚ğŠî€‚É‰E‚Ö90“xŒX‚¯‚é
            }
            else // input < 0
            {
                playerClass.player.direction = PlayerClass.Direction.left;
                playerClass.player.state = PlayerClass.State.wark;
                yawOffset = -90f; // ’†S•ûŒü‚ğŠî€‚É¶‚Ö90“xŒX‚¯‚é
            }

            // Šî€‚Ì‰ñ“]i’†S•ûŒüj‚ÉA“ü—Í‚É‚æ‚éƒIƒtƒZƒbƒg‰ñ“]‚ğŠ|‚¯‡‚í‚¹‚Ä‡¬‚·‚é
            transform.rotation = baseRotation * Quaternion.Euler(0f, yawOffset, 0f);
        }
        //-------------------------------------------------------------------------------------------------

    }
    void LateUpdate()
    {
        Vector3 currentPosition = transform.position;

        // YÀ•W‚¾‚¯‚ğ‹­§“I‚ÉŒÅ’è’l‚É‘‚«Š·‚¦‚é
        currentPosition.y = targetY;

        transform.position = currentPosition;
    }
}