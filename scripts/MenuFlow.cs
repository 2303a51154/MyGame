using UnityEngine;

public class MenuFlow : MonoBehaviour
{
    [Header("UI Panels in Order")]
    public GameObject[] panels;

    private int currentIndex = 0;

    void Start()
    {
        if (panels.Length > 0)
        {
            ShowPanel(0);
        }
    }

    public void ShowNextPanel()
    {
        if (currentIndex < panels.Length - 1)
        {
            currentIndex++;
            ShowPanel(currentIndex);
        }
    }

    public void ShowPreviousPanel()
    {
        if (currentIndex > 0)
        {
            currentIndex--;
            ShowPanel(currentIndex);
        }
    }

    public void ShowPanel(int index)
    {
        if (index < 0 || index >= panels.Length)
            return;

        currentIndex = index;

        for (int i = 0; i < panels.Length; i++)
        {
            if (panels[i] != null)
            {
                panels[i].SetActive(i == index);
            }
        }
    }
}