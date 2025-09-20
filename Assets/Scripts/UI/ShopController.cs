using System.Collections.Generic;
 using DefaultNamespace;
 using UnityEngine;
 using UnityEngine.UI;

public class ShopController : MonoBehaviour
{
	[SerializeField] private List<SkinView> skinItems;
	[SerializeField] private Button backButton;
	[SerializeField] private GameObject menu;

	private void OnEnable()
	{
		backButton.onClick.AddListener(BackToMenu);
		foreach (var item in skinItems)
		{
			item.OnSkinTryToBuy += StartBuyProcess;
		}
	}

	private void OnDisable()
	{
		foreach (var item in skinItems)
		{
			item.OnSkinTryToBuy -= StartBuyProcess;
		}
	}

	private void StartBuyProcess(int index)
	{
		GameManager.instance.TryBuySkin(index);
	}

	private void BackToMenu()
	{
		menu.SetActive(true);
		this.gameObject.SetActive(false);
	}
}
