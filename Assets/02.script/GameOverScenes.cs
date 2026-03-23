using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverScenes : MonoBehaviour
{


    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.R))
        {
            SceneManager.LoadScene("SampleScene");
        }
    }
}
