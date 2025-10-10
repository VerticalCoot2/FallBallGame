using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerScript : MonoBehaviour
{
    private Vector3 jumpForce = new Vector3(0, 5, 0);
    private bool hasCollide = false;

    [SerializeField] private TMP_Text LevelText;
    [SerializeField] private TMP_Text BestLevelText;

    private static int level = 1;
    private static int bestLevel = 0;

    

    void Update()
    {
        if (bestLevel < level) bestLevel = level;
        LevelText.text = "Level: " + level;
        BestLevelText.text = "Best Level: " + bestLevel;
    }


    IEnumerator Reset()
    {
        yield return new WaitForSeconds(0.1f);
        hasCollide = false;
    }


    void OnCollisionEnter(Collision collision)
    {
        if (!hasCollide)
        {
            switch (collision.gameObject.tag)
            {
                case "badPlatform":
                    level = 1;
                    SceneManager.LoadScene("SampleScene");
                    break;
                case "PlatformFinishPrefab":
                    level++;
                    SceneManager.LoadScene("SampleScene");
                    break;
            }

            hasCollide = true;
            //GetComponent<Rigidbody>().velocity = Vector3.zero;
            GetComponent<Rigidbody>().AddForce(jumpForce, ForceMode.Impulse);
            StartCoroutine(Reset());

        }
    }
}