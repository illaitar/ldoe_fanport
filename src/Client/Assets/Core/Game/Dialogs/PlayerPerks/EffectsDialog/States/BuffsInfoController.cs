// PORTED_CLASS: Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog.States.BuffsInfoController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Effect;
using Assets.Core.Models.Effects;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.PlayerPerks.Views;
using Assets.Core.Models.Sync.Rating;
using LdoeClient.Models;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog.States
{
	public class BuffsInfoController : ControllerBase
	{
		[Space]
		public RectTransform LayoutTransform;
		public ContentSizeFitter ContentSize;
		[Space]
		public List<BuffInfoController> BuffsInfoList;
		private GameManager _manager;
		private const float UpdateDelay = 1f;
		private float _counter;
		private int _buffsInitedCount;

		// PORTED_RVA: 0x4ee2a34
		public void Init(GameManager manager)
		{
			_manager = manager;
		}

		// PORTED_RVA: 0x4ee2a3c
		public void Rebuild()
		{
			ClearBuffsInfo();
			BuildBuffs();
			BuildSyncBuffs();
			BuildItemPerkBuffs();
			UpdateLayout();
		}

		// PORTED_RVA: 0x4ee2bac
		private void BuildBuffs()
		{
			foreach (KeyValuePair<string, PlayerBuffView> buff in _manager.References.PlayerPerkViews.Buffs)
			{
				if (_manager.References.Requirements[buff.Value.RequirementId].Requirement.Check(_manager.Player))
				{
					if (_buffsInitedCount == BuffsInfoList.Count)
					{
						break;
					}
					BuffsInfoList[_buffsInitedCount].Init(_manager, new PlayerBuffViewProvider.PlayerBuffViewProvider(_manager, buff.Value));
					_buffsInitedCount++;
				}
			}
		}

		// PORTED_RVA: 0x4ee2f6c
		private void BuildSyncBuffs()
		{
			foreach (KeyValuePair<string, SyncBuffViewDescription> syncBuff in _manager.References.SyncBuffViewDescriptions)
			{
				if (_manager.Player.Context.SyncModels.UserModel.BuffsModel.TryGetModel(syncBuff.Key, out BuffModel buffModel))
				{
					if (_buffsInitedCount == BuffsInfoList.Count)
					{
						break;
					}
					BuffsInfoList[_buffsInitedCount].Init(_manager, new PlayerBuffViewProvider.PlayerSyncBuffViewProvider(_manager, buffModel));
					_buffsInitedCount++;
				}
			}
		}

		// PORTED_RVA: 0x4ee32f0
		private void BuildItemPerkBuffs()
		{
			foreach (KeyValuePair<string, ItemsPerkDescription> itemPerk in _manager.References.ItemsPerks)
			{
				foreach (KeyValuePair<string, ItemPerkGradeDescription> grade in itemPerk.Value.Grades)
				{
					if (TryFindTimeEffect(grade.Key, out ITimeEffect timeEffect))
					{
						if (_buffsInitedCount == BuffsInfoList.Count)
						{
							return;
						}
						PlayerPerkView view = _manager.References.ItemsPerksViews[itemPerk.Key];
						BuffsInfoList[_buffsInitedCount].Init(_manager, new PlayerBuffViewProvider.PlayerItemPerkBuffViewProvider(_manager, view, grade.Value.Grade, timeEffect));
						_buffsInitedCount++;
					}
				}
			}
		}

		// PORTED_RVA: 0x4ee3a7c
		private bool TryFindTimeEffect(string effectId, out ITimeEffect timeEffect)
		{
			if (TryFindInEffects(_manager.Player.Effects, effectId, out timeEffect))
			{
				return true;
			}
			return TryFindInEffects(_manager.Player.Character.Effects, effectId, out timeEffect);
		}

		// PORTED_RVA: 0x4ee3c74
		private static bool TryFindInEffects(IEffects effects, string effectId, out ITimeEffect timeEffect)
		{
			foreach (IEffect effect in effects)
			{
				if (effect is ITimeEffect candidate && effect.Description.Id == effectId)
				{
					timeEffect = candidate;
					return true;
				}
			}
			timeEffect = null;
			return false;
		}

		// PORTED_RVA: 0x4ee40b4
		private void Update()
		{
			if (!isActiveAndEnabled)
			{
				return;
			}
			_counter += Time.deltaTime;
			if (_counter > UpdateDelay)
			{
				_counter = 0f;
				foreach (BuffInfoController buffInfo in BuffsInfoList)
				{
					buffInfo.UpdateAmount();
				}
			}
		}

		// PORTED_RVA: 0x4ee3718
		private void UpdateLayout()
		{
			ContentSize.enabled = true;
			ContentSize.SetLayoutVertical();
			LayoutRebuilder.ForceRebuildLayoutImmediate(LayoutTransform);
		}

		// PORTED_RVA: 0x4ee2a6c
		private void ClearBuffsInfo()
		{
			foreach (BuffInfoController buffInfo in BuffsInfoList)
			{
				buffInfo.Dispose();
			}
			_buffsInitedCount = 0;
		}

		// PORTED_RVA: 0x4ee4224
		public override void Dispose()
		{
			ClearBuffsInfo();
		}

		// PORTED_RVA: 0x4ee4228
		public BuffsInfoController()
		{
		}
	}
}
