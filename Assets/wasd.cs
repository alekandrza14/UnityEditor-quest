using UnityEngine;
using UnityEngine.SceneManagement;

public class wasd : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
            transform.position += Vector3.up * Time.deltaTime * 5;
        }
        if (Input.GetKey(KeyCode.S))
        {
            transform.position -= Vector3.up * Time.deltaTime * 5;
        }
        if (Input.GetKey(KeyCode.D))
        {
            transform.position += Vector3.right * Time.deltaTime * 5;
        }
        if (Input.GetKey(KeyCode.A))
        {
            transform.position -= Vector3.right * Time.deltaTime * 5;
        }
        if (FindObjectsOfType<Enemye>().Length == 0)
        {
            int r = (int)Random.Range(0, 2);
            if (r==1) SceneManager.LoadScene("end"); else
            {
                SceneManager.LoadScene("endhaker");
            }
        }
    }
}
