using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MageWorkshop
{
    public class GameMenu : MonoBehaviour
    {
        public GameManager game;
        public Transform playerRig;
        public GameObject canvas;
        public GameObject mainPanel;
        public GameObject pausePanel;
        public GameObject summaryPanel;
        public GameObject nextDayButton;
        public TMP_Text title;
        public TMP_Text body;
        public TMP_Text settingsText;
        public AudioClip clickSound;
        public float distance = 0.5f;

        InputAction m_MenuButton;
        float m_Height;

        void Awake()
        {
            m_MenuButton = new InputAction("Menu", InputActionType.Button, "<XRController>{LeftHand}/{MenuButton}");
            m_MenuButton.AddBinding("<Keyboard>/escape");
            m_MenuButton.Enable();

            m_Height = PlayerPrefs.GetFloat("height", 0f);
            AudioListener.volume = PlayerPrefs.GetFloat("volume", 1f);
            ApplySettings();
        }

        void OnDestroy()
        {
            m_MenuButton.Dispose();
        }

        void Update()
        {
            if (!m_MenuButton.WasPressedThisFrame())
                return;

            if (game.Playing && Time.timeScale > 0f)
                Pause();
            else if (pausePanel.activeSelf)
                Resume();
        }

        public void ShowMain()
        {
            Show("Pracownia alchemika", $"Warz mikstury na zamówienie klientów.\nRekord: {game.Best} zł", mainPanel);
        }

        public void ShowSummary(string header, string text, bool canContinue)
        {
            Show(header, text, summaryPanel);
            nextDayButton.SetActive(canContinue);
        }

        void Pause()
        {
            Time.timeScale = 0f;
            Show("Pauza", "Gra wstrzymana.", pausePanel);
        }

        void Show(string header, string text, GameObject panel)
        {
            title.text = header;
            body.text = text;
            mainPanel.SetActive(panel == mainPanel);
            pausePanel.SetActive(panel == pausePanel);
            summaryPanel.SetActive(panel == summaryPanel);
            canvas.SetActive(true);

            var head = Camera.main.transform;
            var forward = head.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.01f)
                forward = Vector3.forward;
            forward.Normalize();
            var position = head.position + forward * distance;
            position.y = head.localPosition.y < 0.5f ? 1.4f : head.position.y - 0.2f;
            canvas.transform.position = position;
            canvas.transform.rotation = Quaternion.LookRotation(forward);
        }

        public void Hide()
        {
            Time.timeScale = 1f;
            canvas.SetActive(false);
        }

        public void Play()
        {
            Click();
            game.NewGame(PlayerPrefs.GetInt("tutorialDone", 0) == 0);
            PlayerPrefs.SetInt("tutorialDone", 1);
        }

        public void PlayTutorial()
        {
            Click();
            game.NewGame(true);
        }

        public void Resume()
        {
            Click();
            Hide();
        }

        public void NextDay()
        {
            Click();
            game.NextDay();
        }

        public void BackToMenu()
        {
            Click();
            Time.timeScale = 1f;
            game.Quit();
        }

        public void Exit()
        {
            Click();
            Application.Quit();
        }

        public void ChangeHeight(float delta)
        {
            Click();
            m_Height = Mathf.Clamp(m_Height + delta, -0.3f, 0.3f);
            ApplySettings();
        }

        public void ChangeVolume(float delta)
        {
            AudioListener.volume = Mathf.Clamp01(AudioListener.volume + delta);
            Click();
            ApplySettings();
        }

        void ApplySettings()
        {
            var position = playerRig.position;
            playerRig.position = new Vector3(position.x, -m_Height, position.z);
            PlayerPrefs.SetFloat("height", m_Height);
            PlayerPrefs.SetFloat("volume", AudioListener.volume);
            settingsText.text = $"Wysokość stanowiska: {m_Height * 100f:+0;-0;0} cm\nGłośność: {AudioListener.volume * 100f:0}%";
        }

        void Click()
        {
            if (Camera.main != null)
                AudioSource.PlayClipAtPoint(clickSound, Camera.main.transform.position, 0.5f);
        }
    }
}
