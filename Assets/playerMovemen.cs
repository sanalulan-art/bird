using UnityEngine;

public class playerMovemen : MonoBehaviour
{
    // Start is called before the first frame update
Rigidbody2D Rb; //inisialisasi
public float jumpForce; //Jump loncat

void Start()
{
    Rb = GetComponent<Rigidbody2D>(); //perkenalkan inisialisasi
}

// Update is called once per frame
void Update()
{
    if (Input.GetMouseButtonDown(0)) //klik mouse kiri for pc / tap untuk hp
    {
        Rb.linearVelocity = Vector2.up * jumpForce;
    }
}

}
