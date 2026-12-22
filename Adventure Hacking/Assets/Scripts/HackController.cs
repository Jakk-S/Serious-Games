using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HackController : MonoBehaviour
{
    [SerializeField] private TMP_Text winText;
    [SerializeField] private TMP_Text addCodeText;
    [SerializeField] private GameObject codePrefab;
    [SerializeField] private GameObject playerCode;

    [SerializeField] private string rightCode;

    [SerializeField] private GateController gateDoor;
    [SerializeField] private GateController brokeDoor;
    [SerializeField] private GameObject goodGlitch;
    [SerializeField] private GameObject badGlitch;
    
    private TMP_Text buttonCode;
    private Button ogButton;
    private GameObject newButton;

    private bool codeFill = false, winTemp = false;

    [Header("Tutorial")]
    [SerializeField] private bool inTuto;

    public void OnCodeClick(Button clickedButton)
    {
        if (ogButton == null)
        {
            ogButton = clickedButton;
        }
        else if (ogButton != clickedButton)
        {
            ogButton.GetComponent<Image>().color = Color.white;
            ogButton = clickedButton;
        }
        else
        {
            ogButton.GetComponent<Image>().color = Color.white;
            ogButton = null;
            buttonCode = null;
            return;
        }
        buttonCode = ogButton.GetComponentInChildren<TMP_Text>();
        ogButton.GetComponent<Image>().color = Color.green;
    }

    public void InsertCode(Button clickedButton)
    {
        if (ogButton == null) return;

        if (buttonCode.text == rightCode) winTemp = true;

        codeFill = true;
        clickedButton.interactable = false;
        clickedButton.GetComponentInChildren<TMP_Text>().text = $"-{buttonCode.text}";

        if (inTuto) Camera.main.GetComponent<TutorialManager>().NewTuto();
    }

    public void RunCode()
    {
        if (Camera.main.GetComponent<GameController>().LvlBad)
        {
            int currScene0 = SceneManager.GetActiveScene().buildIndex;
            if (currScene0 == 3) return;
            LoadAsyncScene(currScene0 + 1);
            return;
        }
        
        if (!codeFill)
        {
            winText.text = "The code is still broken!";
            StartCoroutine(BrokenStill());
            return;
        }

        AudioManager.instance.ButtonPress();

        int currScene = SceneManager.GetActiveScene().buildIndex;
        if (winTemp)
        {
            Debug.Log("WINNING!");
            AudioManager.instance.Win();
            if (currScene <= 1) LoadAsyncScene(currScene + 1);
            else
            {
                if (currScene == 2 || currScene == 3)
                {
                    if (!gateDoor.Opening)
                    {
                        if (currScene == 2)
                        {
                            gateDoor.OpenGate();
                        }
                        else
                        {
                            gateDoor.RotateGate();
                        }
                        winText.text = "Gate Opening!";
                        goodGlitch.SetActive(true);
                    }
                    else
                    {
                        if (currScene == 2)
                            gateDoor.FixGate();
                        else if (currScene == 3)
                            gateDoor.FixRotate();
                        winText.text = "You Win!\nNo Next Level!";
                        LoadAsyncScene(currScene + 1);
                    }
                }
                else
                {
                    winText.text = "You Win!\nWinning not fully implemented!";
                }
            }
        }
        else
        {
            if (currScene >= 2)
            {
                if (gateDoor.Opening)
                {
                    if (currScene == 2)
                        LoadAsyncScene(currScene + 1);
                    else
                    {
                        winText.text = "The Gate is stuck like this now!";
                        LoadAsyncScene(currScene + 1);
                    }
                    return;
                }
                else
                {
                    if (currScene == 4)
                    {
                        winText.text = "You Lose!\nImplementation not done!\nPress R to Reload";
                        return;
                    }
                    gateDoor.BreakGate();
                    brokeDoor.BecomeVis();
                    Camera.main.GetComponent<GameController>().LvlBad = true;
                    badGlitch.SetActive(true);
                }
            }
            else winText.text = "You Lose!\nPress R to Reload";
        }
            
        //if (currScene <= 1) StartCoroutine(LoadAsyncScene(currScene));
        //else
        //{
        //    if (winTemp) winText.text = "You Win!";
        //    else winText.text = "You Lose!\nPress Space to Reload";
        //}

        if (inTuto) Camera.main.GetComponent<TutorialManager>().NewTuto();
    }

    public void OnHack(bool newCode)
    {
        if (!newCode || newButton != null) return;

        addCodeText.text = "Adding New Code!";

        StartCoroutine(AddingCode());
    }

    IEnumerator BrokenStill()
    {
        yield return new WaitForSeconds(1);
        winText.text = "";
    }

    IEnumerator AddingCode()
    {
        yield return new WaitForSeconds(2.5f);
        addCodeText.text = "";
        newButton = Instantiate(codePrefab, playerCode.transform);

        Button buttonComponent = newButton.GetComponent<Button>();

        buttonComponent.onClick.RemoveAllListeners();
        buttonComponent.onClick.AddListener(() => OnCodeClick(buttonComponent));
    }

    void LoadAsyncScene(int sceneIndex)
    {
        if (sceneIndex == 5) return;
        winText.text = "WARPING!";
        Camera.main.GetComponent<GameController>().LoadNewLevel(sceneIndex);
    }
}
