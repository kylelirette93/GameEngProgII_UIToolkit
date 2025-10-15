using UnityEngine;
using UnityEngine.UIElements;

public class SettingsUIController : MonoBehaviour
{
    // component refs.
    Button PlayButton;
    Button OptionsButton;
    Button QuitButton;
    Slider volumeSlider;

    public float volume = 50;
    private void OnEnable()
    {
        // Query through root for each component.
        var root = GetComponent<UIDocument>().rootVisualElement;
        PlayButton = root.Q<Button>("Play");
        OptionsButton = root.Q<Button>("Options");
        QuitButton = root.Q<Button>("Quit");
        volumeSlider = root.Q<Slider>("VolumeSlider");

        // Subscribe to button click events.
        PlayButton.clicked += StartGame;
        OptionsButton.clicked += Options;
        QuitButton.clicked += QuitGame;

        // Set slider initial values.
        volumeSlider.value = volume;
        volumeSlider.lowValue = 0;
        volumeSlider.highValue = 100;
        volumeSlider.direction = SliderDirection.Horizontal;

        // Subscribe to slider value change events.
        volumeSlider.RegisterCallback<ChangeEvent<float>>((evt) =>
        {
            volume = volumeSlider.value;
        });
    }

    private void StartGame()
    {
        Debug.Log("Game Started");
    }

    private void Options()
    {
        Debug.Log("Options Selected");
    }

    private void QuitGame()
    {
        Debug.Log("Game Quit");
        Application.Quit();
    }
}
