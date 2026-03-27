using System;
using UnityEngine;
using UnityEngine.Events;

public class Sidebar : MonoBehaviour
{
    [SerializeField]
    public HSceneManager hsm;

    [Serializable] 
    public struct Button
    {
        public string Title;
        public string SceneName;

        public GameObject obj;
    }

    public Transform menu;
    public GameObject prefab;

    [SerializeField]
    public Button[] Buttons;

    void Start()
    {
        for (int i = 0; i < Buttons.Length; i++)
        {
            Button btn = Buttons[i];

            GameObject obj = Instantiate(prefab, menu);

            UIButton b = obj.GetComponent<UIButton>();

            b.text = btn.Title;

            UnityEvent action = new UnityEvent();
            action.AddListener(()=>hsm.Open(btn.SceneName));

            b.onLeftClick = action;

            Buttons[i].obj = obj;

            b.Apply();
        }
    }
}
