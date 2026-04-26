using UnityEngine;
using UnityEngine.SceneManagement;

public class collision : MonoBehaviour
{
    [SerializeField] AudioClip success;
    [SerializeField] AudioClip crash;
    [SerializeField] ParticleSystem successParticles;
    [SerializeField] ParticleSystem crashParticles;

    AudioSource audioSource;
    bool isControllable = true;
    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }
    private void OnCollisionEnter(Collision other)
    {
        if (!isControllable)
        {
            return;
        }
        switch (other.gameObject.tag)
        {
            case "start":
                Debug.Log("I am at start");
                break;
            case "finish":
                startSuccessSequence();
                break;
            case "fuel":
                Debug.Log("I am not part of this game");
                break;
            default:
                startCrashSequence();
                break;
        }
    }
    void startSuccessSequence()
    {
        isControllable = false;
        successParticles.Play();
        audioSource.Stop();
        audioSource.PlayOneShot(success);
        GetComponent<movement>().enabled = false;
        Invoke("LoadNextLevel", 2f);
    }
    void startCrashSequence()
    {
        isControllable = false;
        crashParticles.Play();
        audioSource.Stop();
        audioSource.PlayOneShot(crash);
        GetComponent<movement>().enabled = false;
        Invoke("ReloadLevel", 2f);
    }
    void LoadNextLevel()
    {
        //3 levels with index 0,1,2
        //total count of scenes 3
        int currentLevel = SceneManager.GetActiveScene().buildIndex;
        int nextLevel = currentLevel + 1;

        if (nextLevel == SceneManager.sceneCountInBuildSettings)
        {
            nextLevel = 0;
        }
        SceneManager.LoadScene(nextLevel);
    }

    void ReloadLevel()
    {
        int currentLevel = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentLevel);
    }
}
