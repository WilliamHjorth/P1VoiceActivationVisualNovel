/*using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Scene1 : MonoBehaviour
{
    public GameObject fadeScreenIn;
    public GameObject charKasumi;
    public GameObject charHaruka;
    public GameObject textBox;


    [SerializeField] AudioSource boySigh;


    [SerializeField] string textToSpeak;
    [SerializeField] int currentTextLength;
    [SerializeField] int textLength;
    [SerializeField] GameObject mainTextObject;

    void Update()
    {
        
    }

    /*void Start()
    {
        StartCoroutine(EventStarter());
    }*/
/*
    public IEnumerator EventStarter()
    {
        //waits 2 secs and then calls actions removes fade screen and adds ming
        yield return new WaitForSeconds(2);
        fadeScreenIn.SetActive(false);
        charKasumi.SetActive(true);
        yield return new WaitForSeconds(2);
        mainTextObject.SetActive(true);
        textToSpeak = "hej med dig jeg hedder kaj"; //add real dialog here
        textBox.GetComponent<TMPro.TMP_Text>().text = textToSpeak;
        currentTextLength = textToSpeak.Length;
        
        boySigh.Play();
        yield return new WaitForSeconds(0.05f);
        yield return new WaitForSeconds(1);
        yield return new WaitUntil(() => textLength == currentTextLength);
        yield return new WaitForSeconds(0.05f);

        textBox.SetActive(true);
        yield return new WaitForSeconds(2);
        charHaruka.SetActive(true);
        
    }
    
}*/
