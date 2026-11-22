using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField]
    Image[] _livesBar;
    [Range (0, 3)]
    public int _lives;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void UpdateLivesBar()
    {
        for (int i=0; i<_livesBar.Length; i++)
        {
        if (i<_lives) _livesBar[i].gameObject.SetActive(true);
        else _livesBar[i].gameObject.SetActive(false);
        }
    }
}
