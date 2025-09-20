using UnityEngine;
using UnityEngine.UI;

public class LeaderBoardScreen : MonoBehaviour
{
	[SerializeField] private Button backButton;
	
	private GameObject menu;

	private void Awake()
	{
		backButton.onClick.AddListener(BackToMenu);
	}

	public void SetMenu(GameObject menu)
	{
		this.menu = menu;
	}
	
	private void BackToMenu()
	{
		Hide();
	}

	public void Show()
	{
		menu.SetActive(false);
		this.gameObject.SetActive(true);
	}

	public void Hide()
	{
		menu.SetActive(true);
		this.gameObject.SetActive(false);
	}
}
