using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FlightMission : MonoBehaviour
{
    [SerializeField] GameObject flightHud;
    [SerializeField] GameObject completionScreen;
    [SerializeField] Button replayButton;

    public bool IsComplete { get; private set; }

    public void Complete()
    {
        IsComplete = true;
        var touchControls = FindAnyObjectByType<MobileControls>();
        if (touchControls != null)
            touchControls.gameObject.SetActive(false);
        flightHud.SetActive(false);
        completionScreen.SetActive(true);
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(replayButton.gameObject);
    }

    public void FlyAgain() => SceneManager.LoadScene(0);
}
