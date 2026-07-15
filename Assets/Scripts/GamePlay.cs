using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
public class GamePlay : MonoBehaviour
{
    public GameObject[] swords;
    public GameObject[] holes;
    public GameObject pirate;
    int holeCount = 0;
    int rndHole = 0;
    bool isGameOver = false;
    void Start()
    {
        holeCount = holes.Length;
        rndHole = Random.Range(0, holeCount);
    }

    void Update()
    {
        // กด R เพื่อรีเซ็ต
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            RestartGame();   
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePosition = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(mousePosition);
            if (Physics.Raycast(ray , out RaycastHit hit))
            {
                if (hit.collider.CompareTag("Holes"))
                {
                    for (int i = 0; i < holes.Length; i++)
                    {
                        if (holes[i].gameObject == hit.collider.gameObject)
                        {
                            holes[i].gameObject.SetActive(false);
                            swords[i].gameObject.SetActive(true);
                            if (i == rndHole) isGameOver = true;

                            break;
                        }

                    }
                    
                }
                
            }
        }
        Vector2 scrollValue = Mouse.current.scroll.ReadValue();
        transform.Rotate(Vector3.up,20 * (scrollValue.y*200) * Time.deltaTime); 
    }

    private void FixedUpdate()
    {
        if (isGameOver)
        {
            Rigidbody rb = GetComponentInChildren<Rigidbody>();
            rb.AddForce(17, 1000, 15);
            isGameOver = false;
            pirate.transform.SetParent(null); // แยก Pirate ออกจาก GameObject ปัจจุบัน
        }

    }

    private void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
