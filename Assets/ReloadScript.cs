using UnityEngine;
using UnityEngine.SceneManagement;

public class ReloadScript : MonoBehaviour
{
    public void ReloadScene()
    {
        SceneManager.LoadScene("SampleScene",LoadSceneMode.Single);
    }
}
