using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DefaultNamespace
{
	public class SkinView : MonoBehaviour
	{
		[SerializeField] private TMP_Text cost;
		[SerializeField] private TMP_Text buttonText;
		[SerializeField] private Image icon;
		[SerializeField] private Button buyButton;
		[SerializeField] private int skinId;

		private bool isCanBuy;
		private SkinData skinData;

		public Action<int> OnSkinTryToBuy;
		private void Awake()
		{
			var skins = GameManager.instance.savedData.skins;
			foreach (var skin in skins)
			{
				if (skin.index == skinId)
				{
					skinData = skin;
					break;
				}
			}
			if (skinData == null)
				throw new NullReferenceException("skindata is not found");
			UpdateCostText();
			icon.sprite = skinData.icon;
			UpdateButtonState();
			buyButton.onClick.AddListener(OnBuyButtonClick);
		}

		private void OnEnable()
		{
			UpdateButtonState();
			UpdateCostText();
		}

		private void UpdateButtonState()
		{
			var savedData = GameManager.instance.savedData;
			if (!skinData.isMy)
			{
				isCanBuy = skinData.cost <= savedData.score;
				buyButton.interactable = isCanBuy;
			}
			else
			{
				buttonText.text = "Экипировать";
			}
		}
		
		private void UpdateCostText()
		{
			if (!skinData.isMy)
				cost.text = "Цена : " + skinData.cost;
			else
				cost.text = "Куплено";
		}


		public void OnBuyButtonClick()
		{
			if (skinData.isMy || isCanBuy)
			{
				OnSkinTryToBuy?.Invoke(skinId);
			}
			UpdateButtonState();
			UpdateCostText();
		}
	}
}