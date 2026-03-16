using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class SimpleMovement : MonoBehaviour
{
    [Header("Settings")]
    public float moveSpeed = 6f;
    public float gravity = -9.81f;

    [Header("Animation")]
    public Animator animator; // ลาก Animator ของ Player มาใส่ตรงนี้

    private CharacterController controller;
    private Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        // ถ้าลืมลากมา ให้มันลองหาเองในตัว
        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        // 1. รับค่าจากปุ่ม (WASD)
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // 2. คำนวณทิศทาง
        Vector3 move = new Vector3(x, 0f, z);

        // 3. สั่งเคลื่อนที่
        if (move.magnitude >= 0.1f)
        {
            // หมุนตัวไปตามทิศที่เดิน
            float targetAngle = Mathf.Atan2(move.x, move.z) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, targetAngle, 0f);

            controller.Move(move * moveSpeed * Time.deltaTime);
        }

        // --- ส่วนที่เพิ่ม: ส่งค่าความเร็วให้ Animator ---
        if (animator != null)
        {
            // แปลง Vector การเดิน เป็นความเร็ว (0 ถึง 1)
            // ถ้ากดเดิน move.magnitude จะประมาณ 1, ถ้าหยุดคือ 0
            animator.SetFloat("Speed", move.magnitude);
        }
        // ------------------------------------------

        // 4. แรงโน้มถ่วง
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}