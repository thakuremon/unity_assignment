/*
 *   Copyright (c) 2026 Emon Thakur
 *   All rights reserved.
 */
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class AppManager : MonoBehaviour
{
    // inspector connections
    [Header("Screens")]
    [SerializeField] private GameObject welcomeScreen;
    [SerializeField] private GameObject counterScreen;
    [SerializeField] private GameObject congratsScreen;

    [Header("Welcome Screen Elements")]
    [SerializeField] private TMP_InputField nameInputField;
    [SerializeField] private Button continueButton;

    [Header("Counter Screen Elements")]
    [SerializeField] private TMP_Text counterText;
    
    [Header("Congrats Screen Elements")]
    [SerializeField] private TMP_Text congratsText;

    // variables for persistent data
    private string userName;
    private int counterValue;


    // keys to save data into memory
    private const string NameKey = "SavedName";
    private const string CounterKey = "SavedCounter";

    private void Start(){
        continueButton.interactable = false;
        nameInputField.onValueChanged.AddListener(ValidateInput);


        if(PlayerPrefs.HasKey(NameKey)){ // name is already collected
            userName = PlayerPrefs.GetString(NameKey);
            counterValue = PlayerPrefs.GetInt(CounterKey,0);

            UpdateCounterText();

            if(counterValue >= 10)
            {
                UpdateCongratsText();
                SwitchToScreen(congratsScreen);
            }
            else
            {
                SwitchToScreen(counterScreen);
            }
        }
        else
        {
            SwitchToScreen(welcomeScreen);
        }
    }

    ///button functions
    private void ValidateInput(string textInput)
    {
        continueButton.interactable = !string.IsNullOrWhiteSpace(textInput);
    }

    // called when continue button is clicked
    public void OnContinueClicked()
    {
        userName = nameInputField.text.Trim();

        // save name and set counter to 0
        PlayerPrefs.SetString(NameKey,userName);
        PlayerPrefs.SetInt(CounterKey,0);
        PlayerPrefs.Save();
        counterValue = 0;
        UpdateCounterText();
        SwitchToScreen(counterScreen);
    }
    
    // called when +1 clicked
    public void OnIncrementClicked()
    {
        counterValue++;
        SaveAndEvaluateCounter();
    }
    // called when -1 clicked
    public void OnDecrementClicked()
    {
        counterValue--;
        SaveAndEvaluateCounter();
    }
    // saves counter process
    private void SaveAndEvaluateCounter()
    {
        PlayerPrefs.SetInt(CounterKey,counterValue);
        PlayerPrefs.Save();
        UpdateCounterText();
        if(counterValue >= 10)
        {
            UpdateCongratsText();
            SwitchToScreen(congratsScreen);
        }
    }


    // UI updates
    private void UpdateCounterText()
    {
        counterText.text =  $"Count : {counterValue.ToString()}!";
    }
    private void UpdateCongratsText()
    {
        congratsText.text = $"Congratulations, {userName}!, You reached 10!";
    }

    private void SwitchToScreen(GameObject targetScreen)
    {
        welcomeScreen.SetActive(targetScreen == welcomeScreen);
        counterScreen.SetActive(targetScreen == counterScreen);
        congratsScreen.SetActive(targetScreen == congratsScreen);
    }
}



