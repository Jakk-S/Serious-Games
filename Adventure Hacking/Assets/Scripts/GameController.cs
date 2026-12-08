using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    [SerializeField] private List<GameObject> hackPanel;
    [SerializeField] private TMP_Text tempText;

    [SerializeField] private GameObject door;

    public bool LvlBad { get; set; } = false;

    private int hackNumber;

    public bool Hacking { get; private set; } = false;

    public void StartHack(bool newCode, int hackNum)
    {
        hackPanel[hackNum].SetActive(true);
        hackPanel[hackNum].GetComponent<HackController>().OnHack(newCode);
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
        Hacking = true;
        hackNumber = hackNum;
    }

    public void EndHack()
    {
        AudioManager.instance.ButtonPress();
        hackPanel[hackNumber].SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Hacking = false;
    }

    public void OnReset()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void OnResetAll()
    {
        SceneManager.LoadScene(0);
    }

    private IEnumerator NewCode()
    {
        tempText.text = "New Code Obtained!";
        yield return new WaitForSeconds(2.5f);
        tempText.text = "";
    }

    public void NewCodeStart()
    {
        StartCoroutine(NewCode());
    }

    public void LoadNewLevel(int sceneIndex)
    {
        StartCoroutine(LoadAsyncScene(sceneIndex));
    }

    IEnumerator LoadAsyncScene(int sceneIndex)
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneIndex);

        asyncLoad.allowSceneActivation = false;

        // Debug.Log("PROCESSING!");

        yield return new WaitForSeconds(2.5f);

        asyncLoad.allowSceneActivation = true;
    }
}
