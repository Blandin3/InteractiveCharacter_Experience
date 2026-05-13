using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public GameObject activeCharacter { get; private set; }
    public float gameSpeed = 1f;

    [SerializeField] private GameObject[] characters;  
    [SerializeField] private Button pausePlayButton;
    [SerializeField] private Text pausePlayButtonText;
    [SerializeField] private CameraController cameraController;

    private int currentCharacterIndex = 0;
    private bool isPaused = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (cameraController == null)
        {
            cameraController = Camera.main.GetComponent<CameraController>();
            if (cameraController == null)
            {
                Debug.LogError("No CameraController found on Main Camera!");
            }
        }

        if (pausePlayButton != null)
            pausePlayButton.onClick.AddListener(TogglePausePlay);

        if (characters.Length > 0)
        {
            foreach(GameObject obj in characters)
            {
                obj.SetActive(false);
            }
            SetActiveCharacter(0);
        }
        else
        {
            Debug.LogWarning("No characters assigned to GameManager!");
        }
        Debug.Log(Instance.activeCharacter);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            SwitchToPreviousCharacter();
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            SwitchToNextCharacter();
        }
    }

    public void SetActiveCharacter(int index)
    {
        if (index < 0 || index >= characters.Length)
        {
            Debug.LogError("Invalid character index!");
            return;
        }

        if (activeCharacter != null)
        {
            AudioManager.instance.StopAll();
            var controller = activeCharacter.GetComponent<CharacterAnimationController>();
            if (controller != null)
            {
                controller.ResetToIdle();
            }
            activeCharacter.SetActive(false);
        }

        currentCharacterIndex = index;
        activeCharacter = characters[currentCharacterIndex];
        activeCharacter.SetActive(true);
        SetCameraCharacter(activeCharacter);

        var newController = activeCharacter.GetComponent<CharacterAnimationController>();
        if (newController != null)
        {
            newController.ResetToIdle();
            if (newController.states.Length > 0 && !string.IsNullOrEmpty(newController.states[0].soundName))
            {
                AudioManager.instance.Play(newController.states[0].soundName);
            }
        }
    }

    public void SwitchToNextCharacter()
    {
        int nextIndex = (currentCharacterIndex + 1) % characters.Length;
        SetActiveCharacter(nextIndex);
    }

    public void SwitchToPreviousCharacter()
    {
        int prevIndex = (currentCharacterIndex - 1 + characters.Length) % characters.Length;
        SetActiveCharacter(prevIndex);
    }

    public void TogglePausePlay()
    {
        
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : gameSpeed;

        if (pausePlayButtonText != null)
            pausePlayButtonText.text = isPaused ? "Play" : "Pause";

        if (isPaused)
            AudioManager.instance.PauseAll();
        else
            AudioManager.instance.UnPauseAll();
    }

    public void SetCameraCharacter(GameObject character)
    {
        if (cameraController != null)
        {
            cameraController.GetCameraCharacter(character);
        }
        else
        {
            Debug.LogError("CameraController reference is missing!");
        }
    }
}